using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.EnterpriseData;

namespace SuitSystem.Core.Persistence
{
    [UsedImplicitly]
    public sealed class UpdateEnterprisePropertyAccount : RequestHandler<UpdateEnterprisePropertyAccount.Request>
    {
        private readonly IMediator _mediator;
        private readonly IRavenDbSaveService _ravenDbSaveService;

        [System.Diagnostics.DebuggerStepThrough]
        public UpdateEnterprisePropertyAccount(
            IMediator mediator,
            IRavenDbSaveService ravenDbSaveService)
        {
            _mediator = mediator;
            _ravenDbSaveService = ravenDbSaveService;
        }

        private void Update(EnterprisePropertyAccount propertyAccount)
        {
            var currentTaxCalculationDate = _mediator.CurrentTaxCalculationDate();
            var nextTaxCalculationDate = currentTaxCalculationDate.NextMonth;
            var subjurisdictionCache = _mediator.GetSubjurisdictionCache();

            _mediator.Send(new UpdateTaxRecordCurrentTotalDues.Request(propertyAccount, currentTaxCalculationDate, subjurisdictionCache)).Wait();
            _mediator.Send(new UpdateTaxRecordNextTotalDues.Request(propertyAccount, nextTaxCalculationDate, subjurisdictionCache)).Wait();
            _ravenDbSaveService.Save(propertyAccount);
        }

        protected override void Handle(Request request)
        {
            Update(request.PropertyAccount);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest
        {
            public Request(EnterprisePropertyAccount propertyAccount)
            {
                PropertyAccount = propertyAccount;
            }

            public EnterprisePropertyAccount PropertyAccount { get; }
        }
    }
}