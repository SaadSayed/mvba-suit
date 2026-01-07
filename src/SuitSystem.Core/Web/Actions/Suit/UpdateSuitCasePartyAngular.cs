using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Suit.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

using Party = SuitSystem.Core.Domain.Party;

namespace SuitSystem.Core.Web.Actions.Suit
{
    [UsedImplicitly]
    public sealed class UpdateSuitCasePartyAngular : RequestHandler<UpdateSuitCasePartyAngular.Request, AngularResponseModel<SuitCasePartyModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public UpdateSuitCasePartyAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private AngularResponseModel<SuitCasePartyModel> Update(Party party, IHavePopulatePartyFields request)
        {
            var populateAlert = _mediator.Send(new PopulateParty.Request(request, party)).Result;
            if (!populateAlert.IsSuccess())
            {
                return new AngularResponseModel<SuitCasePartyModel>(null, populateAlert);
            }

            var notification = _mediator.SaveToSqlServer(party);
            var model = _mediator.Send(new ConvertToPartyModel.Request(party)).Result;
            return new AngularResponseModel<SuitCasePartyModel>(model, notification.ToAlert($"{party.PartyType.Description} was successfully updated."));
        }

        protected override AngularResponseModel<SuitCasePartyModel> Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new AngularResponseModel<SuitCasePartyModel>(null, alert);
            }

            var party = _mediator.GetParty(request.Id); // checked

            return Update(party, request);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<AngularResponseModel<SuitCasePartyModel>>, IHavePopulatePartyFields
        {
            [TsNotNull, NotNull, ValidationType(typeof(Party))]
            public string Id { get; set; } = "";
            [TsNotNull]
            public DropDownListRequestModelHavingSelectedValueWithKey MvbaClient { get; set; } = new DropDownListRequestModelHavingSelectedValueWithKey();
            [TsNull]
            public string Name { get; set; }
            [TsNull]
            public AttorneyAngularModel Attorney { get; set; } = new AttorneyAngularModel();
            [TsNotNull]
            public RadioButtonListRequestModelHavingSelectedKey PartyType { get; set; } = new RadioButtonListRequestModelHavingSelectedKey();
            public bool InterventionWasFiled { get; set; }
            [TsNull]
            public string InterventionDate { get; set; }
        }
    }
}