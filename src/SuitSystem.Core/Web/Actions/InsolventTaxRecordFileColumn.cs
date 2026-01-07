using System;

using SuitSystem.Core.Persistence.RavenDb;

namespace SuitSystem.Core.Web.Actions
{
    public class InsolventTaxRecordFileColumn : MvbaCore.NamedConstant<InsolventTaxRecordFileColumn>
    {
        public static readonly InsolventTaxRecordFileColumn AccountNumber = new InsolventTaxRecordFileColumn("account-number", "AccountNumber", 0, x => x.AccountNumber);
        public static readonly InsolventTaxRecordFileColumn AssessedName = new InsolventTaxRecordFileColumn("assessed-name", "AssessedName", 10, x => x.AssessedName);
        public static readonly InsolventTaxRecordFileColumn JurisdictionKey = new InsolventTaxRecordFileColumn("jurisdiction-key", "Jurisdiction", 20, x => x.JurisdictionKey);
        public static readonly InsolventTaxRecordFileColumn SubjurisdictionKey = new InsolventTaxRecordFileColumn("subjurisdiction-key", "Subjurisdiction", 30, x => x.SubjurisdictionKey);
        public static readonly InsolventTaxRecordFileColumn TaxYear = new InsolventTaxRecordFileColumn("tax-year", "TaxYear", 40, x => x.TaxYear.ToString());
        public static readonly InsolventTaxRecordFileColumn BaseTax = new InsolventTaxRecordFileColumn("base-tax", "BaseTax", 50, x => x.BaseTax.ToString());

        private InsolventTaxRecordFileColumn(string key, string csvColumnHeader, int outputOrder, Func<InsolventTaxRecordIndexRow, string> getValue)
        {
            CsvColumnHeader = csvColumnHeader;
            OutputOrder = outputOrder;
            GetValue = getValue;
            Add(key, this);
        }

        public string CsvColumnHeader { get; }
        public int OutputOrder { get; }
        public Func<InsolventTaxRecordIndexRow, string> GetValue { get; }
    }
}