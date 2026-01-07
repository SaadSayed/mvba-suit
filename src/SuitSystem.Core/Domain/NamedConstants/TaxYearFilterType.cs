using System;
using System.Linq;

using MvbaCore;

using SuitSystem.Core.Common.Messaging.SuitSystem.Messages;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Domain.NamedConstants
{

    [ExportTsEnum]
    public enum Option_TaxYearFilterType
    {
        Between,
        For,
        All,
        Prior,
        PriorAndIncluding
    }

    public class TaxYearFilterType : NamedConstant<TaxYearFilterType>
	{
		[DefaultKey]
		public static readonly TaxYearFilterType All = new TaxYearFilterType("all", "all", "include all tax records", (tr,currentYear, start, end) => true, Option_TaxYearFilterType.All);
		public static readonly TaxYearFilterType ForCurrentYear = new TaxYearFilterType("forCurrentYear", "for current year", "for "+(DateTime.Now.Year-1), (tr, currentYear, start, end) => tr.TaxYear == currentYear, Option_TaxYearFilterType.For);
		public static readonly TaxYearFilterType PriorToCurrentYear = new TaxYearFilterType("priorToCurrentYear", "prior to current year", "prior to " + (DateTime.Now.Year - 1), (tr, currentYear, start, end) => tr.TaxYear < currentYear, Option_TaxYearFilterType.Prior);
		public static readonly TaxYearFilterType PriorToAndIncludingCurrentYear = new TaxYearFilterType("priorToAndIncludingCurrentYear", "prior to and including " + (DateTime.Now.Year - 1), "prior to and including current year", (tr, currentYear, start, end) => tr.TaxYear <= currentYear, Option_TaxYearFilterType.PriorAndIncluding);
		public static readonly TaxYearFilterType BetweenYearsInclusive = new TaxYearFilterType("between", "between years inclusive", "between years inclusive", (tr, year, start, end) => (start is null || tr.TaxYear >= start) && (end is null || tr.TaxYear <= end), Option_TaxYearFilterType.Between);

		private TaxYearFilterType(string key, string description, string dropDownDescription, Func<TaxRecord, int, int?, int?, bool> isInFilteredDateRange, Option_TaxYearFilterType enumValue)
		{
			Add(key, this);
			Description = description;
			DropDownDescription = dropDownDescription;
			IsInFilteredDateRange = isInFilteredDateRange;
            EnumValue = enumValue;
        }

		public string Description { get; }
		public string DropDownDescription { get; }
		public Func<TaxRecord, int, int?, int?, bool>  IsInFilteredDateRange { get; }
        public Option_TaxYearFilterType EnumValue { get; }

        public static TaxYearFilterType GetFor(Option_TaxYearFilterType option)
        {
            return GetAll().First(x => x.EnumValue == option);
        }
    }
}