using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Bankruptcy.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Bankruptcy
{
    [UsedImplicitly]
    public sealed class PopulateBankruptcyAttorneyFromCommonBankruptcyAttorneyAngular : RequestHandler<PopulateBankruptcyAttorneyFromCommonBankruptcyAttorneyAngular.Request, BankruptcyAttorneyPopulateAngularModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public PopulateBankruptcyAttorneyFromCommonBankruptcyAttorneyAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private BankruptcyAttorneyPopulateAngularModel Populate(CommonBankruptcyAttorney commonBankruptcyAttorney)
        {
            var attorneyModel = _mediator.Send(new ConvertToBankruptcyAttorneyPopulateAngularModel.Request(commonBankruptcyAttorney)).Result;
            attorneyModel.Alert = Alert.Success("");
            return attorneyModel;
        }

        protected override BankruptcyAttorneyPopulateAngularModel Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new BankruptcyAttorneyPopulateAngularModel
                {
                    Alert = alert
                };
            }

            var commonBankruptcyAttorney = _mediator.GetCommonBankruptcyAttorney(request.CommonAttorneyId); // checked

            return Populate(commonBankruptcyAttorney);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<BankruptcyAttorneyPopulateAngularModel>
        {
            [TsNotNull, NotNull, ValidationType(typeof(CommonBankruptcyAttorney))]
            public string CommonAttorneyId { get; set; } = "";
        }
    }
}