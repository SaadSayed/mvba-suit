using System.Collections.Generic;

using JetBrains.Annotations;

using MediatR;

using MvbaCore;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Service;
using SuitSystem.Core.Xpertdoc.Converters;
using SuitSystem.Core.Xpertdoc.TemplateData;
using SuitSystem.Core.Xpertdoc.TemplateSteps;

namespace SuitSystem.Core.Web.TemplateGeneration.TemplateGenerationSteps
{
    [UsedImplicitly]
    public class CauseListTemplateGenerationStep : ICauseListTemplateGenerationStep
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public CauseListTemplateGenerationStep(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        public Notification Execute(DocumentType documentType, TemplateData templateData, IEnumerable<Case> cases)
        {
            var causeListTemplateData = _mediator.Send(new ConvertToCauseListTemplateData.Request(cases, templateData.CauseListControlNumber, templateData.IncludeAccountNumbers, documentType)).Result;
            if (!causeListTemplateData.Item2.IsValid)
            {
                return causeListTemplateData.Item2;
            }
            //causeListTemplateData.SerializeToJsonFile(@"D:\projects\Enterprise\WorkingCopy\src\SuitSystem.Xpertdoc.TemplateGenerators.Tests\CodeGeneration\TestData\CauseListTemplateData.json");

            return _mediator.Send(new GenerateAndSaveSuitTemplate.Request(templateData, documentType, new Case(), causeListTemplateData.Item1)).Result;
        }
    }
}