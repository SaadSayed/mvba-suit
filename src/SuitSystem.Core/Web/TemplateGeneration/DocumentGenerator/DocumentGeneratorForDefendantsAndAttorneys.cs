using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaCore;
using MvbaCore.Extensions;

using MvbaMapper;

using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Service;
using SuitSystem.Core.Xpertdoc.TemplateData;
using SuitSystem.Core.Xpertdoc.TemplateSteps;

namespace SuitSystem.Core.Web.TemplateGeneration.DocumentGenerator
{
    [UsedImplicitly]
    public class DocumentGeneratorForDefendantsAndAttorneys : IDocumentGeneratorForDefendantsAndAttorneys
    {
        private readonly IMediator _mediator;
        private readonly IMultipleDefendantsTemplateGenerationStep[] _multipleDefendantsTemplateGenerationSteps;

        [System.Diagnostics.DebuggerStepThrough]
        public DocumentGeneratorForDefendantsAndAttorneys(
            IEnumerable<IMultipleDefendantsTemplateGenerationStep> multipleDefendantsTemplateGenerationSteps,
            IMediator mediator)
        {
            _multipleDefendantsTemplateGenerationSteps = multipleDefendantsTemplateGenerationSteps.ToArray();
            _mediator = mediator;
        }

        public IList<DocumentGenerationStepResult> GenerateDocuments(TemplateData templateData, TemplateAggregateListContainer templateAggregateListContainer)
        {
            var selectedData = new SelectedData
            {
                Defendants = templateAggregateListContainer.SelectedDefendants.Concat(templateAggregateListContainer.DefendantsWithoutAttorneys).ToList(),
                CaseAttorneys = templateAggregateListContainer.SelectedCaseAttorneys
            };
            var results = new List<DocumentGenerationStepResult>();

            if (templateData.GenerateCertificateOfService)
            {
                if (templateData.DocumentTypes.Contains(DocumentType.CertifiedMailCardWithServiceAddress))
                {
                    templateData.DocumentTypes.Add(DocumentType.CertificateOfServiceWithServiceAddress);
                }

                if (templateData.DocumentTypes.Contains(DocumentType.CertifiedMailCardWithMailingAddress))
                {
                    templateData.DocumentTypes.Add(DocumentType.CertificateOfServiceWithMailingAddress);
                }
            }

            if (templateData.DocumentCategory == DocumentCategory.NoticeOfTrial)
            {
                var defendants = selectedData.Defendants;
                var caseAttorneys = selectedData.CaseAttorneys;
                var documentTypes = templateData.DocumentTypes;
                var cases = defendants.Select(x => x.Case).Concat(caseAttorneys.Select(x => x.Case)).Distinct().ToList();

                var judgmentTypes = cases.GroupBy(x => x.JudgmentType)
                    .Select(x => new
                    {
                        x.Key,
                        x.FirstOrDefault()?.CaseFees
                    })
                    .ToList();

                if (!judgmentTypes.Any())
                {
                    results.AddRange(GenerateSelectedDocumentsForEachSelectedDefendantAndAttorney(templateData, selectedData).AddSuccesses(templateData.DocumentTypes));
                }

                foreach (var docType in documentTypes)
                {
                    foreach (var judgmentType in judgmentTypes)
                    {
                        if (judgmentType.Key is null)
                        {
                            results.Add(new DocumentGenerationStepResult
                            {
                                DocumentType = docType,
                                Result = Notification.ErrorFor("Judgment Type has not been set for Case(s) {0}", cases.Where(x => x.JudgmentType is null).Select(x => x.GetCaseNumber()).ToList().CombineAsEnglishSentence())
                            });
                            continue;
                        }

                        var documentType = docType.GetDocumentType(judgmentType.Key);
                        if (documentType == DocumentType.None)
                        {
                            var documentGenerationStepResult = new DocumentGenerationStepResult
                            {
                                DocumentType = docType,
                                Result = Notification.ErrorFor("Cannot be generated for {0}", judgmentType.Key.Description)
                            };
                            results.Add(documentGenerationStepResult);
                            continue;
                        }

                        var jType = judgmentType;
                        var itsTemplateData = templateData.MapTo<TemplateData>();
                        itsTemplateData.DocumentTypes = new List<DocumentType> { documentType };
                        selectedData.Defendants = defendants.Where(x => x.Case.JudgmentType == jType.Key).ToList();
                        selectedData.CaseAttorneys = caseAttorneys.Where(x => x.Case.JudgmentType == jType.Key).ToList();
                        results.AddRange(GenerateSelectedDocumentsForEachSelectedDefendantAndAttorney(itsTemplateData, selectedData).AddSuccesses(itsTemplateData.DocumentTypes));
                    }
                }
            }
            else if (templateData.DocumentTypes.Contains(DocumentType.WaiverOfService))
            {
                selectedData.DefendantsForWaiverOfService = templateAggregateListContainer.WaiverOfServiceDefendants;
                results.AddRange(GenerateSelectedDocumentsForEachSelectedDefendantAndAttorney(templateData, selectedData).AddSuccesses(templateData.DocumentTypes));
            }
            else
            {
                results.AddRange(GenerateSelectedDocumentsForEachSelectedDefendantAndAttorney(templateData, selectedData).AddSuccesses(templateData.DocumentTypes));
            }

            return results;
        }

        private IEnumerable<DocumentGenerationStepResult> GenerateSelectedDocumentsForEachSelectedDefendantAndAttorney(TemplateData templateData, SelectedData selectedData)
        {
            var defendants = selectedData.Defendants ?? new List<Defendant>();
            var waiverOfServiceDefendants = selectedData.DefendantsForWaiverOfService ?? new List<Defendant>();
            var caseAttorneys = selectedData.CaseAttorneys ?? new List<CaseAttorney>();
            var cases = defendants.Select(x => x.Case).Concat(waiverOfServiceDefendants.Select(x => x.Case)).Concat(caseAttorneys.Select(x => x.Case)).Distinct().ToList();
            var includeSuitFees = templateData.DocumentTypes.FirstOrDefault().OrDefault().Category.IncludeSuitFees;
            var calculationDate = _mediator.Send(new GetTaxCalculationDate.Request(templateData)).Result;
            foreach (var @case in cases)
            {
                _mediator.Send(new UpdateSuitCaseTaxes.Request(@case, includeSuitFees, calculationDate)).Wait();
                _mediator.Send(new UpdateCoPlaintiffAmounts.Request(@case, calculationDate)).Wait();
            }

            return templateData.DocumentTypes.ExecuteDocumentGenerationSteps(Action, _multipleDefendantsTemplateGenerationSteps);

            IEnumerable<DocumentGenerationStepResult> Action(Tuple<DocumentType, IMultipleDefendantsTemplateGenerationStep> step) => step.Item2.Execute(templateData,
                new SelectedData
                {
                    DocumentType = step.Item1,
                    Defendants = defendants,
                    DefendantsForWaiverOfService = waiverOfServiceDefendants,
                    CaseAttorneys = caseAttorneys,
                    Case = cases.FirstOrDefault()
                });
        }
    }
}