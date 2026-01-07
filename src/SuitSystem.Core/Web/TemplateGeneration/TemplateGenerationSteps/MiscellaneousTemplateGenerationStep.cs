using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using log4net;

using MediatR;

using MvbaCore;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Service;
using SuitSystem.Core.Xpertdoc;
using SuitSystem.Core.Xpertdoc.Converters;
using SuitSystem.Core.Xpertdoc.TemplateData;
using SuitSystem.Core.Xpertdoc.TemplateSteps;

namespace SuitSystem.Core.Web.TemplateGeneration.TemplateGenerationSteps
{
    [UsedImplicitly]
    public class MiscellaneousTemplateGenerationStep : IMiscellaneousTemplateGenerationStep
    {
        private static readonly ILog aeridyAndDevLogger = LogManager.GetLogger(ChatAeridyAndDevAppender.ConfigLabel);
        private readonly IMediator _mediator;

        private readonly IMultipleDefendantsTemplateDataConverter _multipleDefendantsTemplateDataConverter;

        [System.Diagnostics.DebuggerStepThrough]
        public MiscellaneousTemplateGenerationStep(
            IMultipleDefendantsTemplateDataConverter multipleDefendantsTemplateDataConverter,
            IMediator mediator)
        {
            _multipleDefendantsTemplateDataConverter = multipleDefendantsTemplateDataConverter;
            _mediator = mediator;
        }

        public IEnumerable<DocumentGenerationStepResult> Execute(TemplateData templateData, SelectedData selectedData)
        {
            var resultList = new List<DocumentGenerationStepResult>();
            try
            {
                var miscellaneousTemplateData = _multipleDefendantsTemplateDataConverter.Convert<MiscellaneousTemplateData>(templateData, selectedData);
                var @case = selectedData.Defendants.FirstOrDefault()?.Case ?? selectedData.CaseAttorneys.FirstOrDefault()?.Case;
                if (selectedData.DocumentType == DocumentType.WaiverOfService)
                {
                    @case = selectedData.DefendantsForWaiverOfService.FirstOrDefault()?.Case;
                }

                var notification = _mediator.Send(new GenerateAndSaveSuitTemplate.Request(templateData, selectedData.DocumentType, @case, miscellaneousTemplateData)).Result;
                resultList.Add(GetDocumentGenerationResult(selectedData, notification));
            }
            catch (TemplateGenerationException exception)
            {
                aeridyAndDevLogger.Error("Exception generating " + selectedData.DocumentType + " -- " + exception.Message, exception);

                resultList.Add(GetDocumentGenerationResult(selectedData, Notification.ErrorFor("Error generating {0} letter: {1}", selectedData.DocumentType.Description, exception.Message)));
            }
            catch (Exception exception)
            {
                aeridyAndDevLogger.Error("Exception generating " + selectedData.DocumentType + " -- " + exception.Message, exception);

                resultList.Add(GetDocumentGenerationResult(selectedData, Notification.ErrorFor("Error generating {0} letter", selectedData.DocumentType.Description)));
            }

            return resultList;
        }

        private static DocumentGenerationStepResult GetDocumentGenerationResult(SelectedData selectedData, Notification notification)
        {
            return new DocumentGenerationStepResult
            {
                Case = selectedData.Case,
                Defendants = selectedData.Defendants,
                DocumentType = selectedData.DocumentType,
                Result = notification
            };
        }
    }
}