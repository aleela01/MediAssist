using System;
using Microsoft.Xrm.Sdk;
using Microsoft.Xrm.Sdk.Query;

namespace MediAssist.Plugins
{
    /// <summary>
    /// Blocks overlapping appointments for the same practitioner.
    /// Registration (msemr_appointmentemr, PreOperation, Synchronous):
    ///   - Create
    ///   - Update, filtering attributes: msemr_actorpractitioner, msemr_starttime, msemr_endtime, msemr_appointmentstatus
    ///     with a Pre Image named "PreImage" containing the same attributes.
    /// </summary>
    public class PreventPractitionerDoubleBooking : IPlugin
    {
        private const string Entity = "msemr_appointmentemr";
        private const string PreImageName = "PreImage";

        // msemr_appointmentstatus values that do not occupy the practitioner's time
        private const int StatusCancelled = 935000005;
        private const int StatusNoShow = 935000006;
        private const int StatusEnteredInError = 935000007;

        private const int ActivityStateCanceled = 2;

        public void Execute(IServiceProvider serviceProvider)
        {
            var context = (IPluginExecutionContext)serviceProvider.GetService(typeof(IPluginExecutionContext));
            var tracing = (ITracingService)serviceProvider.GetService(typeof(ITracingService));

            if (!context.InputParameters.Contains("Target") || !(context.InputParameters["Target"] is Entity target)
                || target.LogicalName != Entity)
                return;

            var preImage = context.PreEntityImages.Contains(PreImageName) ? context.PreEntityImages[PreImageName] : null;

            T Get<T>(string attribute) =>
                target.Contains(attribute) ? target.GetAttributeValue<T>(attribute)
                : preImage != null ? preImage.GetAttributeValue<T>(attribute)
                : default;

            var practitioner = Get<EntityReference>("msemr_actorpractitioner");
            var start = Get<DateTime?>("msemr_starttime");
            var end = Get<DateTime?>("msemr_endtime");
            var status = Get<OptionSetValue>("msemr_appointmentstatus")?.Value;

            if (practitioner == null || start == null || end == null)
            {
                tracing.Trace("Practitioner or time range missing - skipping overlap check.");
                return;
            }

            if (end.Value <= start.Value)
                throw new InvalidPluginExecutionException("The appointment end time must be after the start time.");

            if (status == StatusCancelled || status == StatusNoShow || status == StatusEnteredInError)
            {
                tracing.Trace($"Status {status} does not block the slot - skipping.");
                return;
            }

            var factory = (IOrganizationServiceFactory)serviceProvider.GetService(typeof(IOrganizationServiceFactory));
            var service = factory.CreateOrganizationService(context.UserId);

            // Overlap: existing.start < new.end AND existing.end > new.start
            var query = new QueryExpression(Entity)
            {
                ColumnSet = new ColumnSet("subject", "msemr_starttime", "msemr_endtime"),
                TopCount = 1
            };
            query.Criteria.AddCondition("msemr_actorpractitioner", ConditionOperator.Equal, practitioner.Id);
            query.Criteria.AddCondition("msemr_starttime", ConditionOperator.LessThan, end.Value);
            query.Criteria.AddCondition("msemr_endtime", ConditionOperator.GreaterThan, start.Value);
            query.Criteria.AddCondition("statecode", ConditionOperator.NotEqual, ActivityStateCanceled);

            var statusFilter = new FilterExpression(LogicalOperator.Or);
            statusFilter.AddCondition("msemr_appointmentstatus", ConditionOperator.Null);
            statusFilter.AddCondition("msemr_appointmentstatus", ConditionOperator.NotIn,
                StatusCancelled, StatusNoShow, StatusEnteredInError);
            query.Criteria.AddFilter(statusFilter);

            if (context.MessageName == "Update")
                query.Criteria.AddCondition("activityid", ConditionOperator.NotEqual, target.Id);

            var conflicts = service.RetrieveMultiple(query).Entities;
            tracing.Trace($"Overlapping appointments found: {conflicts.Count}");

            if (conflicts.Count > 0)
            {
                var c = conflicts[0];
                throw new InvalidPluginExecutionException(
                    $"The practitioner already has an appointment from " +
                    $"{c.GetAttributeValue<DateTime>("msemr_starttime"):yyyy-MM-dd HH:mm} to " +
                    $"{c.GetAttributeValue<DateTime>("msemr_endtime"):HH:mm} (UTC). Choose a different time slot.");
            }
        }
    }
}
