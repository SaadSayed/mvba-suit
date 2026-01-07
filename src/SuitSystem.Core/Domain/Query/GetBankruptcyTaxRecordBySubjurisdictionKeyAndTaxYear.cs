using System;
using System.Linq.Expressions;

using SuitSystem.Core.Domain.Query.Statistics;

namespace SuitSystem.Core.Domain.Query
{
	public class GetBankruptcyTaxRecordBySubjurisdictionKeyAndTaxYear : IDomainQuery<BankruptcyTaxRecord>
	{
		private readonly string _subjurisdictionKey;
		private readonly int _taxYear;

		public GetBankruptcyTaxRecordBySubjurisdictionKeyAndTaxYear(string subjurisdictionKey, int taxYear)
		{
			_subjurisdictionKey = subjurisdictionKey;
			_taxYear = taxYear;
		}

		public GetBankruptcyTaxRecordBySubjurisdictionKeyAndTaxYear(string key)
		{
			_subjurisdictionKey = TractTaxRecord.GetSubjurisdictionKeyFromTaxRecordKey(key);
			_taxYear = TractTaxRecord.GetTaxYearFromTaxRecordKey(key);
		}

        public Expression<Func<BankruptcyTaxRecord, bool>> GetExpression(QueryProcessorType queryProcessorType)
        {
            return x => x.TaxYear == _taxYear && x.Subjurisdiction.Key == _subjurisdictionKey;
        }
    }
}