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
    public sealed class CreateCommonBankruptcyTrustee : RequestHandler<CreateCommonBankruptcyTrustee.Request, ReactResponseModel<CommonBankruptcyTrusteeModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public CreateCommonBankruptcyTrustee(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private ReactResponseModel<CommonBankruptcyTrusteeModel> Save(IHavePopulateCommonBankruptcyTrusteeFields request)
        {
            var commonBankruptcyTrustee = new CommonBankruptcyTrustee();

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
            return Save(request);
        }

        [ExportTsInterface, TsIgnoreBase]
        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<ReactResponseModel<CommonBankruptcyTrusteeModel>>, IHavePopulateCommonBankruptcyTrusteeFields
        {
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

    public interface IHavePopulateCommonBankruptcyTrusteeFields : IAmValidatable
    {
        [NotNull, ValidationRequireNonEmpty]
        string Name { get; }
        [CanBeNull, ValidationType(FieldValidationType.Email), ValidationReplaceEmptyStringWithNull]
        string Email { get; }
        [CanBeNull]
        RequestPhoneModel Phone { get; }
        [CanBeNull]
        RequestPhoneModel Fax { get; }
        [CanBeNull]
        RequestUsAddressModel Address { get; }
    }

}