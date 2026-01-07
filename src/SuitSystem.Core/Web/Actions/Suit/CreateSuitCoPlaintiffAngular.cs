using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Suit.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Suit
{
    [UsedImplicitly]
    public sealed class CreateSuitCoPlaintiffAngular : RequestHandler<CreateSuitCoPlaintiffAngular.Request, AngularResponseModel<SuitCoPlaintiffModel>>
    {
        // ReSharper disable once MemberCanBePrivate.Global
        public const string MessageNewCoPlaintiffsCannotBeAddedBecauseTheCaseHasAJudgmentDate = "New Co-Plaintiffs cannot be added because the Case has a Judgment Date.";

        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public CreateSuitCoPlaintiffAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private AngularResponseModel<SuitCoPlaintiffModel> Save(Case @case, IHavePopulateSuitCoPlaintiffFields request)
        {
            if (@case.HasJudgment)
            {
                return new AngularResponseModel<SuitCoPlaintiffModel>
                {
                    Alert = Alert.Failure(MessageNewCoPlaintiffsCannotBeAddedBecauseTheCaseHasAJudgmentDate)
                };
            }

            var party = new Party();

            var populateAlert = _mediator.Send(new PopulateSuitCaseCoPlaintiff.Request(request, party)).Result;
            if (!populateAlert.IsSuccess())
            {
                return new AngularResponseModel<SuitCoPlaintiffModel>(null, populateAlert);
            }

            party.Case = @case;

            @case.Parties.Add(party);
            var notification = _mediator.SaveToSqlServer(party);
            var alert = notification.ToAlert("Co-Plaintiff was successfully saved");
            var model = _mediator.Send(new ConvertToSuitCaseCoPlaintiffModel.Request(party)).Result;
            return new AngularResponseModel<SuitCoPlaintiffModel>(model, alert);
        }

        protected override AngularResponseModel<SuitCoPlaintiffModel> Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new AngularResponseModel<SuitCoPlaintiffModel>(null, alert);
            }
            var @case = _mediator.GetSuitCase(request.CaseId); // checked

            return Save(@case, request);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<AngularResponseModel<SuitCoPlaintiffModel>>, IHavePopulateSuitCoPlaintiffFields
        {
            [TsNotNull, NotNull, ValidationType(typeof(Case))]
            public string CaseId { get; set; } = "";
            [TsNotNull]
            public DropDownListRequestModelHavingSelectedValueWithId CoPlaintiff { get; set; } = new DropDownListRequestModelHavingSelectedValueWithId();
        }
    }
}