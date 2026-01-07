using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Mediator
{
    [UsedImplicitly]
    public sealed class SaveSuitCaseDefendantCitationAnswerToSqlServer : RequestHandler<SaveSuitCaseDefendantCitationAnswerToSqlServer.Request, Alert>
    {
        private readonly ISaveService _saveService;

        [System.Diagnostics.DebuggerStepThrough]
        public SaveSuitCaseDefendantCitationAnswerToSqlServer(
            ISaveService saveService)
        {
            _saveService = saveService;
        }

        protected override Alert Handle(Request request)
        {
            var suitCase = request.Answer.Case;
            suitCase.SavedToRavenDb = false;

            var alert = _saveService
                .Save(request.Answer); // .SavedToRavenDb might change

            return alert;
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            public Request(Answer answer)
            {
                Answer = answer;
            }

            public Answer Answer { get; }
        }
    }
}