using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Service;
using SuitSystem.Core.Xpertdoc.Converters;
using SuitSystem.Core.Xpertdoc.TemplateData;
using SuitSystem.Core.Xpertdoc.TemplateSteps;

namespace SuitSystem.Core.Web.TemplateGeneration.TemplateGenerationSteps
{
    [UsedImplicitly]
    public class BankruptcyTemplateGenerationStep : IBankruptcyTemplateGenerationStep
    {
        private readonly IMediator _mediator;
        private readonly ISingleCaseTemplateDataConverter _singleCaseTemplateDataConverter;

        [System.Diagnostics.DebuggerStepThrough]
        public BankruptcyTemplateGenerationStep(
            ISingleCaseTemplateDataConverter singleCaseTemplateDataConverter,
            IMediator mediator)
        {
            _singleCaseTemplateDataConverter = singleCaseTemplateDataConverter;
            _mediator = mediator;
        }

        public DocumentGenerationStepResult Execute(TemplateData templateData, SelectedData selectedData)
        {
            var xpertdocTemplateData = _singleCaseTemplateDataConverter.Convert<BankruptcyTemplateData>(templateData, selectedData);

            var notification = _mediator.Send(new GenerateAndSaveBankruptcyTemplate.Request(templateData, selectedData, selectedData.BankruptcyCase, xpertdocTemplateData)).Result;
            return new DocumentGenerationStepResult
            {
                BankruptcyCase = selectedData.BankruptcyCase,
                DocumentType = selectedData.DocumentType,
                Result = notification
            };
        }
    }
}