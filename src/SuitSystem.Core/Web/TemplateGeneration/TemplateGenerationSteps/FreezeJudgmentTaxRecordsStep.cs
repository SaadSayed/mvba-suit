using System;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaCore;
using MvbaCore.Collections;

using MvbaMapper;

using SuitSystem.Core.Common.Messaging;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Service;
using SuitSystem.Core.Xpertdoc.TemplateData;
using SuitSystem.Core.Xpertdoc.TemplateSteps;

namespace SuitSystem.Core.Web.TemplateGeneration.TemplateGenerationSteps
{
    [UsedImplicitly]
    public class FreezeJudgmentTaxRecordsStep : IFreezeJudgmentTaxRecordsStep
    {
        private readonly IMediator _mediator;
        private readonly IRepository _repository;

        [System.Diagnostics.DebuggerStepThrough]
        public FreezeJudgmentTaxRecordsStep(
            IRepository repository,
            IMediator mediator)
        {
            _repository = repository;
            _mediator = mediator;
        }

        public DocumentGenerationStepResult Execute(TemplateData templateData, SelectedData selectedData)
        {
            if (!selectedData.Case.JudgmentDate.HasValue)
            {
                var calculationDate = _mediator.Send(new GetTaxCalculationDate.Request(templateData)).Result;
                Freeze(templateData.JudgmentDate, calculationDate, selectedData.Case);
            }

            return new DocumentGenerationStepResult
            {
                Case = selectedData.Case,
                DocumentType = selectedData.DocumentType,
                Result = Notification.Empty
            };
        }

        public void Freeze(DateTime? judgmentDate, CalculationDate calculationDate, Case @case)
        {
            foreach (var tractPropertyAccount in @case.Tracts
                         .SelectMany(tract => TractPropertyAccountFilter.Active.GetFrom(tract)))
            {
                var nextJudgmentTaxRecords = tractPropertyAccount.TractTaxRecords
                    .Where(x => !judgmentDate.HasValue || x.DelinquencyDate <= judgmentDate)
                    .Select(tractTaxRecord => CreateJudgmentTaxRecord(tractTaxRecord, calculationDate, tractPropertyAccount))
                    .ToList();
                var existingJudgmentTaxRecords = tractPropertyAccount.JudgmentTaxRecords.ToList();

                var collectionSynchronizer = new CollectionSynchronizer<JudgmentTaxRecord>(nextJudgmentTaxRecords, existingJudgmentTaxRecords);
                collectionSynchronizer.Synchronize(x => x.TractPropertyAccount.Id + "|"
                                                                                  + x.Subjurisdiction.Id + "|"
                                                                                  + x.TaxYear + "|"
                                                                                  + x.BaseTax.ToString("F2") + "|"
                                                                                  + x.TotalDue.ToString("F2") + "|"
                                                                                  + x.FeeDue.ToString("F2") + "|" +
                                                                                  x.FeeSource + "|"
                                                                                  + x.InterestDue.ToString("F2") + "|"
                                                                                  + x.InterestSinkingTax.ToString("F2") + "|"
                                                                                  + x.MaintenanceOperationsTax.ToString("F2") + "|"
                                                                                  + x.PenaltyDue.ToString("F2") + "|"
                                                                                  + (x.DueDate.HasValue ? x.DueDate.Value.ToString("yyyyMMdd") : ""),
                    x => x.TotalDue == 0);
                foreach (var item in collectionSynchronizer.Added)
                {
                    _repository.Save(item);
                    tractPropertyAccount.JudgmentTaxRecords.Add(item);
                }

                foreach (var item in collectionSynchronizer.Removed)
                {
                    _repository.Delete(item);
                    tractPropertyAccount.JudgmentTaxRecords.Remove(item);
                }

                _repository.Save(tractPropertyAccount);
            }
        }

        // ReSharper disable once SuggestBaseTypeForParameter
        private JudgmentTaxRecord CreateJudgmentTaxRecord(TractTaxRecord tractTaxRecord, CalculationDate calculationDate, TractPropertyAccount tractPropertyAccount)
        {
            var copy = tractTaxRecord.MapTo<TractTaxRecord>();
            var calculatedTaxRecord = _mediator.Send(new CalculateTaxes.Request(copy, true, calculationDate, tractPropertyAccount.Tract.Case.JudgmentDate)).Result;
            var judgmentTaxRecord = calculatedTaxRecord.MapTo<JudgmentTaxRecord>(x => x.Id);
            judgmentTaxRecord.DueDate = new DateTime(calculationDate.Year, calculationDate.Month, 1);
            judgmentTaxRecord.Subjurisdiction = copy.Subjurisdiction;
            judgmentTaxRecord.TractPropertyAccount = tractPropertyAccount;
            return judgmentTaxRecord;
        }
    }
}