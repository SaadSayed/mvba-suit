using System.Collections.Generic;

using JetBrains.Annotations;

using MediatR;

using MvbaCore;

using SuitSystem.Core.Domain.Validators;
using SuitSystem.Core.Xpertdoc.TemplateData;
using SuitSystem.Core.Xpertdoc.TemplateSteps;

namespace SuitSystem.Core.Web.TemplateGeneration.TemplateGenerationSteps
{
    [UsedImplicitly]
    public class VerifyThatLetterDateIsValid : IVerifyThatLetterDateIsValid
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public VerifyThatLetterDateIsValid(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        public IEnumerable<DocumentGenerationStepResult> Execute(TemplateData templateData, SelectedData selectedData)
        {
            var notification = _mediator.Send(new ValidateNullableDate.Request(templateData.LetterDate, "Letter Date")).Result;
            return new List<DocumentGenerationStepResult>
            {
                new DocumentGenerationStepResult
                {
                    Case = selectedData.Case,
                    Defendants = selectedData.Defendants,
                    DocumentType = selectedData.DocumentType,
                    Result = notification.IsValid
                        ? Notification.Empty
                        : Notification.ErrorFor(notification.ToString())
                }
            };
        }
    }
}