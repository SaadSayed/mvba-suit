using System.Collections.Generic;

using JetBrains.Annotations;

using MediatR;

using MvbaCore;

using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;

namespace SuitSystem.Core.Web.Actions.Reference.Mediator
{
    [UsedImplicitly]
    public sealed class SaveRavenReferenceFirmAttorney : RequestHandler<SaveRavenReferenceFirmAttorney.Request, Notification>
    {
        private readonly IMediator _mediator;
        private readonly IRavenDbRepository _ravenDbRepository;
        private readonly IRavenDbSaveService _ravenDbSaveService;

        [System.Diagnostics.DebuggerStepThrough]
        public SaveRavenReferenceFirmAttorney(
            IRavenDbSaveService ravenDbSaveService,
            IMediator mediator,
            IRavenDbRepository ravenDbRepository)
        {
            _ravenDbSaveService = ravenDbSaveService;
            _mediator = mediator;
            _ravenDbRepository = ravenDbRepository;
        }

        private Notification Save(RavenReferenceFirmAttorney referenceFirmAttorney)
        {
            if (string.IsNullOrEmpty(referenceFirmAttorney.Name))
            {
                return Notification.ErrorFor("Attorney must have a Name");
            }

            if (string.IsNullOrEmpty(referenceFirmAttorney.BarNumber))
            {
                return Notification.ErrorFor("Attorney must have a Bar Number");
            }

            var existing = _ravenDbRepository.Get<RavenReferenceFirmAttorney>(referenceFirmAttorney.Id);
            if (existing is null)
            {
                referenceFirmAttorney.ChangeHistory = new List<RavenChangeHistory>
                {
                    { "Created", _mediator }
                };
            }
            else
            {
                if (referenceFirmAttorney.ChangeHistory is null || referenceFirmAttorney.ChangeHistory.Count == 0)
                {
                    return Notification.ErrorFor("Attorney with Bar Number " + referenceFirmAttorney.BarNumber + " already exits");
                }

                if (referenceFirmAttorney.BarNumber != existing.BarNumber)
                {
                    return Notification.ErrorFor("Cannot change Bar Number for an existing attorney. Create a new one.");
                }

                LogActiveChange(referenceFirmAttorney, existing);
            }

            LogNameChange(referenceFirmAttorney, existing);
            LogEmailChange(referenceFirmAttorney, existing);

            _ravenDbSaveService.Save(referenceFirmAttorney);
            return Notification.Empty;
        }

        private void LogEmailChange(RavenReferenceFirmAttorney referenceFirmAttorney, RavenReferenceFirmAttorney existing)
        {
            var action = existing is null ? "Set" : "Changed";
            if (existing is null || existing.EmailAddress != referenceFirmAttorney.EmailAddress)
            {
                referenceFirmAttorney.ChangeHistory.Add(action + " Email to: " + referenceFirmAttorney.EmailAddress, _mediator);
            }
        }

        private void LogNameChange(RavenReferenceFirmAttorney referenceFirmAttorney, RavenReferenceFirmAttorney existing)
        {
            var action = existing is null ? "Set" : "Changed";
            if (existing is null || existing.Name != referenceFirmAttorney.Name)
            {
                referenceFirmAttorney.ChangeHistory.Add(action + " Name to: " + referenceFirmAttorney.Name, _mediator);
            }
        }

        private void LogActiveChange(RavenReferenceFirmAttorney referenceFirmAttorney, RavenReferenceFirmAttorney existing)
        {
            if (existing is null || existing.Inactive != referenceFirmAttorney.Inactive)
            {
                referenceFirmAttorney.ChangeHistory.Add("Made " + (referenceFirmAttorney.Inactive ? "Inactive" : "Active"), _mediator);
            }
        }

        protected override Notification Handle(Request request)
        {
            return Save(request.ReferenceFirmAttorney);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Notification>
        {
            public Request(RavenReferenceFirmAttorney referenceFirmAttorney)
            {
                ReferenceFirmAttorney = referenceFirmAttorney;
            }

            public RavenReferenceFirmAttorney ReferenceFirmAttorney { get; }
        }
    }
}