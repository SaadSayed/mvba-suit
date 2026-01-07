using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;

namespace SuitSystem.Core.Service.Mediator
{
    [UsedImplicitly]
    public sealed class SaveFormBankToRavenDb : RequestHandler<SaveFormBankToRavenDb.Request, Alert>
    {
        private readonly IRavenDbSaveService _saveService;

        [System.Diagnostics.DebuggerStepThrough]
        public SaveFormBankToRavenDb(
            IRavenDbSaveService saveService)
        {
            _saveService = saveService;
        }

        protected override Alert Handle(Request request)
        {
            _saveService.Save(request.Form);
            return Alert.Success("Form was successfully saved");
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            public Request(RavenForm form)
            {
                Form = form;
            }

            public RavenForm Form { get; }
        }
    }
}