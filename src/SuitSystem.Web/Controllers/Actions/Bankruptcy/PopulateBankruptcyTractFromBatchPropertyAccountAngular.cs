using JetBrains.Annotations;

using MediatR;

using MvbaMapper;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web;
using SuitSystem.Core.Web.Actions.Mediator;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Web.Controllers.Actions.Bankruptcy
{
    [UsedImplicitly]
    public sealed class PopulateBankruptcyTractFromBatchPropertyAccountAngular : RequestHandler<PopulateBankruptcyTractFromBatchPropertyAccountAngular.Request, BankruptcyTractAngularModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public PopulateBankruptcyTractFromBatchPropertyAccountAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private BankruptcyTractAngularModel Populate(BankruptcyCase bankruptcyCase, string enterprisePropertyAccountId)
        {
            var result = _mediator.Send(new PopulateBankruptcyTractModelFromEnterprisePropertyAccount.Request(bankruptcyCase, enterprisePropertyAccountId)).Result;
            var model = result.MapTo<BankruptcyTractAngularModel>();
            return model;
        }

        protected override BankruptcyTractAngularModel Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new BankruptcyTractAngularModel
                {
                    Alert = alert
                };
            }
            var bankruptcyCase = _mediator.GetBankruptcyCase(request.CaseId); // checked
            return Populate(bankruptcyCase, request.EnterprisePropertyAccountId);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<BankruptcyTractAngularModel>
        {
            [TsNotNull, NotNull, ValidationType(typeof(BankruptcyCase))]
            public string CaseId { get; set; } = "";

            [TsNull, CanBeNull, ValidationType(FieldValidationType.EnterprisePropertyAccount)]
            public string EnterprisePropertyAccountId { get; set; }
        }
    }
}