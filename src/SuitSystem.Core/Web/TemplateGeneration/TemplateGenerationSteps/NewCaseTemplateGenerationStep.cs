using JetBrains.Annotations;

using MediatR;

using MvbaCore;

using SuitSystem.Core.Service;
using SuitSystem.Core.Xpertdoc.Converters;
using SuitSystem.Core.Xpertdoc.TemplateData;
using SuitSystem.Core.Xpertdoc.TemplateSteps;

namespace SuitSystem.Core.Web.TemplateGeneration.TemplateGenerationSteps
{
    [UsedImplicitly]
    public class NewCaseTemplateGenerationStep : INewCaseTemplateGenerationStep
    {
        private readonly IMediator _mediator;
        private readonly ISingleCaseTemplateDataConverter _singleCaseTemplateDataConverter;

        [System.Diagnostics.DebuggerStepThrough]
        public NewCaseTemplateGenerationStep(
            ISingleCaseTemplateDataConverter singleCaseTemplateDataConverter,
            IMediator mediator)
        {
            _singleCaseTemplateDataConverter = singleCaseTemplateDataConverter;
            _mediator = mediator;
        }

        public DocumentGenerationStepResult Execute(TemplateData templateData, SelectedData selectedData)
        {
            if (templateData.GenerateWithoutDocument)
            {
                return new DocumentGenerationStepResult
                {
                    Case = selectedData.Case,
                    DocumentType = selectedData.DocumentType,
                    Result = Notification.Empty
                };
            }

            var xpertdocTemplateData = _singleCaseTemplateDataConverter.Convert<NewCaseTemplateData>(templateData, selectedData);
            //xpertDocTemplateData.SerializeToJsonFile(@"D:\projects\Enterprise\WorkingCopy\src\SuitSystem.Xpertdoc.TemplateGenerators.Tests\CodeGeneration\TestData\NewCaseTemplateData.json");

            var notification = _mediator.Send(new GenerateAndSaveSuitTemplate.Request(templateData, selectedData.DocumentType, selectedData.Case, xpertdocTemplateData)).Result;
            return new DocumentGenerationStepResult
            {
                Case = selectedData.Case,
                DocumentType = selectedData.DocumentType,
                Result = notification
            };
        }
    }
}