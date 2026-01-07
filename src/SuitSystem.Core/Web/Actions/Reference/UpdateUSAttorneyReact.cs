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
    public sealed class UpdateUSAttorneyReact : RequestHandler<UpdateUSAttorneyReact.Request, ReactResponseModel<USAttorneyReactModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public UpdateUSAttorneyReact(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private ReactResponseModel<USAttorneyReactModel> Update(USAttorney usAttorney, IHavePopulateUSAttorneyFieldsReact request)
        {

            var populateAlert = _mediator.Send(new PopulateUsAttorneyReact.Request(request, usAttorney)).Result;
            if (!populateAlert.IsSuccess())
            {
                return new ReactResponseModel<USAttorneyReactModel>(null, populateAlert);
            }

            var notification = _mediator.SaveToSqlServer(usAttorney);
            var alert = notification.BuildAlert<USAttorney>(Operation.Save);
            var model = _mediator.Send(new ConvertToUsAttorneyReactModel.Request(usAttorney)).Result;
            return new ReactResponseModel<USAttorneyReactModel>(model, alert);
        }

        protected override ReactResponseModel<USAttorneyReactModel> Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new ReactResponseModel<USAttorneyReactModel>(null, alert);
            }

            var federalAttorney = _mediator.GetUsAttorney(request.Id); // checked

            return Update(federalAttorney, request);
        }

        [ExportTsInterface, TsIgnoreBase]
        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<ReactResponseModel<USAttorneyReactModel>>, IHavePopulateUSAttorneyFieldsReact
        {
            [TsNotNull]
            public RequestUsAddressModelWithCounty Address { get; set; } = new RequestUsAddressModelWithCounty();
            [TsNotNull]
            public string CourtDistrict { get; set; } = "";
            [TsNotNull]
            public string CourtDivision { get; set; } = "";
            [TsNotNull, NotNull, ValidationType(typeof(USAttorney))]
            public string Id { get; set; } = "";
        }
    }
}