using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;

namespace SuitSystem.Core.Web.Actions.Reference.Mediator
{
    [UsedImplicitly]
    public sealed class GetRavenLetterTemplateControlNumberIsInUse : RequestHandler<GetRavenLetterTemplateControlNumberIsInUse.Request, bool>
    {
        private readonly IRavenDbRepository _repository;

        [System.Diagnostics.DebuggerStepThrough]
        public GetRavenLetterTemplateControlNumberIsInUse(
            IRavenDbRepository repository)
        {
            _repository = repository;
        }

        private bool ControlNumberIsInUse(string controlNumber)
        {
            var isInUse = !(_repository.Get<RavenLetterTemplate>(controlNumber) is null);
            return isInUse;
        }

        protected override bool Handle(Request request)
        {
            return ControlNumberIsInUse(request.ControlNumber);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<bool>
        {
            public Request(string controlNumber)
            {
                ControlNumber = controlNumber;
            }

            public string ControlNumber { get; set; }
        }
    }
}