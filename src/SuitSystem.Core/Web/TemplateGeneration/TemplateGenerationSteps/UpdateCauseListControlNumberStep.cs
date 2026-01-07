using System.Collections.Generic;

using JetBrains.Annotations;

using MediatR;

using MvbaCore;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Xpertdoc.TemplateData;
using SuitSystem.Core.Xpertdoc.TemplateSteps;

namespace SuitSystem.Core.Web.TemplateGeneration.TemplateGenerationSteps
{
    [UsedImplicitly]
    public class UpdateCauseListControlNumberStep : IUpdateCauseListControlNumberStep
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public UpdateCauseListControlNumberStep(
            IMediator mediator)
        {
            _mediator = mediator;
        }
        public Notification Execute(DocumentType documentType, TemplateData templateData, IEnumerable<Case> cases)
        {
            var orderNumber = 1;
            foreach (var @case in cases)
            {
                @case.CauseListControlNumber = templateData.CauseListControlNumber;
                @case.CauseListDisplayOrderNumber = orderNumber++;
                _mediator.SaveToSqlServer(@case);
            }

            return Notification.Empty;
        }
    }
}