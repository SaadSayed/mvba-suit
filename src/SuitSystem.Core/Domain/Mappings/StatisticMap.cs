using JetBrains.Annotations;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Domain.UserTypes;

namespace SuitSystem.Core.Domain.Mappings
{
	[UsedImplicitly]
	public class StatisticMap : DomainEntityMap<Statistic>
	{
		public const int AccountNumberMaxLength = 255;
		public const int CaseControlNumberMaxLength = 255;
		public const int CauseNumberMaxLength = 255;
		public const int DefendantNameMaxLength = 500;
		public const int JurisdictionCodeMaxLength = 255;
		public const int LetterTypeMaxLength = 255;
		public const int SubjurisdictionCodeMaxLength = 255;

		public StatisticMap()
		{
			Map(x => x.BaseTax);
			References(x => x.Case);
			Map(x => x.CauseNumber).Length(CauseNumberMaxLength);
			Map(x => x.CaseControlNumber).Length(CaseControlNumberMaxLength);
			References(x => x.CaseAttorney);
			Map(x => x.CaseEventType)
				.CustomType(typeof(NamedConstantUserType<SuitCaseEventType>));
			References(x => x.CaseLegalAssistant);
			Map(x => x.CreateDate);
			References(x => x.Defendant);
			Map(x => x.DefendantName).Length(DefendantNameMaxLength);
			Map(x => x.LetterType).Length(LetterTypeMaxLength);
			Map(x => x.DocumentType)
				.CustomType(typeof(NamedConstantUserType<DocumentType>));
			Map(x => x.SuitType)
				.CustomType(typeof(NamedConstantUserType<SuitType>));
			Map(x => x.EventDate);
			Map(x => x.JurisdictionCode).Length(JurisdictionCodeMaxLength);
			References(x => x.Operator);
			References(x => x.PropertyAccount);
			Map(x => x.AccountNumber).Length(AccountNumberMaxLength);
			Map(x => x.StatisticType)
				.CustomType(typeof(NamedConstantUserType<StatisticType>));
			References(x => x.Subjurisdiction);
			Map(x => x.SubjurisdictionCode).Length(SubjurisdictionCodeMaxLength);
			Map(x => x.TotalDue);
		}
	}
}