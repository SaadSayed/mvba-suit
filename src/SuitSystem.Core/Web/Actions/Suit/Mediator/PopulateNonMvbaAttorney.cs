using System;

using JetBrains.Annotations;

using log4net;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Suit.Mediator
{
    [UsedImplicitly]
    public sealed class PopulateNonMvbaAttorney : RequestHandler<PopulateNonMvbaAttorney.Request, Alert>
    {
        private static readonly ILog developerLogger = LogManager.GetLogger(ChatDeveloperAppender.ConfigLabel);

        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public PopulateNonMvbaAttorney(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert Populate(IHavePopulateNonMvbaAttorneyFields source, NonMvbaAttorney attorney)
        {
            if (!source.IsValidComponent<NonMvbaAttorney>(out var alert))
            {
                return alert;
            }

            attorney.Name = source.Name;
            attorney.BarNumber = source.BarNumber;
            attorney.FirmName = source.FirmName;
            attorney.Phone = _mediator.Send(new ConvertToPhone.Request(source.Phone)).Result;
            attorney.Fax = _mediator.Send(new ConvertToPhone.Request(source.Fax)).Result;
            attorney.Address = _mediator.Send(new ConvertToAddress.Request(source.Address)).Result;
            attorney.EmailAddress = source.Email;
            attorney.EFileTexasServiceContactGuid = source.EFileTexasServiceContactGuid;
            attorney.EFileTexasServiceContactEmail = source.EFileTexasServiceContactEmail;
            attorney.EFileTexasServiceContactLastUpdated = source.EFileTexasServiceContactGuid.IsNullOrEmpty(true) ? (DateTime?)null : source.EFileTexasServiceContactLastUpdated ?? _mediator.CurrentDateTime();

            return Alert.Empty();
        }

        public static void LogAttorneyChanges(NonMvbaAttorney attorney, AttorneyAngularModel source, Type parentEntityType, int parentEntityId)
        {
            if (parentEntityId <= 0) // new
            {
                return;
            }

            if (attorney?.Name is null) // adding
            {
                if (!(source.Name is null))
                {
                    developerLogger.Info("Adding attorney " + source.Name + $" to {parentEntityType.Name} " + parentEntityId);
                }

                return;
            }

            if (source.Name is null) // removing
            {
                developerLogger.Info("Removing attorney " + attorney.Name + $" from {parentEntityType.Name} " + parentEntityId);
                return;
            }

            // changing
            if (source.Name != attorney.Name) // changing name
            {
                developerLogger.Info("Changing attorney " + (attorney.Name??"") + $" on {parentEntityType.Name} " + parentEntityId + " to " + source.Name);
            }
            if (source.BarNumber != attorney.BarNumber) // changing bar number
            {
                developerLogger.Info("Changing attorney bar number " + (attorney.BarNumber??"") + " for attorney " + attorney.Name + $" on {parentEntityType.Name} " + parentEntityId + " to " + source.BarNumber);
            }
            if (source.Address?.Street != attorney.Address?.Street) // changing address street
            {
                developerLogger.Info("Changing attorney street " + (attorney.Address?.Street??"") + " for attorney " + attorney.Name + $" on {parentEntityType.Name} " + parentEntityId + " to " + source.Address?.Street);
            }
            if (source.Email != attorney.EmailAddress) // changing email address
            {
                developerLogger.Info("Changing attorney email " + (attorney.EmailAddress??"") + " for attorney " + attorney.Name + $" on {parentEntityType.Name} " + parentEntityId + " to " + source.Email);
            }
            if (source.EFileTexasServiceContactEmail != attorney.EFileTexasServiceContactEmail) // changing EFileTexasServiceContactEmail
            {
                developerLogger.Info("Changing attorney EFileTexasServiceContactEmail " + (attorney.EFileTexasServiceContactEmail??"") + " for attorney " + attorney.Name + $" on {parentEntityType.Name} " + parentEntityId + " to " + source.EFileTexasServiceContactEmail);
            }
            if (source.EFileTexasServiceContactGuid != attorney.EFileTexasServiceContactGuid) // changing EFileTexasServiceContactGuid
            {
                developerLogger.Info("Changing attorney EFileTexasServiceContactGuid " + (attorney.EFileTexasServiceContactGuid??"") + " for attorney " + attorney.Name + $" on {parentEntityType.Name} " + parentEntityId + " to " + source.EFileTexasServiceContactGuid);
            }
            if (source.FirmName != attorney.FirmName) // changing FirmName
            {
                developerLogger.Info("Changing attorney FirmName " + (attorney.FirmName??"") + " for attorney " + attorney.Name + $" on {parentEntityType.Name} " + parentEntityId + " to " + source.FirmName);
            }
        }

        protected override Alert Handle(Request request)
        {
            return Populate(request.Source, request.Attorney);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            public NonMvbaAttorney Attorney { get; }
            public AttorneyAngularModel Source { get; }

            public Request(NonMvbaAttorney attorney, AttorneyAngularModel source)
            {
                Attorney = attorney;
                Source = source;
            }
        }
    }
}