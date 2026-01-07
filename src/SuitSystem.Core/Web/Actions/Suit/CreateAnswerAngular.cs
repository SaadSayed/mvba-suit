using System.Collections.Generic;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Suit.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Suit
{
    [UsedImplicitly]
    public sealed class CreateAnswerAngular : RequestHandler<CreateAnswerAngular.Request, AngularResponseModel<AnswerModel>>
    {
        // ReSharper disable once MemberCanBePrivate.Global

        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public CreateAnswerAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private AngularResponseModel<AnswerModel> Save(Case @case, IHavePopulateAnswerFields request)
        {
            var answer = new Answer
            {
                Case = @case
            };

            var populateAlert = _mediator.Send(new PopulateSuitCaseDefendantCitationAnswer.Request(request, answer)).Result;
            if (!populateAlert.IsSuccess())
            {
                return new AngularResponseModel<AnswerModel>(null, populateAlert);
            }

            var notification = _mediator.SaveToSqlServer(answer);
            var alert = notification.BuildAlert<Answer>(Operation.Save);
            var model = _mediator.Send(new ConvertToAnswerModel.Request(answer)).Result;
            return new AngularResponseModel<AnswerModel>(model, alert);
        }

        [System.Diagnostics.DebuggerStepThrough]
        protected override AngularResponseModel<AnswerModel> Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new AngularResponseModel<AnswerModel>(null, alert);
            }
            var @case = _mediator.GetSuitCase(request.CaseId); // checked

            return Save(@case, request);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<AngularResponseModel<AnswerModel>>, IHavePopulateAnswerFields
        {
            [TsNull]
            public string AnswerDate { get; set; }
            [TsNull]
            public string AdLitemAppointmentDate { get; set; }
            [TsNotNull]
            public string AnswerTypeKey { get; set; } = "";
            [TsNull]
            public AttorneyAngularModel Attorney { get; set; }
            [TsNotNull, NotNull, ValidationType(typeof(Case))]
            public string CaseId { get; set; } = "";
            [TsNotNull]
            public IList<SelectedValueWithIdAndSelected> AnswerDefendants { get; set; } = new List<SelectedValueWithIdAndSelected>();
        }
    }
}