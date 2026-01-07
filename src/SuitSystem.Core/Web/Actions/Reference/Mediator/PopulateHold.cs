using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaCore;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;

namespace SuitSystem.Core.Web.Actions.Reference.Mediator
{
    [UsedImplicitly]
    public sealed class PopulateHold : RequestHandler<PopulateHold.Request, Alert>
    {
        public static readonly string Error_NameIsRequired = "Name is required.";
        public static readonly string Error_TheHoldNameCannotBeEmpty = "The hold name cannot be empty.";
        public static readonly string Error_TheHoldCodeIsADuplicate = "The hold code is a duplicate.";
        public static readonly string Error_TheHoldNameIsADuplicate = "The hold name is a duplicate.";

        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public PopulateHold(IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert Populate(IHavePopulateHoldFields source, Hold hold)
        {
            if (!source.IsValid<Hold>(out var alert))
            {
                return alert;
            }
            var holdCache = _mediator.GetHoldCache();
            var allHolds = holdCache.ToList();
            if (allHolds.Where(x => x.Id != hold.Id).Any(x => x.Name == source.Name))
            {
                return Alert.Failure(PopulateHold.Error_TheHoldNameIsADuplicate);
            }

            source.HoldCode = source.HoldCode.EmptyToNull();
            if (!(source.HoldCode is null) && allHolds.Where(x => x.Id != hold.Id).Any(x => x.HoldCode == source.HoldCode))
            {
                return Notification.ErrorFor(Error_TheHoldCodeIsADuplicate).ToAlert();
            }

            hold.Name = source.Name;
            hold.Description = source.Description;
            hold.HoldCode = source.HoldCode;

            hold.ReportingOnly = source.ReportingOnly;
            hold.IsDataload = source.IsDataload;


            if (allHolds.Where(x => x.Id != hold.Id).Any(x => x.Key == hold.Key))
            {
                return Alert.Failure("The hold name results in a duplicate key.");
            }

            if (allHolds.Where(x => !x.ReportingOnly && x.IsDataload && x.Id != hold.Id).Any(x => x.HoldCode == hold.HoldCode))
            {
                return Alert.Failure("The hold results in a duplicate hold code.");
            }

            if (source.IsDataload && !source.ReportingOnly && string.IsNullOrEmpty(source.HoldCode))
            {
                return Notification.ErrorFor("Dataload holds must have a unique hold code.").ToAlert();
            }

            return Alert.Empty();
        }

        protected override Alert Handle(Request request)
        {
            return Populate(request.Model, request.Hold);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            public Request(IHavePopulateHoldFields model, Hold hold)
            {
                Model = model;
                Hold = hold;
            }

            public IHavePopulateHoldFields Model { get; }
            public Hold Hold { get; }
        }
    }
}