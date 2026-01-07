using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Service;
using SuitSystem.Core.Xpertdoc.TemplateData;

namespace SuitSystem.Core.Persistence
{
    [UsedImplicitly]
    public sealed class CreateBankruptcyStatistics : RequestHandler<CreateBankruptcyStatistics.Request, IEnumerable<BankruptcyStatistic>>
    {
        private readonly IMediator _mediator;

        [DebuggerStepThrough]
        public CreateBankruptcyStatistics(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private IEnumerable<BankruptcyStatistic> CreateStatistics(TemplateData templateData, SelectedData selectedData)
        {
            var caseEventTypes = selectedData.DocumentType.CaseEventTypes;
            var @case = selectedData.BankruptcyCase;
            var documentType = selectedData.DocumentType;
            var selectedClaimants = !(selectedData.Claimant is null)
                ? new List<Claimant>
                {
                    selectedData.Claimant
                }
                : selectedData.Claimants;
            var createDate = templateData.CreateDate;
            var createdBy = templateData.CreatedBy;
            var signDate = _mediator.Send(new ConvertToDateTime.Request(templateData.SignYear, templateData.SignMonth, templateData.SignDay)).Result;
            var eventDate = signDate ?? createDate.Date;
            var isAmended = templateData.IsAmendedProofOfClaim && documentType == DocumentType.ProofOfClaim;
            var claimantJurisdictions = selectedClaimants
                .Select(x => x.Jurisdiction)
                .ToHashSet();

            var statisticType = documentType == DocumentType.None ? StatisticType.CaseStatusChanged : StatisticType.DocumentGenerated;

            var jurisdictionsSeen = new HashSet<Jurisdiction>();

            var list = new List<BankruptcyStatistic>();
            foreach (var tract in selectedData.ClaimantTracts.Any() ? selectedData.ClaimantTracts : @case.BankruptcyTracts.ToList())
            {
                var propertyAccounts = tract.BankruptcyPropertyAccounts.Where(x => claimantJurisdictions.Contains(x.Jurisdiction)).ToList();
                foreach (var propertyAccount in propertyAccounts)
                {
                    var taxRecordsGroupedBySubjurisdiction = documentType
                        .TaxRecordSource.GetBankruptcyTaxRecords(selectedData, propertyAccount)
                        .GroupBy(x => x.Subjurisdiction);
                    foreach (var subjurisdictionTaxRecordGroup in taxRecordsGroupedBySubjurisdiction)
                    {
                        var baseTax = subjurisdictionTaxRecordGroup.Sum(x => x.BaseTax);
                        var totalDue = subjurisdictionTaxRecordGroup.Sum(x => x.CurrentTotalDue);

                        jurisdictionsSeen.Add(subjurisdictionTaxRecordGroup.Key.Jurisdiction);
                        list.AddRange(caseEventTypes.Select(caseEventType => CreateStatistic(baseTax, @case, caseEventType, @case.SigningAttorney, documentType, createDate, eventDate, createdBy, propertyAccount, statisticType, subjurisdictionTaxRecordGroup.Key, totalDue, isAmended, propertyAccount.Jurisdiction.JurisdictionCode)));
                    }
                }
            }

            var claimantsWithPropertyAccountsWithoutTaxRecords = claimantJurisdictions.Where(x => !jurisdictionsSeen.Contains(x)).ToList();
            jurisdictionsSeen.Clear();

            foreach (var tract in selectedData.ClaimantTracts.Any() ? selectedData.ClaimantTracts : @case.BankruptcyTracts.ToList())
            {
                foreach (var propertyAccount in tract.BankruptcyPropertyAccounts.Where(x => claimantsWithPropertyAccountsWithoutTaxRecords.Contains(x.Jurisdiction)))
                {
                    jurisdictionsSeen.Add(propertyAccount.Jurisdiction);
                    list.AddRange(caseEventTypes.Select(caseEventType => CreateStatistic(0, @case, caseEventType, @case.SigningAttorney, documentType, createDate, eventDate, createdBy, propertyAccount, statisticType, null, 0, isAmended, propertyAccount.Jurisdiction.JurisdictionCode)));
                }
            }

            var claimantsWithTractsWithoutPropertyAccountsAndClaimantsWithoutTracts = claimantsWithPropertyAccountsWithoutTaxRecords.Where(x => !jurisdictionsSeen.Contains(x)).ToList();
            foreach (var jurisdiction in claimantsWithTractsWithoutPropertyAccountsAndClaimantsWithoutTracts)
            {
                list.AddRange(caseEventTypes.Select(caseEventType => CreateStatistic(0, @case, caseEventType, @case.SigningAttorney, documentType, createDate, eventDate, createdBy, null, statisticType, null, 0, isAmended, jurisdiction.JurisdictionCode)));
            }

            return list;
        }

        private static BankruptcyStatistic CreateStatistic(decimal baseTax, BankruptcyCase @case, SuitCaseEventType caseEventType, Attorney signingAttorney, DocumentType documentType, DateTime createDate, DateTime eventDate, User createdBy, [CanBeNull] BankruptcyPropertyAccount propertyAccount, StatisticType statisticType, [CanBeNull] Subjurisdiction subjurisdiction, decimal totalDue, bool isAmended, string jurisdictionCode)
        {
            var statistic = new BankruptcyStatistic
            {
                AccountNumber = propertyAccount?.AccountNumber,
                BaseTax = baseTax,
                BankruptcyCase = @case,
                Attorney = signingAttorney,
                CaseNumber = @case.CaseNumber,
                CaseEventType = caseEventType,
                CreateDate = createDate,
                DocumentType = documentType,
                JurisdictionCode = jurisdictionCode,
                EventDate = eventDate,
                Operator = createdBy,
                PropertyAccount = propertyAccount,
                StatisticType = statisticType,
                Subjurisdiction = subjurisdiction,
                SubjurisdictionCode = subjurisdiction?.SubjurisdictionCode,
                TotalDue = totalDue,
                Amended = isAmended ? true : (bool?)null
            };
            return statistic;
        }

        protected override IEnumerable<BankruptcyStatistic> Handle(Request request)
        {
            return CreateStatistics(request.TemplateData, request.SelectedData);
        }

        [DebuggerStepThrough]
        public sealed class Request : IRequest<IEnumerable<BankruptcyStatistic>>
        {
            public Request(TemplateData templateData, SelectedData selectedData)
            {
                TemplateData = templateData;
                SelectedData = selectedData;
            }

            public TemplateData TemplateData { get; }
            public SelectedData SelectedData { get; }
        }
    }
}