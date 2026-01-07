using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.Query;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Web.Actions.Bankruptcy.Mediator
{
    [UsedImplicitly]
    public sealed class TryGetBankruptcySigningAttorney : RequestHandler<TryGetBankruptcySigningAttorney.Request, Attorney>
    {
        private readonly IRepository _repository;

        [System.Diagnostics.DebuggerStepThrough]
        public TryGetBankruptcySigningAttorney(
            IRepository repository)
        {
            _repository = repository;
        }

        private Attorney Get()
        {
            var attorney = _repository.TryGet(new GetDefaultBankruptcySigningAttorney());

            return attorney;
        }

        protected override Attorney Handle(Request request)
        {
            return Get();
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Attorney>
        {
        }
    }
}