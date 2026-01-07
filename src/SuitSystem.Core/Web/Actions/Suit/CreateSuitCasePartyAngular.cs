using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Suit.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Suit
{
    [UsedImplicitly]
    public sealed class CreateSuitCasePartyAngular : RequestHandler<CreateSuitCasePartyAngular.Request, AngularResponseModel<SuitCasePartyModel>>
    {
        public const string MessageNewCoPlaintiffsCannotBeAddedBecauseTheCaseHasAJudgmentDate = "New Co-Plaintiffs cannot be added because the Case has a Judgment Date.";

        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public CreateSuitCasePartyAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private AngularResponseModel<SuitCasePartyModel> Save(Case @case, IHavePopulatePartyFields request)
        {
            var party = new Party();

            var populateAlert = _mediator.Send(new PopulateParty.Request(request, party)).Result;
            if (!populateAlert.IsSuccess())
            {
                return new AngularResponseModel<SuitCasePartyModel>(null, populateAlert);
            }

            party.Case = @case;
            party.PartyType = SuitCaseEntityType.GetFor(request.PartyType.SelectedKey);

            @case.Parties.Add(party);
            var notification = _mediator.SaveToSqlServer(party);
            var alert = notification.ToAlert($"{party.PartyType.Description} was successfully saved");
            var model = _mediator.Send(new ConvertToPartyModel.Request(party)).Result;
            return new AngularResponseModel<SuitCasePartyModel>(model, alert);
        }

        protected override AngularResponseModel<SuitCasePartyModel> Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new AngularResponseModel<SuitCasePartyModel>(null, alert);
            }

            var @case = _mediator.GetSuitCase(request.CaseId); // checked
            
            return Save(@case, request);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<AngularResponseModel<SuitCasePartyModel>>, IHavePopulatePartyFields
        {
            [TsNotNull, NotNull, ValidationType(typeof(Case))]
            public string CaseId { get; set; } = "";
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