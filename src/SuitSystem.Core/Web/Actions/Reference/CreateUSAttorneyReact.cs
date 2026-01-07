using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Reference.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class CreateUSAttorneyReact : RequestHandler<CreateUSAttorneyReact.Request, ReactResponseModel<USAttorneyReactModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public CreateUSAttorneyReact(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private ReactResponseModel<USAttorneyReactModel> Save(IHavePopulateUSAttorneyFieldsReact request)
        {
            var federalAttorney = new USAttorney();

            var populateAlert = _mediator.Send(new PopulateUsAttorneyReact.Request(request, federalAttorney)).Result;
            if (!populateAlert.IsSuccess())
            {
                return new ReactResponseModel<USAttorneyReactModel>(null, populateAlert);
            }

            var notification = _mediator.SaveToSqlServer(federalAttorney);
            var alert = notification.BuildAlert<USAttorney>(Operation.Save);
            var model = _mediator.Send(new ConvertToUsAttorneyReactModel.Request(federalAttorney)).Result;
            return new ReactResponseModel<USAttorneyReactModel>(model, alert);
        }

        protected override ReactResponseModel<USAttorneyReactModel> Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new ReactResponseModel<USAttorneyReactModel>(null, alert);
            }
            return Save(request);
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
        }
    }
}