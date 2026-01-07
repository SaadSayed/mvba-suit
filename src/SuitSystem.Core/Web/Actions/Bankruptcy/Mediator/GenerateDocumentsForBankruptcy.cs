using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using log4net;

using MediatR;

using MvbaCore;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Service;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.TemplateGeneration;
using SuitSystem.Core.Xpertdoc;
using SuitSystem.Core.Xpertdoc.TemplateData;
using SuitSystem.Core.Xpertdoc.TemplateSteps;

namespace SuitSystem.Core.Web.Actions.Bankruptcy.Mediator
{
    [UsedImplicitly]
    public sealed class GenerateDocumentsForBankruptcy : RequestHandler<GenerateDocumentsForBankruptcy.Request, IList<DocumentGenerationStepResult>>
    {
        private static readonly ILog aeridyAndDevLogger = LogManager.GetLogger(ChatAeridyAndDevAppender.ConfigLabel);
        private readonly IMediator _mediator;

        private readonly ISingleCaseTemplateGenerationStep[] _singleCaseTemplateGenerationSteps;

        [System.Diagnostics.DebuggerStepThrough]
        public GenerateDocumentsForBankruptcy(
            IEnumerable<ISingleCaseTemplateGenerationStep> singleCaseTemplateGenerationSteps,
            IMediator mediator)
        {
            _singleCaseTemplateGenerationSteps = singleCaseTemplateGenerationSteps.ToArray();
            _mediator = mediator;
        }

        private IList<DocumentGenerationStepResult> GenerateDocuments(BankruptcyCase bankruptcyCase, TemplateData templateData, TemplateAggregateListContainer templateAggregateListContainer)
        {

            var result = new List<DocumentGenerationStepResult>();
            if (!templateAggregateListContainer.SelectedClaimants.Any())
            {
                var selectedData = new SelectedData
                {
                    BankruptcyCase = bankruptcyCase,
                    Claimants = templateAggregateListContainer.SelectedClaimants,
                    ClaimantTracts = templateAggregateListContainer.SelectedClaimantTracts
                };
                result.AddRange(templateData.DocumentTypes.Select(documentType => GetDocumentGenerationStepResult(selectedData, documentType)));
                return result;
            }

            foreach (var documentType in templateData.DocumentTypes)
            {
                var selectedData = new SelectedData
                {
                    BankruptcyCase = bankruptcyCase,
                    Claimants = templateAggregateListContainer.SelectedClaimants,
                    ClaimantTracts = templateAggregateListContainer.SelectedClaimantTracts,
                    DocumentType = documentType
                };
                if (!documentType.InterfaceTypesOfStepsToPerformInOrder.Contains(typeof(IVerifySelectedDataHasClaimant)))
                {
                    var innerResult = GenerateSelectedDocuments(templateData, selectedData).ToList();

                    var documentTypeArr = new[] { documentType };
                    if (!GetOrderedCasesForDocumentGeneration.INeedForDocumentType<INeedSelectedClaimants>(documentTypeArr) &&
                        !GetOrderedCasesForDocumentGeneration.INeedForDocumentType<INeedSelectedClaimantTracts>(documentTypeArr))
                    {
                        var toAdd = innerResult.AddSuccesses(selectedData.BankruptcyCase, null, documentTypeArr);
                        result.AddRange(toAdd);
                    }
                    else
                    {
                        foreach (var item in selectedData.Claimants)
                        {
                            var toAdd = innerResult.AddSuccesses(selectedData.BankruptcyCase, item, documentTypeArr);
                            result.AddRange(toAdd);
                        }
                    }

                    result.AddRange(innerResult);
                }
                else
                {
                    var documentTypeArr = new[] { documentType };
                    if (!GetOrderedCasesForDocumentGeneration.INeedForDocumentType<INeedSelectedClaimants>(documentTypeArr) &&
                        !GetOrderedCasesForDocumentGeneration.INeedForDocumentType<INeedSelectedClaimantTracts>(documentTypeArr))
                    {
                        var innerResult = GenerateSelectedDocuments(templateData, selectedData).ToList();
                        var toAdd = innerResult.AddSuccesses(selectedData.BankruptcyCase, null, documentTypeArr);
                        result.AddRange(toAdd);
                    }
                    else
                    {
                        foreach (var item in selectedData.Claimants)
                        {
                            selectedData.Claimant = item;
                            var innerResult = GenerateSelectedDocuments(templateData, selectedData).ToList();
                            var toAdd = innerResult.AddSuccesses(selectedData.BankruptcyCase, item, documentTypeArr);
                            result.AddRange(toAdd);
                            result.AddRange(innerResult);
                        }
                    }
                }
            }

            return result;
        }

