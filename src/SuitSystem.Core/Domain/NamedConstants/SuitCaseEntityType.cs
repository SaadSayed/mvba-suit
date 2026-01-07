using System.Collections.Generic;

using MvbaCore;

namespace SuitSystem.Core.Domain.NamedConstants
{
	public class SuitCaseEntityType : NamedConstant<SuitCaseEntityType>
	{
		public static readonly SuitCaseEntityType CoPlaintiff = new SuitCaseEntityType("coplaintiff", "Co-Plaintiff", 2, 2,
			new List<EFileTexasFilingType>
			{
				EFileTexasFilingType.Initial,
				EFileTexasFilingType.Subsequent
			}, true);
		public static readonly SuitCaseEntityType Default = new SuitCaseEntityType("", "", 0, 0, new List<EFileTexasFilingType>(), false);
		public static readonly SuitCaseEntityType Defendant = new SuitCaseEntityType("defendant", "Defendant", 4, 4,
			new List<EFileTexasFilingType>
			{
				EFileTexasFilingType.Initial,
				EFileTexasFilingType.Subsequent
			}, true);
		public static readonly SuitCaseEntityType Intervenor = new SuitCaseEntityType("intervenor", "Intervenor", 3, 3,
			new List<EFileTexasFilingType>
			{
				EFileTexasFilingType.Initial,
				EFileTexasFilingType.Subsequent
			}, true);
		public static readonly SuitCaseEntityType Lienholder = new SuitCaseEntityType("lienholder", "Lienholder", 5, 7,
			new List<EFileTexasFilingType>
			{
				EFileTexasFilingType.Initial,
				EFileTexasFilingType.Subsequent
			}, true);
		public static readonly SuitCaseEntityType JudgmentLienholder = new SuitCaseEntityType("judgmentlienholder", "Judgment Lienholder", 6, 8,
			new List<EFileTexasFilingType>
			{
				EFileTexasFilingType.Initial,
				EFileTexasFilingType.Subsequent
			}, true);
		public static readonly SuitCaseEntityType NoPersonalLiability = new SuitCaseEntityType("nopersonalliability", "No Personal Liability", 7, 5,
			new List<EFileTexasFilingType>
			{
				EFileTexasFilingType.Initial,
				EFileTexasFilingType.Subsequent
			}, true);
		public static readonly SuitCaseEntityType Plaintiff = new SuitCaseEntityType("plaintiff", "Plaintiff", 1, 1,
			new List<EFileTexasFilingType>
			{
				EFileTexasFilingType.Initial,
				EFileTexasFilingType.Subsequent
			}, true);		
		public static readonly SuitCaseEntityType Purchaser = new SuitCaseEntityType("purchaser", "Purchaser", 8, 6,
			new List<EFileTexasFilingType>
			{
				EFileTexasFilingType.Initial,
				EFileTexasFilingType.Subsequent
			}, true);

		private SuitCaseEntityType(string key, string description, int sortOrder, int eFilingSortOrder, List<EFileTexasFilingType> filingTypes, bool isEFileTexasMappingRequired)
		{
			Description = description;
			SortOrder = sortOrder;
		    EFilingSortOrder = eFilingSortOrder;
		    FilingTypes = filingTypes;
			IsEFileTexasMappingRequired = isEFileTexasMappingRequired;
			Add(key, this);
		}

		public string Description { get; }
		public List<EFileTexasFilingType> FilingTypes { get; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		// ReSharper disable once MemberCanBePrivate.Global
		public bool IsEFileTexasMappingRequired { get; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		// ReSharper disable once MemberCanBePrivate.Global
		public int SortOrder { get; }
	    public int EFilingSortOrder { get; }
	}
}