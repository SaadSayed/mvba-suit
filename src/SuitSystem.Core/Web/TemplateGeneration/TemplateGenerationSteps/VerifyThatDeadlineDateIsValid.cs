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
    public class VerifyThatDeadlineDateIsValid : IVerifyThatDeadlineDateIsValid
    {
        // ReSharper disable once MemberCanBePrivate.Global
        public const string DeadlineDateIsRequired = "Deadline Date is required.";
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public VerifyThatDeadlineDateIsValid(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        public IEnumerable<DocumentGenerationStepResult> Execute(TemplateData templateData, SelectedData selectedData)
        {
            var notification = _mediator.Send(new ValidateNullableDate.Request(templateData.DeadlineDate, "Deadline Date")).Result;
            if (notification.IsValid)
            {
                if (!templateData.DeadlineDate.HasValue)
                {
                    notification.Add(Notification.ErrorFor(DeadlineDateIsRequired));
                }
            }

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