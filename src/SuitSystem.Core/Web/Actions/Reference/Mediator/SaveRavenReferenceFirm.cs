using System.Collections.Generic;

using JetBrains.Annotations;

using MediatR;

using MvbaCore;

using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;

namespace SuitSystem.Core.Web.Actions.Reference.Mediator
{
    [UsedImplicitly]
    public sealed class SaveRavenReferenceFirm : RequestHandler<SaveRavenReferenceFirm.Request, Notification>
    {
        private readonly IMediator _mediator;
        private readonly IRavenDbRepository _ravenDbRepository;
        private readonly IRavenDbSaveService _ravenDbSaveService;

        [System.Diagnostics.DebuggerStepThrough]
        public SaveRavenReferenceFirm(
            IRavenDbSaveService ravenDbSaveService,
            IRavenDbRepository ravenDbRepository,
            IMediator mediator)
        {
            _ravenDbSaveService = ravenDbSaveService;
            _ravenDbRepository = ravenDbRepository;
            _mediator = mediator;
        }

        private Notification Save(RavenReferenceFirm referenceFirm)
        {
            if (string.IsNullOrEmpty(referenceFirm.Name))
            {
                return Notification.ErrorFor("Firm must have a name");
            }

            var existing = referenceFirm.ControlNumber is null ? null : _ravenDbRepository.Get<RavenReferenceFirm>(referenceFirm.Id);
            if (existing is null)
            {
                referenceFirm.ChangeHistory = new List<RavenChangeHistory>();
                referenceFirm.ControlNumber = GetNewControlNumber();
                referenceFirm.ChangeHistory.Add("Created", _mediator);
            }
            else
            {
                LogActiveChange(referenceFirm, existing);
            }

            LogNameChange(referenceFirm, existing);

            _ravenDbSaveService.Save(referenceFirm);
            return Notification.Empty;
        }

        private void LogNameChange(RavenReferenceFirm referenceFirm, RavenReferenceFirm existing)
        {
            var action = existing is null ? "Set" : "Changed";
            if (existing is null || existing.Name != referenceFirm.Name)
            {
                referenceFirm.ChangeHistory.Add(action + " Name to: " + referenceFirm.Name, _mediator);
            }
        }

        private void LogActiveChange(RavenReferenceFirm referenceFirm, RavenReferenceFirm existing)
        {
            if (existing is null || existing.Inactive != referenceFirm.Inactive)
            {
                referenceFirm.ChangeHistory.Add("Made " + (referenceFirm.Inactive ? "Inactive" : "Active"), _mediator);
            }
        }

        private string GetNewControlNumber()
        {
            string controlNumber;
            do
            {
                controlNumber = Actions.Mediator.GetNewControlNumber.CreateRandomControlNumber();
            } while (ControlNumberIsInUse(controlNumber));

            return controlNumber;
        }

        private bool ControlNumberIsInUse(string controlNumber)
        {
            var isInUse = !(_ravenDbRepository.Get<RavenReferenceFirm>(controlNumber) is null);
            return isInUse;
        }

        protected override Notification Handle(Request request)
        {
            return Save(request.ReferenceFirm);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Notification>
        {
            public Request(RavenReferenceFirm referenceFirm)
            {
                ReferenceFirm = referenceFirm;
            }

            public RavenReferenceFirm ReferenceFirm { get; }
        }
    }
}