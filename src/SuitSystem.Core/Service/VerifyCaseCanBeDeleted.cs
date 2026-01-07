using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common;
using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service
{
    [UsedImplicitly]
    public sealed class VerifyCaseCanBeDeleted : RequestHandler<VerifyCaseCanBeDeleted.Request, Message>
    {
        private readonly IRepository _repository;

        [System.Diagnostics.DebuggerStepThrough]
        public VerifyCaseCanBeDeleted(
            IRepository repository)
        {
            _repository = repository;
        }

        private Message Verify(Case @case, WorkingSetType workingSetType, BasicOperation operation)
        {
            var workingSetContainers = workingSetType.GetWorkingSetsUsingCase(_repository, @case).ToList();
            if (!workingSetType.CanDeleteCaseOrRemoveFromWorkingSet)
            {
                if (workingSetContainers.Any())
                {
                    var names = workingSetContainers.Select(x => x.SearchName).ToList().CombineAsEnglishSentence();
                    return Message.FailureMessage(string.Format("Case cannot be {2} because the following {0}(s) are associated with this case: {1}", workingSetType.Description, names, operation.PastTense));
                }
            }

            return Message.Empty;
        }

        protected override Message Handle(Request request)
        {
            return Verify(request.Case, request.WorkingSetType, request.Operation);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Message>
        {
            public Request(Case @case, WorkingSetType workingSetType, BasicOperation operation)
            {
                Case = @case;
                WorkingSetType = workingSetType;
                Operation = operation;
            }

            public Case Case { get; }
            public WorkingSetType WorkingSetType { get; }
            public BasicOperation Operation { get; }
        }
    }
}