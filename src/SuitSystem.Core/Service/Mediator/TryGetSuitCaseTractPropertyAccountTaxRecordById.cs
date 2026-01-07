using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Mediator
{
    [UsedImplicitly]
    public sealed class TryGetSuitCaseTractPropertyAccountTaxRecordById : RequestHandler<TryGetSuitCaseTractPropertyAccountTaxRecordById.Request, TractTaxRecord>
    {
        private readonly IRepository _repository;

        [System.Diagnostics.DebuggerStepThrough]
        public TryGetSuitCaseTractPropertyAccountTaxRecordById(
            IRepository repository)
        {
            _repository = repository;
        }

        [CanBeNull]
        protected override TractTaxRecord Handle(Request request)
        {
            if (request.TractTaxRecordId <= 0)
            {
                return null;
            }

            return _repository
                .TryGet<TractTaxRecord>(request.TractTaxRecordId);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<TractTaxRecord>
        {
            public Request(int tractTaxRecordId)
            {
                TractTaxRecordId = tractTaxRecordId;
            }

            public int TractTaxRecordId { get; }
        }
    }
}