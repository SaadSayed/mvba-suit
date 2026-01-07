using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Reference.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class UpdateCommonBankruptcyTrustee : RequestHandler<UpdateCommonBankruptcyTrustee.Request, ReactResponseModel<CommonBankruptcyTrusteeModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public UpdateCommonBankruptcyTrustee(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private ReactResponseModel<CommonBankruptcyTrusteeModel> Update(CommonBankruptcyTrustee commonBankruptcyTrustee, IHavePopulateCommonBankruptcyTrusteeFields request)
        {
            var populateAlert = _mediator.Send(new PopulateCommonBankruptcyTrustee.Request(request, commonBankruptcyTrustee)).Result;
            if (!populateAlert.IsSuccess())
            {
                return new ReactResponseModel<CommonBankruptcyTrusteeModel>(null, populateAlert);
            }

            var notification = _mediator.SaveToSqlServer(commonBankruptcyTrustee);
            var alert = notification.BuildAlert<CommonBankruptcyTrustee>(Operation.Save);
            var model = _mediator.Send(new ConvertToCommonBankruptcyTrusteeModel.Request(commonBankruptcyTrustee)).Result;
            return new ReactResponseModel<CommonBankruptcyTrusteeModel>(model, alert);
        }

        protected override ReactResponseModel<CommonBankruptcyTrusteeModel> Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new ReactResponseModel<CommonBankruptcyTrusteeModel>(null, alert);
            }

            var commonBankruptcyTrustee = _mediator.GetCommonBankruptcyTrustee(request.Id); // checked

            return Update(commonBankruptcyTrustee, request);
        }

        [ExportTsInterface, TsIgnoreBase]
        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<ReactResponseModel<CommonBankruptcyTrusteeModel>>, IHavePopulateCommonBankruptcyTrusteeFields
        {
            [TsNotNull, NotNull, ValidationType(typeof(CommonBankruptcyTrustee))]
            public string Id { get; set; } = "";
            [TsNotNull]
            public string Name { get; set; } = "";
            [TsNull]
            public string Email { get; set; }
            [TsNull]
            public RequestPhoneModel Phone { get; set; }
            [TsNull]
            public RequestPhoneModel Fax { get; set; }
            [TsNull]
            public RequestUsAddressModel Address { get; set; }
        }
    }
}