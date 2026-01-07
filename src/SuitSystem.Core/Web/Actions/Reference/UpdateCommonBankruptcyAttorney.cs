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
    public sealed class UpdateCommonBankruptcyAttorney : RequestHandler<UpdateCommonBankruptcyAttorney.Request, ReactResponseModel<CommonBankruptcyAttorneyModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public UpdateCommonBankruptcyAttorney(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private ReactResponseModel<CommonBankruptcyAttorneyModel> Update(CommonBankruptcyAttorney commonBankruptcyAttorney, IHavePopulateCommonBankruptcyAttorneyFields request)
        {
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

            var commonBankruptcyAttorney = _mediator.GetCommonBankruptcyAttorney(request.Id); // checked

            return Update(commonBankruptcyAttorney, request);
        }

        [ExportTsInterface, TsIgnoreBase]
        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<ReactResponseModel<CommonBankruptcyAttorneyModel>>, IHavePopulateCommonBankruptcyAttorneyFields
        {
            [TsNotNull, NotNull, ValidationType(typeof(CommonBankruptcyAttorney))]
            public string Id { get; set; } = "";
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
}