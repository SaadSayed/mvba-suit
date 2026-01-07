using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Service;
using SuitSystem.Core.Xpertdoc.Converters;
using SuitSystem.Core.Xpertdoc.TemplateData;
using SuitSystem.Core.Xpertdoc.TemplateSteps;

namespace SuitSystem.Core.Web.TemplateGeneration.TemplateGenerationSteps
{
    [UsedImplicitly]
    public class OrderOfSaleTemplateGenerationStep : IOrderOfSaleTemplateGenerationStep
    {
        private readonly IMediator _mediator;
        private readonly ISingleCaseTemplateDataConverter _singleCaseTemplateDataConverter;

        [System.Diagnostics.DebuggerStepThrough]
        public OrderOfSaleTemplateGenerationStep(
            ISingleCaseTemplateDataConverter singleCaseTemplateDataConverter,
            IMediator mediator)
        {
            _singleCaseTemplateDataConverter = singleCaseTemplateDataConverter;
            _mediator = mediator;
        }

        public DocumentGenerationStepResult Execute(TemplateData templateData, SelectedData selectedData)
        {
            var orderOfSaleTemplateData = _singleCaseTemplateDataConverter.Convert<OrderOfSaleTemplateData>(templateData,
                selectedData);
            // adLitemFeeTemplate.templateData.SerializeToJsonFile(@"D:\projects\Enterprise\WorkingCopy\src\SuitSystem.Xpertdoc.TemplateGenerators.Tests\CodeGeneration\TestData\OrderOfSaleTemplateData.json");

            var notification = _mediator.Send(new GenerateAndSaveSuitTemplate.Request(templateData, selectedData.DocumentType, selectedData.Case, orderOfSaleTemplateData)).Result;
            return new DocumentGenerationStepResult
            {
                Case = selectedData.Case,
                DocumentType = selectedData.DocumentType,
                Result = notification
            };
        }
    }
}