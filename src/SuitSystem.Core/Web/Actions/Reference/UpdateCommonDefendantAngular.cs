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
    public sealed class UpdateCommonDefendantAngular : RequestHandler<UpdateCommonDefendantAngular.Request, AngularResponseModel<CommonDefendantAngularModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public UpdateCommonDefendantAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private AngularResponseModel<CommonDefendantAngularModel> Update(CommonDefendant commonDefendant, IHavePopulateCommonDefendantFieldsAngular request)
        {
            var populateAlert = _mediator.Send(new PopulateCommonDefendantAngular.Request(request, commonDefendant)).Result;
            if (!populateAlert.IsSuccess())
            {
                return new AngularResponseModel<CommonDefendantAngularModel>(null, populateAlert);
            }

            var notification = _mediator.SaveToSqlServer(commonDefendant);
            var alert = notification.BuildAlert<CommonDefendant>(Operation.Save);
            var model = _mediator.Send(new ConvertToCommonDefendantAngularModel.Request(commonDefendant)).Result;
            return new AngularResponseModel<CommonDefendantAngularModel>(model, alert);
        }

        protected override AngularResponseModel<CommonDefendantAngularModel> Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new AngularResponseModel<CommonDefendantAngularModel>(null, alert);
            }

            var commonDefendant = _mediator.GetCommonDefendant(request.Id); // checked

            return Update(commonDefendant, request);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<AngularResponseModel<CommonDefendantAngularModel>>, IHavePopulateCommonDefendantFieldsAngular
        {
            [TsNull]
            public string Alias { get; set; }
            [TsNull]
            public DropDownListRequestModelHavingSelectedValueWithKey BusinessIncorporationState { get; set; } = new DropDownListRequestModelHavingSelectedValueWithKey();
            [TsNull]
            public DropDownListRequestModelHavingSelectedValueWithKey BusinessStatus { get; set; } = new DropDownListRequestModelHavingSelectedValueWithKey();
            [TsNotNull]
            public DropDownListRequestModelHavingSelectedValueWithKey Capacity { get; set; } = new DropDownListRequestModelHavingSelectedValueWithKey();
            [TsNull]
            public string CommonServicePartyId { get; set; }
            [TsNotNull]
            public DropDownListRequestModelHavingSelectedValueWithKey DefendantType { get; set; } = new DropDownListRequestModelHavingSelectedValueWithKey();
            [TsNull]
            public string Information { get; set; }
            [TsNull]
            public string LienReference { get; set; }
            [TsNull]
            public AddressRequestModel MailingAddress { get; set; }
            [TsNotNull]
            public string Name { get; set; } = "";
            [TsNull]
            public AngularPhoneModel Phone { get; set; }
            [TsNull]
            public DropDownListRequestModelHavingSelectedValueWithKey SecretaryOfStateType { get; set; } = new DropDownListRequestModelHavingSelectedValueWithKey();
            [TsNull]
            public string ServiceParty { get; set; }
            [TsNull]
            public AddressRequestModel ServiceAddress { get; set; }
            [TsNotNull]
            public DropDownListRequestModelHavingSelectedValueWithKey ServicePartyType { get; set; } = new DropDownListRequestModelHavingSelectedValueWithKey();
            [TsNotNull]
            public DropDownListRequestModelHavingSelectedValueWithKey ServiceType { get; set; } = new DropDownListRequestModelHavingSelectedValueWithKey();
            [TsNotNull]
            public string Description { get; set; } = "";
            [TsNull]
            public string SpecialInstructions { get; set; }
            [TsNotNull, NotNull, ValidationType(typeof(CommonDefendant))]
            public string Id { get; set; } = "";
        }
    }
}