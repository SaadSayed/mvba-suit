using MvbaCore;

namespace SuitSystem.Core.Domain.NamedConstants
{
	public class SuitType : NamedConstant<SuitType>
	{
		public static readonly SuitType Intervention = new SuitType("intervention",
		                                                            "Intervention",
		                                                            "Intervention",
		                                                            SuitCaseEntityType.Intervenor.Description,
																	EFileTexasConfigurationType.SuitCaseType,
		                                                            3);
		[DefaultKey]
		public static readonly SuitType Suit = new SuitType("suit",
		                                                    "Suit",
		                                                    "",
		                                                    SuitCaseEntityType.Plaintiff.Description,
																	EFileTexasConfigurationType.SuitCaseType,
															1);
		public static readonly SuitType TaxWarrant = new SuitType("taxwarrant",
		                                                          "Tax Warrant",
		                                                          "Tax Warrant",
																  "Applicant",
																	EFileTexasConfigurationType.TaxWarrantCaseType,
																  2);

		private SuitType(string key, string description, string displayDescription, string attorneyFor, EFileTexasConfigurationType eFileTexasSuitType, int statisticDisplayOrderNumber)
		{
			Description = description;
			DisplayDescription = displayDescription;
			AttorneyFor = attorneyFor;
			EFileTexasSuitType = eFileTexasSuitType;
			StatisticDisplayOrderNumber = statisticDisplayOrderNumber;
			Add(key, this);
		}

		public string AttorneyFor { get; }
		public string Description { get; }
		public string DisplayDescription { get; }
		public EFileTexasConfigurationType EFileTexasSuitType { get; }
		public int StatisticDisplayOrderNumber { get; }
	}
}