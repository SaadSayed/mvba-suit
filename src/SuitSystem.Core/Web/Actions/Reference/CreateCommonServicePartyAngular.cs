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
    public sealed class CreateCommonServicePartyAngular : RequestHandler<CreateCommonServicePartyAngular.Request, AngularResponseModel<CommonServicePartyAngularModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public CreateCommonServicePartyAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private AngularResponseModel<CommonServicePartyAngularModel> Save(IHavePopulateCommonServicePartyFieldsAngular request)
        {
            var commonServiceParty = new CommonServiceParty();

            var populateAlert = _mediator.Send(new PopulateCommonServicePartyAngular.Request(request, commonServiceParty)).Result;
            if (!populateAlert.IsSuccess())
            {
                return new AngularResponseModel<CommonServicePartyAngularModel>(null, populateAlert);
            }

            var notification = _mediator.SaveToSqlServer(commonServiceParty);
            var alert = notification.BuildAlert<CommonServiceParty>(Operation.Save);
            var model = _mediator.Send(new ConvertToCommonServicePartyAngularModel.Request(commonServiceParty)).Result;
            return new AngularResponseModel<CommonServicePartyAngularModel>(model, alert);
        }

        protected override AngularResponseModel<CommonServicePartyAngularModel> Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new AngularResponseModel<CommonServicePartyAngularModel>(null, alert);
            }
            return Save(request);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<AngularResponseModel<CommonServicePartyAngularModel>>, IHavePopulateCommonServicePartyFieldsAngular
        {
            [TsNotNull]
            public string Description { get; set; } = "";
            [TsNull]
            public AddressRequestModel ServiceAddress { get; set; }
            [TsNotNull]
            public DropDownListRequestModelHavingSelectedValueWithKey ServicePartyType { get; set; } = new DropDownListRequestModelHavingSelectedValueWithKey();
        }
    }
}