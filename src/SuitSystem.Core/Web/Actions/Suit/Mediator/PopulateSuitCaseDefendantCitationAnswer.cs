using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Web.Extensions;

namespace SuitSystem.Core.Web.Actions.Suit.Mediator
{
    [UsedImplicitly]
    public sealed class PopulateSuitCaseDefendantCitationAnswer : RequestHandler<PopulateSuitCaseDefendantCitationAnswer.Request, Alert>
    {
        public const string ErrorMessageNoDefendantsWereSelectedPleaseSelectADefendantToSaveTheAnswer = "No defendants were selected. Please select a defendant to save the answer";
        // ReSharper disable once MemberCanBePrivate.Global
        public const string ErrorMessagePleaseUpdateAllTheAttorneyDetailsIncludingBarNumberToSaveTheAnswer = "Please update all the attorney details including Bar Number to save the answer";

        private readonly IMediator _mediator;


        [System.Diagnostics.DebuggerStepThrough]
        public PopulateSuitCaseDefendantCitationAnswer(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert Populate(IHavePopulateAnswerFields source, Answer answer)
        {
            if (!source.IsValid<Answer>(out var alert))
            {
                return alert;
            }

            PopulateNonMvbaAttorney.LogAttorneyChanges(answer.Attorney, source.Attorney, typeof(Answer), answer.Id);

            var attorney = answer.Attorney ?? new NonMvbaAttorney();

            var populateAlert = _mediator.Send(new PopulateNonMvbaAttorney.Request(attorney, source.Attorney)).Result;
            if (!populateAlert.IsSuccess())
            {
                return populateAlert;
            }

            answer.Attorney = attorney;

            answer.AnswerType = AnswerType.GetFor(source.AnswerTypeKey);
            if (answer.AnswerType == AnswerType.AdLitem)
            {
                var adLitemAppointmentDate = source.AdLitemAppointmentDate.TryGetDate();
                answer.AdLitemAppointmentDate = adLitemAppointmentDate;
            }
            answer.AnswerDate = source.AnswerDate.TryGetDate();


            if (!UpdateDefendants(source, answer, out var defendantAlert))
            {
                return defendantAlert;
            }

            {
                if (answer.AnswerType.NeedsAttorney)
                {
                    if (answer.Attorney?.Name is null)
                    {
                        return Alert.Failure("Attorney information is required for " + answer.AnswerType.Description + " answers.");
                    }

                    if (!answer.Attorney.IsValid())
                    {
                        return Alert.Failure(ErrorMessagePleaseUpdateAllTheAttorneyDetailsIncludingBarNumberToSaveTheAnswer);
                    }
                }

                if (answer.Defendants.Count == 0)
                {
                    return Alert.Failure(ErrorMessageNoDefendantsWereSelectedPleaseSelectADefendantToSaveTheAnswer);
                }
            }

            return Alert.Empty();
        }

        private static bool UpdateDefendants(IHavePopulateAnswerFields source, Answer answer, out Alert alert)
        {
            var answerDefendants = answer.Defendants.ToList();
            var selectedDefendantIds = source.AnswerDefendants.Where(y => y.Selected).Select(y => y.Id);
            foreach (var defendant in answerDefendants.Where(x => !selectedDefendantIds.Contains(x.Id)))
            {
                answer.Defendants.Remove(defendant);
                defendant.Answers.Remove(answer);
            }

            var caseDefendantLookup = answer.Case.Defendants.ToDictionary(x => x.Id);
            var selectedDefendants = new List<Defendant>();
            foreach (var defendantId in selectedDefendantIds)
            {
                if (!caseDefendantLookup.TryGetValue(defendantId, out var defendant))
                {
                    alert = Alert.Failure("Case "+answer.Case.ControlNumber+" does not have a defendant with id "+defendantId);
                    return false;
                }
                selectedDefendants.Add(defendant);
            }

            foreach (var defendant in selectedDefendants)
            {
                answer.Defendants.Add(defendant);
//				defendant.Answers.Add(answer);
            }

            alert = null;
            return true;
        }

        protected override Alert Handle(Request request)
        {
            return Populate(request.Model, request.Answer);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            public Request(IHavePopulateAnswerFields model, Answer answer)
            {
                Model = model;
                Answer = answer;
            }

            public IHavePopulateAnswerFields Model { get; }
            public Answer Answer { get; }
        }
    }
}