using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.Extensions;
using SuitSystem.Core.Common.Messaging.SuitSystem.Messages;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.eFileTexas.MessageHandlers;
using SuitSystem.Core.Service.EnterpriseData;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
    public sealed class GetPropertyAccountsWithEarlyJudgments : RequestHandler<GetPropertyAccountsWithEarlyJudgments.Request, IEnumerable<AccountEarlyJudgmentInfo>>
    {
        private readonly IMediator _mediator;
        private readonly IRavenDbRepository _ravenDbRepository;

        [System.Diagnostics.DebuggerStepThrough]
        public GetPropertyAccountsWithEarlyJudgments(
            IRavenDbRepository ravenDbRepository,
            IMediator mediator)
        {
            _ravenDbRepository = ravenDbRepository;
            _mediator = mediator;
        }

        private IEnumerable<AccountEarlyJudgmentInfo> SearchPropertyAccounts()
        {
            var jurisdictionCache = _mediator.GetJurisdictionCache();
            var subjurisdictionCache = _mediator.GetSubjurisdictionCache();

            using (var session = _ravenDbRepository.OpenSessionForQuery)
            {
                var query = _ravenDbRepository.Query<EnterprisePropertyAccount, EarlyJudgmentReportIndex>(session);

                // the index contains POTENTIAL matching accounts
                // RavenDB does NOT know about active or client jurisdictions so we have to filter here
                // and only return accounts where there are tax records for active client subjurisdictions
                // and the MIN delinquency date is after the judgment date

                foreach (var enterprisePropertyAccount in session.GetAllFrom(query))
                {
                    var jurisdiction = jurisdictionCache.Get(enterprisePropertyAccount.JurisdictionKey);
                    if (jurisdiction.Inactive) // Only include active jurisdictions in the process
                    {
                        continue;
                    }

                    var taxRecordsToUse = GetTaxRecordsForActiveSubjurisdictions(enterprisePropertyAccount, subjurisdictionCache);
                    if (!taxRecordsToUse.Any())
                    {
                        continue;
                    }

                    var judgmentDate = enterprisePropertyAccount.GetJudgmentDate();
                    var earliestDelinquencyDate = taxRecordsToUse.Min(taxRecord => taxRecord.DelinquencyDate);
                    if (!(judgmentDate < earliestDelinquencyDate))
                    {
                        continue;
                    }

                    var converted = new AccountEarlyJudgmentInfo
                    {
                        EnterprisePropertyAccountId = enterprisePropertyAccount.EnterprisePropertyAccountId,
                        AccountNumber = enterprisePropertyAccount.AccountNumber,
                        JudgmentDate = judgmentDate,
                        BaseTax = taxRecordsToUse.Sum(x => x.BaseTax),
                        YearsDue = taxRecordsToUse.Select(x => x.TaxYear).Distinct().ToList().GroupNumbersAsText(),
                        JurisdictionKey = enterprisePropertyAccount.JurisdictionKey,
                        CauseNumber = enterprisePropertyAccount.SuitInformationSource == InformationSource.TaxOfficeKey ? enterprisePropertyAccount.ClientSuitCauseNumber : enterprisePropertyAccount.MvbaSuitCauseNumber,
                        EarliestDelinquencyDate = earliestDelinquencyDate
                    };
                    yield return converted;
                }
            }
        }

        private static IReadOnlyCollection<TaxRecord> GetTaxRecordsForActiveSubjurisdictions(IHaveAccountNumberAndTaxRecords enterprisePropertyAccount, SubjurisdictionCache subjurisdictionCache)
        {
            var result = new List<TaxRecord>();
            foreach (var taxRecord in enterprisePropertyAccount.TaxRecords)
            {
                var subjurisdiction = subjurisdictionCache.TryGet(taxRecord.SubjurisdictionKey);
                if (subjurisdiction is null)
                {
                    continue;
                }

                if (!subjurisdiction.Active || !subjurisdiction.IsSelectForProcessing)
                {
                    continue;
                }

                result.Add(taxRecord);
            }

            return result;
        }

        protected override IEnumerable<AccountEarlyJudgmentInfo> Handle(Request request)
        {
            return SearchPropertyAccounts();
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<IEnumerable<AccountEarlyJudgmentInfo>>
        {
        }
    }

    [Serializable]
    public class AccountEarlyJudgmentInfo
    {
        public string JurisdictionKey { get; set; }
        public string AccountNumber { get; set; }
        public decimal BaseTax { get; set; }
        public string YearsDue { get; set; }
        public string EnterprisePropertyAccountId { get; set; }
        public string CauseNumber { get; set; }
        public DateTime? EarliestDelinquencyDate { get; set; }
        public DateTime? JudgmentDate { get; set; }
    }
}