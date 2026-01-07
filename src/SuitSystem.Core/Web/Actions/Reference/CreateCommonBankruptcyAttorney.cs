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
    public sealed class CreateCommonBankruptcyAttorney : RequestHandler<CreateCommonBankruptcyAttorney.Request, ReactResponseModel<CommonBankruptcyAttorneyModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public CreateCommonBankruptcyAttorney(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private ReactResponseModel<CommonBankruptcyAttorneyModel> Save(IHavePopulateCommonBankruptcyAttorneyFields request)
        {
            var commonBankruptcyAttorney = new CommonBankruptcyAttorney();
            var populateAlert = _mediator.Send(new PopulateCommonBankruptcyAttorney.Request(request, commonBankruptcyAttorney)).Result;
            if (!populateAlert.IsSuccess())
            {
                return new ReactResponseModel<CommonBankruptcyAttorneyModel>(null, populateAlert);
            }

            var notification = _mediator.SaveToSqlServer(commonBankruptcyAttorney);
            var alert = notification.BuildAlert<CommonBankruptcyAttorney>(Operation.Save);
            var model = _mediator.Send(new ConvertToCommonBankruptcyAttorneyModel.Request(commonBankruptcyAttorney)).Result;
            return new ReactResponseModel<CommonBankruptcyAttorneyModel>(model, alert);
        }

        protected override ReactResponseModel<CommonBankruptcyAttorneyModel> Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new ReactResponseModel<CommonBankruptcyAttorneyModel>(null, alert);
            }

            return Save(request);
        }

        [ExportTsInterface, TsIgnoreBase]
        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<ReactResponseModel<CommonBankruptcyAttorneyModel>>, IHavePopulateCommonBankruptcyAttorneyFields
        {
            [TsNull]
            public string FirmName { get; set; }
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

    public interface IHavePopulateCommonBankruptcyAttorneyFields : IAmValidatable
    {
        [CanBeNull]
        string FirmName { get; }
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