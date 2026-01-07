using System.Collections.Generic;

using JetBrains.Annotations;

using MediatR;

using MvbaCore;

using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;

namespace SuitSystem.Core.Web.Actions.Reference.Mediator
{
    [UsedImplicitly]
    public sealed class SaveRavenReferenceFirmLocation : RequestHandler<SaveRavenReferenceFirmLocation.Request, Notification>
    {
        private readonly IMediator _mediator;
        private readonly IRavenDbRepository _ravenDbRepository;
        private readonly IRavenDbSaveService _ravenDbSaveService;

        [System.Diagnostics.DebuggerStepThrough]
        public SaveRavenReferenceFirmLocation(
            IRavenDbSaveService ravenDbSaveService,
            IRavenDbRepository ravenDbRepository,
            IMediator mediator)
        {
            _ravenDbSaveService = ravenDbSaveService;
            _ravenDbRepository = ravenDbRepository;
            _mediator = mediator;
        }

        private Notification Save(RavenReferenceFirmLocation referenceFirmLocation)
        {
            // ReSharper disable once ConditionIsAlwaysTrueOrFalse
            if (referenceFirmLocation.Address is null)
                // ReSharper disable HeuristicUnreachableCode
            {
                return Notification.ErrorFor("Location must have an address");
            }
            // ReSharper restore HeuristicUnreachableCode

            var existing = referenceFirmLocation.ControlNumber is null ? null : _ravenDbRepository.Get<RavenReferenceFirmLocation>(referenceFirmLocation.Id);
            if (existing is null)
            {
                referenceFirmLocation.ChangeHistory = new List<RavenChangeHistory>
                {
                    { "Created", _mediator }
                };
            }
            else
            {
                LogActiveChange(referenceFirmLocation, existing);
            }

            LogFirmChange(referenceFirmLocation, existing);
            LogAddressChange(referenceFirmLocation, existing);
            LogPhoneChange(referenceFirmLocation, existing);

            _ravenDbSaveService.Save(referenceFirmLocation);
            return Notification.Empty;
        }

        private void LogActiveChange(RavenReferenceFirmLocation referenceFirmLocation, RavenReferenceFirmLocation existing)
        {
            if (existing is null || existing.Inactive != referenceFirmLocation.Inactive)
            {
                referenceFirmLocation.ChangeHistory.Add("Made " + (referenceFirmLocation.Inactive ? "Inactive" : "Active"), _mediator);
            }
        }

        private void LogFirmChange(RavenReferenceFirmLocation referenceFirmLocation, RavenReferenceFirmLocation existing)
        {
            var action = existing?.ReferenceFirmControlNumber is null ? "Set" : "Changed";
            if (existing is null || existing.ReferenceFirmControlNumber != referenceFirmLocation.ReferenceFirmControlNumber)
            {
                if (!(referenceFirmLocation.ReferenceFirmControlNumber is null))
                {
                    var firm = _ravenDbRepository.Get<RavenReferenceFirm>(referenceFirmLocation.ReferenceFirmControlNumber.ToFullyQualifiedRavenDbId<RavenReferenceFirm>());
                    // ReSharper disable once PossibleNullReferenceException
                    referenceFirmLocation.ChangeHistory.Add(action + " Firm to: " + firm.Name, _mediator); // throws if null
                }
                else
                {
                    referenceFirmLocation.ChangeHistory.Add(action + " Firm to NONE", _mediator);
                }
            }
        }

        private void LogAddressChange(RavenReferenceFirmLocation referenceFirmLocation, RavenReferenceFirmLocation existing)
        {
            var action = existing?.ReferenceFirmControlNumber is null ? "Set" : "Changed";
            if (existing is null || existing.Address.ToInlineAddress() != referenceFirmLocation.Address.ToInlineAddress())
            {
                referenceFirmLocation.ChangeHistory.Add(action + " Address to: " + referenceFirmLocation.Address.ToInlineAddress(), _mediator);
            }
        }

        private void LogPhoneChange(RavenReferenceFirmLocation referenceFirmLocation, RavenReferenceFirmLocation existing)
        {
            var action = existing?.ReferenceFirmControlNumber is null ? "Set" : "Changed";
            if (existing is null || existing.MainPhoneNumber?.ToString() != referenceFirmLocation.MainPhoneNumber?.ToString())
            {
                referenceFirmLocation.ChangeHistory.Add(action + " Phone to: " + (referenceFirmLocation.MainPhoneNumber is null ? "NONE" : referenceFirmLocation.MainPhoneNumber.ToString()), _mediator);
            }
        }

        protected override Notification Handle(Request request)
        {
            return Save(request.ReferenceFirmLocation);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Notification>
        {
            public Request(RavenReferenceFirmLocation referenceFirmLocation)
            {
                ReferenceFirmLocation = referenceFirmLocation;
            }

            public RavenReferenceFirmLocation ReferenceFirmLocation { get; }
        }
    }
}