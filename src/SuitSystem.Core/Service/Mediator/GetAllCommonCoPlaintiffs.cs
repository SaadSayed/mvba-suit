using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Mediator
{
    [UsedImplicitly]
    public sealed class GetAllCommonCoPlaintiffs : RequestHandler<GetAllCommonCoPlaintiffs.Request, IList<CommonCoPlaintiff>>
    {
        private readonly IRepository _repository;

        [System.Diagnostics.DebuggerStepThrough]
        public GetAllCommonCoPlaintiffs(
            IRepository repository)
        {
            _repository = repository;
        }

        private IEnumerable<CommonCoPlaintiff> GetCommonCoPlaintiffs()
        {
            return _repository
                .GetAll<CommonCoPlaintiff>();
        }

        protected override IList<CommonCoPlaintiff> Handle(Request request)
        {
            var commonCoPlaintiffs = GetCommonCoPlaintiffs().ToList();
            return commonCoPlaintiffs;
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<IList<CommonCoPlaintiff>>
        {
        }
    }
}