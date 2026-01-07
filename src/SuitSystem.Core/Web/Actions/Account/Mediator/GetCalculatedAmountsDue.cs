using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Messaging;
using SuitSystem.Core.Common.Messaging.SuitSystem.Messages;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Service;
using SuitSystem.Core.Service.eFileTexas.MessageHandlers;

namespace SuitSystem.Core.Web.Actions.Account.Mediator
{
    [UsedImplicitly]
    public sealed class GetCalculatedAmountsDue : RequestHandler<GetCalculatedAmountsDue.Request, CalculatedAmountsDue>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetCalculatedAmountsDue(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private CalculatedAmountsDue Get(IBTotalsPropertyAccount enterprisePropertyAccount, IReadOnlyCollection<string> subjurisdictionKeys, CalculationDate calculationDate, Option_IncludeExclude accountsWithNoAttorneyFees, Option_IncludeExclude nonDelinquent, int? taxYearFrom, int? taxYearTo, SubjurisdictionCache subjurisdictionCache)
        {
            var propertyType = PropertyAccountType.GetFor(enterprisePropertyAccount.PropertyType);
            var includeSuitFees = !enterprisePropertyAccount.GetSuitCauseNumber().IsNullOrEmpty(true);
            var judgmentDate = enterprisePropertyAccount.GetJudgmentDate();
            var filteredTaxRecords = _mediator.Send(new FilterTaxRecordsForAmountDue.Request(enterprisePropertyAccount.TaxRecords, subjurisdictionKeys, taxYearFrom, taxYearTo)).Result;

            if (accountsWithNoAttorneyFees == Option_IncludeExclude.Exclude)
            {
                filteredTaxRecords = filteredTaxRecords.Where(y => y.CurrentFeeDue > 0M);
            }

            if (nonDelinquent == Option_IncludeExclude.Exclude)
            {
                filteredTaxRecords = filteredTaxRecords.Where(y => y.IsCurrentDelinquent);
            }

            var calculatedTaxRecords = filteredTaxRecords
                .Select(x => _mediator.Send(new ConvertTaxRecordToCalculatedTaxRecordModel.Request(x, includeSuitFees, calculationDate, judgmentDate, propertyType, subjurisdictionCache)).Result)
                .Where(x => x.Subjurisdiction.Active && x.Subjurisdiction.IsSelectForProcessing)
                .OrderBy(x => x.Subjurisdiction.DisplayOrderNumber)
                .ToList();
            return new CalculatedAmountsDue
            {
                BaseTax = calculatedTaxRecords.Sum(x => x.BaseTax),
                TotalDue = calculatedTaxRecords.Sum(x => x.TotalDue),
                YearsDue = calculatedTaxRecords.Select(x => x.TaxYear).ToList()
            };
        }

        protected override CalculatedAmountsDue Handle(Request request)
        {
            return Get(request.EnterprisePropertyAccount, request.SubjurisdictionKeys, request.CalculationDate, request.AccountsWithNoAttorneyFees, request.NonDelinquent, request.TaxYearFrom, request.TaxYearTo, request.SubjurisdictionCache);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<CalculatedAmountsDue>
        {
            public Request(
                IBTotalsPropertyAccount enterprisePropertyAccount,
                IReadOnlyCollection<string> subjurisdictionKeys,
                CalculationDate calculationDate,
                Option_IncludeExclude accountsWithNoAttorneyFees,
                Option_IncludeExclude nonDelinquent,
                int? taxYearFrom,
                int? taxYearTo,
                SubjurisdictionCache subjurisdictionCache)
            {
                EnterprisePropertyAccount = enterprisePropertyAccount;
                SubjurisdictionKeys = subjurisdictionKeys;
                CalculationDate = calculationDate;
                AccountsWithNoAttorneyFees = accountsWithNoAttorneyFees;
                NonDelinquent = nonDelinquent;
                TaxYearFrom = taxYearFrom;
                TaxYearTo = taxYearTo;
                SubjurisdictionCache = subjurisdictionCache;
            }

            public IBTotalsPropertyAccount EnterprisePropertyAccount { get; }
            public IReadOnlyCollection<string> SubjurisdictionKeys { get; }
            public CalculationDate CalculationDate { get; }
            public Option_IncludeExclude AccountsWithNoAttorneyFees { get; }
            public Option_IncludeExclude NonDelinquent { get; }
            public int? TaxYearFrom { get; }
            public int? TaxYearTo { get; }
            public SubjurisdictionCache SubjurisdictionCache { get; }
        }
    }
}