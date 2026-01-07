using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;

namespace SuitSystem.Core.Service.Mediator
{
    [UsedImplicitly]
    public sealed class TryGetLetterTemplate : RequestHandler<TryGetLetterTemplate.Request, RavenLetterTemplate>
    {
        private readonly IRavenDbRepository _ravenDbRepository;

        [System.Diagnostics.DebuggerStepThrough]
        public TryGetLetterTemplate(
            IRavenDbRepository ravenDbRepository)
        {
            _ravenDbRepository = ravenDbRepository;
        }

        [CanBeNull]
        private RavenLetterTemplate Load(string controlNumber)
        {
            if (string.IsNullOrEmpty(controlNumber))
            {
                return null;
            }
            var letterTemplate = _ravenDbRepository.Get<RavenLetterTemplate>(controlNumber);
            return letterTemplate;
        }

        protected override RavenLetterTemplate Handle(Request request)
        {
            return Load(request.ControlNumber);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<RavenLetterTemplate>
        {
            public Request(string controlNumber)
            {
                ControlNumber = controlNumber;
            }

            public string ControlNumber { get; }
        }
    }
}