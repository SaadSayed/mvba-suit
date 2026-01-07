using JetBrains.Annotations;

using MediatR;

using MvbaCore;

using SuitSystem.Core.Domain.Validators;
using SuitSystem.Core.Xpertdoc.TemplateData;
using SuitSystem.Core.Xpertdoc.TemplateSteps;

namespace SuitSystem.Core.Web.TemplateGeneration.TemplateGenerationSteps
{
    [UsedImplicitly]
    public class VerifyThatPublicationDatesAreValid : IVerifyThatPublicationDatesAreValid
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public VerifyThatPublicationDatesAreValid(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        public DocumentGenerationStepResult Execute(TemplateData templateData, SelectedData selectedData)
        {
            var notification = _mediator.Send(new ValidateNullableDate.Request(templateData.FirstPublicationDate, "1st Pub Date")).Result;
            notification.Add(_mediator.Send(new ValidateNullableDate.Request(templateData.SecondPublicationDate, "2nd Pub Date")).Result);

            return new DocumentGenerationStepResult
            {
                Case = selectedData.Case,
                DocumentType = selectedData.DocumentType,
                Result = notification.IsValid
                    ? Notification.Empty
                    : Notification.ErrorFor(notification.ToString())
            };
        }
    }
}