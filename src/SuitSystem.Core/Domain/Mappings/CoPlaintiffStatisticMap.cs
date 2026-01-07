using JetBrains.Annotations;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Domain.UserTypes;

namespace SuitSystem.Core.Domain.Mappings
{
	[UsedImplicitly]
	public class CoPlaintiffStatisticMap : DomainEntityMap<CoPlaintiffStatistic>
	{
		public CoPlaintiffStatisticMap()
		{
			Map(x => x.BaseAmount);
			References(x => x.Case);
			Map(x => x.CauseNumber);
			Map(x => x.CaseControlNumber);
			References(x => x.CaseAttorney);
			Map(x => x.CaseEventType)
				.CustomType(typeof(NamedConstantUserType<SuitCaseEventType>));
			References(x => x.CaseLegalAssistant);
			Map(x => x.CreateDate);
			References(x => x.Defendant);
			Map(x => x.DefendantName).Length(500);
			Map(x => x.LetterType);
			Map(x => x.DocumentType)
				.CustomType(typeof(NamedConstantUserType<DocumentType>));
			Map(x => x.SuitType)
				.CustomType(typeof(NamedConstantUserType<SuitType>));
			Map(x => x.EventDate);

			References(x => x.Operator);
			References(x => x.TractCoPlaintiff);
			Map(x => x.AccountNumber);
			Map(x => x.StatisticType)
				.CustomType(typeof(NamedConstantUserType<StatisticType>));
			Map(x => x.CoPlaintiffName);
			Map(x => x.CoPlaintiffTypeName);
			Map(x => x.CoPlaintiffAmountTypeName);
			References(x => x.FilingCounty);
			Map(x => x.TotalDue);
		}
	}
}