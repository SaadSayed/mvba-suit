using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using log4net;

using MediatR;

using MvbaCore;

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
    public class DocumentGeneratorForCases : IDocumentGeneratorForCases
    {
        private static readonly ILog aeridyAndDevLogger = LogManager.GetLogger(ChatAeridyAndDevAppender.ConfigLabel);
        private readonly IMediator _mediator;

        private readonly IMultipleCasesTemplateGenerationStep[] _multipleCasesTemplateGenerationSteps;
        private readonly ISingleCaseTemplateGenerationStep[] _singleCaseTemplateGenerationSteps;

        [System.Diagnostics.DebuggerStepThrough]
        public DocumentGeneratorForCases(
            IEnumerable<ISingleCaseTemplateGenerationStep> singleCaseTemplateGenerationSteps,
            IEnumerable<IMultipleCasesTemplateGenerationStep> multipleCasesTemplateGenerationSteps,
            IMediator mediator)
        {
            _singleCaseTemplateGenerationSteps = singleCaseTemplateGenerationSteps.ToArray();
            _multipleCasesTemplateGenerationSteps = multipleCasesTemplateGenerationSteps.ToArray();
            _mediator = mediator;
        }

        public Alert GenerateDocument(IList<Case> cases, TemplateData templateData)
        {
            try
            {
                var notification = templateData.DocumentTypes.ExecuteDocumentGenerationSteps2(Action, _multipleCasesTemplateGenerationSteps).FirstOrDefault()?.Result ?? Notification.Empty;
                return notification.IsValid ? GetSuccessMessage(templateData.GenerateWithoutDocument) : Alert.Failure(notification.ToString());

                DocumentGenerationStepResult Action(Tuple<DocumentType, IMultipleCasesTemplateGenerationStep> step) => new DocumentGenerationStepResult
                {
                    Result = step.Item2.Execute(step.Item1, templateData, cases)
                };
            }
            catch (TemplateGenerationException exception)
            {
                aeridyAndDevLogger.Error("Exception generating CauseList -- " + exception.Message, exception);
                return Alert.Failure($"Error generating Causelist: {exception.Message}", 500);
            }
            catch (Exception exception)
            {
                aeridyAndDevLogger.Error("Exception generating CauseList -- " + exception.Message, exception);

                return Alert.Failure("Error generating CauseList");
            }
        }

        public IList<DocumentGenerationStepResult> GenerateDocuments(IList<Case> cases, TemplateData templateData, TemplateAggregateListContainer templateAggregateListContainer)
        {
            var results = new List<DocumentGenerationStepResult>();
            var generateAll = cases.Count > 1;
            for (var i = 0; i < cases.Count; i++)
            {
                var @case = cases[i];
                if (!(templateData.PetitionAmendNumbers is null))
                {
                    templateData.PetitionAmendNumber = templateData.PetitionAmendNumbers[i];
                }

                if (!(templateData.InterventionAmendNumbers is null))
                {
                    templateData.InterventionAmendNumber = templateData.InterventionAmendNumbers[i];
                }

                foreach (var documentType in templateData.DocumentTypes)
                {
                    if (@case.JudgmentType == JudgmentType.CourtCostsJudgment ||
                        @case.JudgmentType == JudgmentType.TakeNothingJudgment)
                    {
                        if (documentType == DocumentType.MotionAppointingAttorneyAdLitem ||
                            documentType == DocumentType.OrderAppointingAttorneyAdLitem ||
                            documentType == DocumentType.OrderApprovingFeeForAttorneyAdLitem ||
                            documentType == DocumentType.AdLitemAnswer ||
                            documentType == DocumentType.StatementOfEvidence)
                        {
                            var documentGenerationStepResult = new DocumentGenerationStepResult
                            {
                                Case = @case,
                                DocumentType = documentType,
                                // ReSharper disable once PossibleNullReferenceException
                                Result = Notification.ErrorFor("Cannot be generated for " + @case.JudgmentType.Description)
                            };
                            results.Add(documentGenerationStepResult);
                            continue;
                        }
                    }

                    var selectedData = new SelectedData
                    {
                        Case = @case,
                        DocumentType = documentType.GetDocumentType(@case.JudgmentType),
                        GenerateAll = generateAll
                    };

                    if (documentType == DocumentType.MotionAndOrderToRetain)
                    {
                        selectedData.Reason = templateAggregateListContainer.RetainReasons.FirstOrDefault(x => x.CaseId == @case.Id)?.Reason;
                    }

                    if (documentType == DocumentType.WritOfExecution)
                    {
                        selectedData.Credits = templateAggregateListContainer.CreditsForCases.FirstOrDefault(x => x.CaseId == @case.Id)?.Credits ?? 0;
                    }

                    selectedData.Defendants = selectedData.DocumentType.GetSelectedDefendants(@case, templateAggregateListContainer, generateAll);
                    selectedData.Tracts = selectedData.DocumentType.GetSelectedTracts(@case, templateAggregateListContainer, generateAll, templateData.Sale);

                    var calculationDate = _mediator.Send(new GetTaxCalculationDate.Request(templateData)).Result;
                    try
                    {
                        _mediator.Send(new UpdateSuitCaseTaxes.Request(selectedData.Case, selectedData.DocumentType.Category.IncludeSuitFees, calculationDate)).Wait();
                        _mediator.Send(new UpdateCoPlaintiffAmounts.Request(selectedData.Case, calculationDate)).Wait();
                        DocumentGenerationStepResult Action(Tuple<DocumentType, ISingleCaseTemplateGenerationStep> step) => step.Item2.Execute(templateData, selectedData);
                        var result = new[] { selectedData.DocumentType }.ExecuteDocumentGenerationSteps2(Action, _singleCaseTemplateGenerationSteps)
                            .FirstOrDefault();
                        if (!(result is null))
                        {
                            results.Add(result);
                        }
                    }
                    catch (TemplateGenerationException exception)
                    {
                        aeridyAndDevLogger.Error("Exception generating " + selectedData.DocumentType + " for case " + selectedData.Case.GetCaseNumber() + " -- " + exception.Message, exception);
                        results.Add(new DocumentGenerationStepResult
                        {
                            Case = selectedData.Case,
                            DocumentType = selectedData.DocumentType,
                            Result = Notification.ErrorFor(exception.Message)
                        });
                    }
                    catch (Exception exception)
                    {
                        aeridyAndDevLogger.Error("Exception generating " + selectedData.DocumentType + " for case " + selectedData.Case.GetCaseNumber() + " -- " + exception.Message, exception);

                        results.Add(new DocumentGenerationStepResult
                        {
                            Case = selectedData.Case,
                            DocumentType = selectedData.DocumentType,
                            Result = Notification.ErrorFor(exception.Message)
                        });
                    }
                }
            }

            return results.AddSuccesses(templateData.DocumentTypes, cases);
        }

        private Alert GetSuccessMessage(bool generateWithoutDocument)
        {
            return Alert.Success(generateWithoutDocument
                ? "Document Generation recorded for statistics, but the actual document is not generated"
                : string.Format(Constants.Messages.DocumentsBeingGeneratedFormat, _mediator.CurrentUser().LoginName));
        }
    }
}