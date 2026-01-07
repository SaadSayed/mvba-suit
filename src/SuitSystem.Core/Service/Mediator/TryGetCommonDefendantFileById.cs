using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Mediator
{
    [UsedImplicitly]
    public sealed class TryGetCommonDefendantFileById : RequestHandler<TryGetCommonDefendantFileById.Request, CommonDefendantFile>
    {
        private readonly IRepository _repository;

        [System.Diagnostics.DebuggerStepThrough]
        public TryGetCommonDefendantFileById(
            IRepository repository)
        {
            _repository = repository;
        }

        protected override CommonDefendantFile Handle(Request request)
        {
            return _repository
                .TryGet<CommonDefendantFile>(request.CommonDefendantFileId);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<CommonDefendantFile>
        {
            public Request(int commonDefendantFileId)
            {
                CommonDefendantFileId = commonDefendantFileId;
            }

            public int CommonDefendantFileId { get; }
        }
    }
}