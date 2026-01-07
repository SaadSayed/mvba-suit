using SuitSystem.Core.Common.Messaging.SuitSystem.Messages;
using SuitSystem.Core.Domain.NamedConstants;

namespace SuitSystem.Core.Web.Service.ControllerService.Service
{
    public static class WorkOrderEventExtensions
    {
        public static bool IsRunTypeAddOn(this WorkOrderEvent @event)
        {
            return MassMailRunType.GetFor(@event.RunType).Equals(MassMailRunType.AddOn);
        }

        public static bool IsRunTypeTestRun(this WorkOrderEvent @event)
        {
            return MassMailRunType.GetFor(@event.RunType).Equals(MassMailRunType.Test);
        }
    }
}