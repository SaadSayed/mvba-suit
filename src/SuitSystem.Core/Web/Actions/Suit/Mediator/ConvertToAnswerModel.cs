using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Suit.Mediator
{
    [UsedImplicitly]
    public sealed class ConvertToAnswerModel : RequestHandler<ConvertToAnswerModel.Request, AnswerModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public ConvertToAnswerModel(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        protected override AnswerModel Handle(Request request)
        {
            return Convert(request.Answer);
        }

        private AnswerModel Convert(Answer answer)
        {
            var suitCase = _mediator.ToRavenSuitCase(answer.Case);

            var answerModel = _mediator.Send(new GetBaseAnswerModel.Request(suitCase, answer.AnswerType)).Result;
            answerModel.Id = answer.Id.ToString();
            answerModel.CaseId = suitCase.CaseId;
            answerModel.IsDeactivated = suitCase.Inactive;
            answerModel.AnswerDate = answer.AnswerDate;
            answerModel.AdLitemAppointmentDate = answer.AdLitemAppointmentDate;
            answerModel.AnswerDefendants.ForEach(x => x.Selected = answer.Defendants.Any(y => y.Id == x.Id));

            var attorney = answer.Attorney;
            if (attorney is null)
            {
                answerModel.Attorney = new AttorneyAngularModel
                {
                    IsDeactivated = answerModel.IsDeactivated
                };
                return answerModel;
            }

            answerModel.Attorney.Name = attorney.Name;
            answerModel.Attorney.SearchName = attorney.Name;
            answerModel.Attorney.FirmName = attorney.FirmName;
            answerModel.Attorney.SearchBarNumber = attorney.BarNumber;
            answerModel.Attorney.BarNumber = attorney.BarNumber;
            answerModel.Attorney.Email = attorney.EmailAddress;
            answerModel.Attorney.Address = _mediator.Send(new ConvertToAngularUsAddressModel.Request(attorney.Address)).Result;
            answerModel.Attorney.Phone = _mediator.Send(new ConvertToAngularPhoneModel.Request(attorney.Phone)).Result;
            answerModel.Attorney.Fax = _mediator.Send(new ConvertToAngularPhoneModel.Request(attorney.Fax)).Result;
            answerModel.Attorney.EFileTexasServiceContactGuid = attorney.EFileTexasServiceContactGuid;
            answerModel.Attorney.EFileTexasServiceContactEmail = attorney.EFileTexasServiceContactEmail;
            answerModel.Attorney.EFileTexasServiceContactLastUpdated = attorney.EFileTexasServiceContactLastUpdated;
            answerModel.Attorney.IsDeactivated = answerModel.IsDeactivated;
            return answerModel;
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<AnswerModel>
        {
            public Request(Answer answer)
            {
                Answer = answer;
            }

            public Answer Answer { get; }
        }
    }
}