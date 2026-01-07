using JetBrains.Annotations;

using MediatR;

using MvbaCore;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Service;
using SuitSystem.Core.Xpertdoc.Converters;
using SuitSystem.Core.Xpertdoc.TemplateData;
using SuitSystem.Core.Xpertdoc.TemplateSteps;

namespace SuitSystem.Core.Web.TemplateGeneration.TemplateGenerationSteps
{
    [UsedImplicitly]
    public class SaleTemplateGenerationStep : ISaleDocumentGenerationStep
    {
        private readonly IMediator _mediator;
        private readonly ISingleCaseTemplateDataConverter _singleCaseTemplateDataConverter;

        [System.Diagnostics.DebuggerStepThrough]
        public SaleTemplateGenerationStep(
            ISingleCaseTemplateDataConverter singleCaseTemplateDataConverter,
            IMediator mediator)
        {
            _singleCaseTemplateDataConverter = singleCaseTemplateDataConverter;
            _mediator = mediator;
        }

        public Notification Execute(TemplateData templateData, SelectedData selectedData)
        {
            var saleTemplateData = _singleCaseTemplateDataConverter.Convert<SaleTemplateData>(templateData, selectedData);
            var notification = CanGenerateSaleDocument.GetFor(selectedData.DocumentType).CanGenerateDocument(saleTemplateData);
            if (!notification.IsValid)
            {
                return notification;
            }

            notification = _mediator.Send(new GenerateAndSaveSaleTemplate.Request(templateData, selectedData.DocumentType, selectedData.Sale, saleTemplateData)).Result;
            return notification;
        }
    }
}