using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using log4net;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service;
using SuitSystem.Core.Xpertdoc;
using SuitSystem.Core.Xpertdoc.TemplateData;
using SuitSystem.Core.Xpertdoc.TemplateSteps;

namespace SuitSystem.Core.Web.TemplateGeneration.DocumentGenerator
{
    [UsedImplicitly]
    public class DocumentGeneratorForJudgment : IDocumentGeneratorForJudgment
    {
        private static readonly ILog aeridyAndDevLogger = LogManager.GetLogger(ChatAeridyAndDevAppender.ConfigLabel);
        private readonly IMediator _mediator;

        private readonly IMultipleJudgmentCasesTemplateGenerationStep[] _multipleJudgmentCasesTemplateGenerationSteps;

        [System.Diagnostics.DebuggerStepThrough]
        public DocumentGeneratorForJudgment(
            IEnumerable<IMultipleJudgmentCasesTemplateGenerationStep> multipleJudgmentCasesTemplateGenerationSteps,
            IMediator mediator)
        {
            _multipleJudgmentCasesTemplateGenerationSteps = multipleJudgmentCasesTemplateGenerationSteps.ToArray();
            _mediator = mediator;
        }

        public Alert GenerateDocument(TemplateData templateData, Setting setting, IList<Case> cases)
        {
            try
            {
                var notification = templateData.DocumentTypes.ExecuteDocumentGenerationSteps2(Action, _multipleJudgmentCasesTemplateGenerationSteps).FirstOrDefault().ToNonNull().Result;
                return notification.IsValid ? GetSuccessMessage(templateData.GenerateWithoutDocument) : Alert.Failure(notification.ToString());

                DocumentGenerationStepResult Action(Tuple<DocumentType, IMultipleJudgmentCasesTemplateGenerationStep> step) => new DocumentGenerationStepResult
                {
                    Result = step.Item2.Execute(step.Item1, templateData, setting, cases)
                };
            }
            catch (TemplateGenerationException exception)
            {
                aeridyAndDevLogger.Error("Exception generating Setlist -- " + exception.Message, exception);
                return Alert.Failure($"Error generating {DocumentType.SetList.Description}: {exception.Message}", 500);
            }
            catch (Exception exception)
            {
                aeridyAndDevLogger.Error("Exception generating Setlist -- " + exception.Message, exception);
                return Alert.Failure("Error generating Setlist");
            }
        }

        private Alert GetSuccessMessage(bool generateWithoutDocument)
        {
            return Alert.Success(generateWithoutDocument
                ? "Document Generation recorded for statistics, but the actual document is not generated"
                : string.Format(Constants.Messages.DocumentsBeingGeneratedFormat, _mediator.CurrentUser().LoginName));
        }
    }
}