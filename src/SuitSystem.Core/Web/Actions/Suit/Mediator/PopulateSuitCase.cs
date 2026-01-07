using System;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Extensions;

namespace SuitSystem.Core.Web.Actions.Suit.Mediator
{
    [UsedImplicitly]
    public sealed class PopulateSuitCase : RequestHandler<PopulateSuitCase.Request, Alert>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public PopulateSuitCase(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        public Alert Populate(IHavePopulateSuitCaseFields source, Case @case)
        {
            if (!source.IsValid<Case>(out var alert))
            {
                return alert;
            }

            // handle fields in same order as they are listed on the page
            var currentDateTime = _mediator.CurrentDateTime();
            if (@case.Id == 0 && @case.DateCreated == DateTime.MinValue)
            {
                @case.DateCreated = currentDateTime;
                if (string.IsNullOrEmpty(@case.ControlNumber))
                {
                    @case.ControlNumber = _mediator.Send(new GetNewControlNumber.Request()).Result;
                }
            }

            @case.SuitType = SuitType.GetFor(source.SuitType.SelectedKey);
            @case.PlaintiffStyling = source.PlaintiffStyling?.Trim();
            @case.DefendantStyling = source.DefendantStyling?.Trim();
            var fileDate = source.FileDate.TryGetDate();
            @case.FileDate = fileDate;

            var latestPetitionAmendFileDate = source.LatestPetitionAmendFileDate.TryGetDate();
            @case.LatestPetitionAmendFileDate = latestPetitionAmendFileDate;
            var latestInterventionAmendFileDate = source.LatestInterventionAmendFileDate.TryGetDate();
            @case.LatestInterventionAmendFileDate = latestInterventionAmendFileDate;
            @case.FilingCounty = GetCountiesDropDownList.TryGetSelectedCounty(source.County);
            @case.FilingCourtType = CourtType.GetFor(source.CourtType?.SelectedValue?.Key);
            @case.FilingCourt = source.CourtNumber?.SelectedValue?.Id > 0 ? _mediator.GetStateCourt(source.CourtNumber.SelectedValue.Id) : null;
            @case.LegalAssistant = _mediator.GetLegalAssistant(source.LegalAssistant.SelectedValue?.Key);

            @case.JudgmentType = JudgmentType.GetFor(source.JudgmentType?.SelectedValue?.Key);
            var judgmentDate = source.JudgmentDate.TryGetDate();
            @case.JudgmentDate = judgmentDate;

            if (judgmentDate.HasValue && @case.JudgmentType is null)
            {
                return Alert.Failure("Select a Judgment Type before setting the Judgment Date.");
            }

            @case.ShouldBeDeleted = source.ShouldBeDeleted;
            if (@case.CauseNumber != source.CauseNumber && !string.IsNullOrEmpty(@case.CauseNumber))
            {
                @case.CaseTrackingId = null;
            }
            @case.CauseNumber = source.CauseNumber?.Trim().EmptyToNull();
            @case.CaseAlert = source.CaseAlert;

            return Alert.Empty();
        }

        protected override Alert Handle(Request request)
        {
            return Populate(request.Source, request.Case);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            public Request([NotNull] IHavePopulateSuitCaseFields source, [NotNull] Case @case)
            {
                Case = @case;
                Source = source;
            }

            public Case Case { get; }
            public IHavePopulateSuitCaseFields Source { get; }
        }
    }
}