        private static DocumentGenerationStepResult GetDocumentGenerationStepResult(SelectedData selectedData, DocumentType documentType)
        {
            return new DocumentGenerationStepResult
            {
                BankruptcyCase = selectedData.BankruptcyCase,
                DocumentType = documentType,
                Result = Notification.ErrorFor("No Claimants were selected.")
            };
        }

        private IEnumerable<DocumentGenerationStepResult> GenerateSelectedDocuments(TemplateData templateData, SelectedData selectedData)
        {
            var toReturn = new List<DocumentGenerationStepResult>();
            var calculationDate = _mediator.Send(new GetTaxCalculationDate.Request(templateData)).Result;
            {
                try
                {
                    _mediator.Send(new UpdateBankruptcyTaxRecordCurrentTotalDues.Request(selectedData.BankruptcyCase, calculationDate)).Wait();
                    DocumentGenerationStepResult Action(Tuple<DocumentType, ISingleCaseTemplateGenerationStep> step) => step.Item2.Execute(templateData, selectedData);
                    var result = new[] { selectedData.DocumentType }.ExecuteDocumentGenerationSteps2(Action, _singleCaseTemplateGenerationSteps)
                        .FirstOrDefault();
                    if (!(result is null))
                    {
                        toReturn.Add(result);
                    }
                }
                catch (TemplateGenerationException exception)
                {
                    aeridyAndDevLogger.Error("Exception generating " + selectedData.DocumentType + " for case " + selectedData.BankruptcyCase.CaseNumber + " -- " + exception.Message, exception);
                    toReturn.Add(new DocumentGenerationStepResult
                    {
                        BankruptcyCase = selectedData.BankruptcyCase,
                        Claimant = selectedData.Claimant,
                        DocumentType = selectedData.DocumentType,
                        Result = Notification.ErrorFor(exception.Message)
                    });
                }
                catch (Exception exception)
                {
                    aeridyAndDevLogger.Error("Exception generating " + selectedData.DocumentType + " for case " + selectedData.BankruptcyCase.CaseNumber + " -- " + exception.Message, exception);

                    toReturn.Add(new DocumentGenerationStepResult
                    {
                        BankruptcyCase = selectedData.BankruptcyCase,
                        Claimant = selectedData.Claimant,
                        DocumentType = selectedData.DocumentType,
                        Result = Notification.ErrorFor(exception.Message)
                    });
                }
            }

            return toReturn;
        }

        protected override IList<DocumentGenerationStepResult> Handle(Request request)
        {
            return GenerateDocuments(request.BankruptcyCase, request.TemplateData, request.TemplateAggregateListContainer);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<IList<DocumentGenerationStepResult>>
        {
            public Request(BankruptcyCase bankruptcyCase, TemplateData templateData, TemplateAggregateListContainer templateAggregateListContainer)
            {
                BankruptcyCase = bankruptcyCase;
                TemplateData = templateData;
                TemplateAggregateListContainer = templateAggregateListContainer;
            }

            public BankruptcyCase BankruptcyCase { get; }
            public TemplateData TemplateData { get; }
            public TemplateAggregateListContainer TemplateAggregateListContainer { get; }
        }
    }
}