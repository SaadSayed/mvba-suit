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
    public sealed class UpdateUSAttorneyAngular : RequestHandler<UpdateUSAttorneyAngular.Request, AngularResponseModel<USAttorneyAngularModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public UpdateUSAttorneyAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private AngularResponseModel<USAttorneyAngularModel> Update(USAttorney usAttorney, IHavePopulateUSAttorneyFieldsAngular request)
        {

            var populateAlert = _mediator.Send(new PopulateUsAttorneyAngular.Request(request, usAttorney)).Result;
            if (!populateAlert.IsSuccess())
            {
                return new AngularResponseModel<USAttorneyAngularModel>(null, populateAlert);
            }

            var notification = _mediator.SaveToSqlServer(usAttorney);
            var alert = notification.BuildAlert<USAttorney>(Operation.Save);
            var model = _mediator.Send(new ConvertToUsAttorneyAngularModel.Request(usAttorney)).Result;
            return new AngularResponseModel<USAttorneyAngularModel>(model, alert);
        }

        protected override AngularResponseModel<USAttorneyAngularModel> Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new AngularResponseModel<USAttorneyAngularModel>(null, alert);
            }

            var federalAttorney = _mediator.GetUsAttorney(request.Id); // checked

            return Update(federalAttorney, request);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<AngularResponseModel<USAttorneyAngularModel>>, IHavePopulateUSAttorneyFieldsAngular
        {
            [TsNotNull]
            public AddressRequestModel Address { get; set; } = new AddressRequestModel();
            [TsNotNull]
            public DropDownListRequestModelHavingSelectedValueWithKey CourtDistrict { get; set; } = new DropDownListRequestModelHavingSelectedValueWithKey();
            [TsNotNull]
            public string CourtDivision { get; set; } = "";
            [TsNotNull, NotNull, ValidationType(typeof(USAttorney))]
            public string Id { get; set; } = "";
        }
    }
}