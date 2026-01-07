using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Reference.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class GetEditCommonBankruptcyTrusteeViewModel : RequestHandler<GetEditCommonBankruptcyTrusteeViewModel.Request, ReactResponseModel<CommonBankruptcyTrusteeModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetEditCommonBankruptcyTrusteeViewModel(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private ReactResponseModel<CommonBankruptcyTrusteeModel> Edit(CommonBankruptcyTrustee commonBankruptcyTrustee)
        {
            var commonBankruptcyTrusteeModel = _mediator.Send(new ConvertToCommonBankruptcyTrusteeModel.Request(commonBankruptcyTrustee)).Result;
            return new ReactResponseModel<CommonBankruptcyTrusteeModel>(commonBankruptcyTrusteeModel, Alert.Success(""));
        }

        protected override ReactResponseModel<CommonBankruptcyTrusteeModel> Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new ReactResponseModel<CommonBankruptcyTrusteeModel>
                {
                    Alert = alert
                };
            }

            var commonBankruptcyTrustee = _mediator.GetCommonBankruptcyTrustee(request.CommonBankruptcyTrusteeId); // checked

            return Edit(commonBankruptcyTrustee);
        }

        [ExportTsInterface, TsIgnoreBase]
        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<ReactResponseModel<CommonBankruptcyTrusteeModel>>
        {
            public Request([NotNull] string commonBankruptcyTrusteeId)
            {
                CommonBankruptcyTrusteeId = commonBankruptcyTrusteeId;
            }

            [TsNotNull, NotNull, ValidationType(typeof(CommonBankruptcyTrustee))]
            public string CommonBankruptcyTrusteeId { get; }
        }
    }
}