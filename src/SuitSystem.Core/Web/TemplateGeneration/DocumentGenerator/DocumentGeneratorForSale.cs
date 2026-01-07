using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using log4net;

using MvbaCore;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Service;
using SuitSystem.Core.Xpertdoc;
using SuitSystem.Core.Xpertdoc.TemplateData;
using SuitSystem.Core.Xpertdoc.TemplateSteps;

namespace SuitSystem.Core.Web.TemplateGeneration.DocumentGenerator
{
    [UsedImplicitly]
    public class DocumentGeneratorForSale : IDocumentGeneratorForSale
    {
        private static readonly ILog aeridyAndDevLogger = LogManager.GetLogger(ChatAeridyAndDevAppender.ConfigLabel);

        private readonly ISaleTemplateGenerationStep[] _saleTemplateGenerationSteps;

        [System.Diagnostics.DebuggerStepThrough]
        public DocumentGeneratorForSale(
            IEnumerable<ISaleTemplateGenerationStep> saleTemplateGenerationSteps)
        {
            _saleTemplateGenerationSteps = saleTemplateGenerationSteps.ToArray();
        }

        public IList<DocumentGenerationStepResult> GenerateDocuments(TemplateData templateData, TemplateAggregateListContainer templateAggregateListContainer)
        {
            var sale = templateData.Sale;
            var results = new List<DocumentGenerationStepResult>();
            foreach (var documentType in templateData.DocumentTypes)
            {
                if (!templateAggregateListContainer.SelectedTracts.Any() && documentType != DocumentType.NoticeOfSaleCoverLetter)
                {
                    results.Add(new DocumentGenerationStepResult
                    {
                        DocumentType = documentType,
                        Result = Notification.ErrorFor("No tracts selected.")
                    });
                    continue;
                }

                try
                {
                    var selectedData = new SelectedData
                    {
                        DocumentType = documentType,
                        Tracts = templateAggregateListContainer.SelectedTracts,
                        Defendants = templateAggregateListContainer.SelectedDefendants,
                        CaseAttorneys = templateAggregateListContainer.SelectedCaseAttorneys,
                        Sale = sale
                    };

                    DocumentGenerationStepResult Action(Tuple<DocumentType, ISaleTemplateGenerationStep> step) => new DocumentGenerationStepResult
                    {
                        Result = step.Item2.Execute(templateData, selectedData),
                        DocumentType = step.Item1
                    };

                    var documentGenerationStepResults = new[] { documentType }.ExecuteDocumentGenerationSteps2(Action, _saleTemplateGenerationSteps);
                    results.AddRange(documentGenerationStepResults);
                }
                catch (TemplateGenerationException exception)
                {
                    aeridyAndDevLogger.Error("Exception generating " + documentType + " -- " + exception.Message, exception);
                    results.Add(new DocumentGenerationStepResult
                    {
                        DocumentType = documentType,
                        Result = Notification.ErrorFor(exception.Message)
                    });
                }
                catch (Exception exception)
                {
                    aeridyAndDevLogger.Error("Exception generating " + documentType + " -- " + exception.Message, exception);

                    results.Add(new DocumentGenerationStepResult
                    {
                        DocumentType = documentType,
                        Result = Notification.ErrorFor(exception.Message)
                    });
                }
            }

            return results.AddSuccesses(templateData.DocumentTypes);
        }
    }
}