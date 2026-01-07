using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaCore;

using MvbaMapper;

using SuitSystem.Core.Common.Messaging;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Service;
using SuitSystem.Core.Xpertdoc.TemplateData;
using SuitSystem.Core.Xpertdoc.TemplateSteps;

namespace SuitSystem.Core.Web.TemplateGeneration.TemplateGenerationSteps
{
    [UsedImplicitly]
    public class FreezeBankruptcyClaimTaxRecordsStep : IFreezeBankruptcyClaimTaxRecordsStep
    {
        private readonly IMediator _mediator;
        private readonly IRepository _repository;

        [System.Diagnostics.DebuggerStepThrough]
        public FreezeBankruptcyClaimTaxRecordsStep(
            IRepository repository,
            IMediator mediator)
        {
            _repository = repository;
            _mediator = mediator;
        }

        public DocumentGenerationStepResult Execute(TemplateData templateData, SelectedData selectedData)
        {
            foreach (var bankruptcyPropertyAccount in selectedData.BankruptcyCase.BankruptcyTracts
                         .SelectMany(tract => tract.BankruptcyPropertyAccounts))
            {
                CopyTaxRecords(bankruptcyPropertyAccount, templateData, selectedData.DocumentType, selectedData);
            }

            return new DocumentGenerationStepResult
            {
                BankruptcyCase = selectedData.BankruptcyCase,
                DocumentType = selectedData.DocumentType,
                Result = Notification.Empty
            };
        }

        private void ClearExistingBankruptcyClaimTaxRecords(BankruptcyPropertyAccount bankruptcyPropertyAccount,
// ReSharper disable once SuggestBaseTypeForParameter
            DocumentType documentType)
        {
            var bankruptcyClaimTaxRecords = bankruptcyPropertyAccount.BankruptcyClaimTaxRecords.Where(x => x.ClaimType.DocumentType == documentType).ToList();
            bankruptcyClaimTaxRecords.ForEach(x =>
            {
                bankruptcyPropertyAccount.BankruptcyClaimTaxRecords.Remove(x);
                _repository.Delete(x);
            });
        }

        private void CopyTaxRecords(BankruptcyPropertyAccount bankruptcyPropertyAccount, TemplateData templateData, DocumentType documentType, SelectedData selectedData)
        {
            ClearExistingBankruptcyClaimTaxRecords(bankruptcyPropertyAccount, documentType);
            var calculationDate = _mediator.Send(new GetTaxCalculationDate.Request(templateData)).Result;
            foreach (var bankruptcyTaxRecord in documentType.TaxRecordSource.GetBankruptcyTaxRecords(selectedData, bankruptcyPropertyAccount))
            {
                CreateBankruptcyClaimTaxRecord(bankruptcyTaxRecord, calculationDate, bankruptcyPropertyAccount, documentType);
            }

            _mediator.SaveToSqlServer(bankruptcyPropertyAccount);
        }

        private void CreateBankruptcyClaimTaxRecord(IBankruptcyTaxRecord bankruptcyTaxRecord, CalculationDate calculationDate, BankruptcyPropertyAccount bankruptcyPropertyAccount, DocumentType documentType)
        {
            var copy = bankruptcyTaxRecord.MapTo<BankruptcyTaxRecord>();
            var calculatedTaxRecord = _mediator.Send(new ConvertBankruptcyTaxRecordToCalculatedTaxRecordModel.Request(copy, calculationDate)).Result;
            var bankruptcyClaimTaxRecord = bankruptcyTaxRecord.MapTo<BankruptcyClaimTaxRecord>(x => x.Id);
            bankruptcyClaimTaxRecord.MapFrom(calculatedTaxRecord, x => x.Id);
            bankruptcyClaimTaxRecord.Subjurisdiction = copy.Subjurisdiction;
            bankruptcyClaimTaxRecord.BankruptcyPropertyAccount = bankruptcyPropertyAccount;
            bankruptcyClaimTaxRecord.ClaimType = BankruptcyClaimType.GetAll().FirstOrDefault(x => x.DocumentType == documentType) ?? BankruptcyClaimType.GetDefault();
            bankruptcyPropertyAccount.BankruptcyClaimTaxRecords.Add(bankruptcyClaimTaxRecord);
            _repository.Save(bankruptcyClaimTaxRecord);
        }
    }
}