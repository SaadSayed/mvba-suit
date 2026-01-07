using JetBrains.Annotations;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Domain.UserTypes;

namespace SuitSystem.Core.Domain.Mappings
{
	[UsedImplicitly]
	public class BankruptcyStatisticMap : DomainEntityMap<BankruptcyStatistic>
	{
		public const int CaseNumberMaxLength = 255;
		public const int JurisdictionCodeMaxLength = 255;
		public const int SubjurisdictionCodeMaxLength = 255;
		public BankruptcyStatisticMap()
		{
			Map(x => x.BaseTax);
			References(x => x.BankruptcyCase);
			Map(x => x.CaseNumber).Length(CaseNumberMaxLength);
			References(x => x.Attorney);
			Map(x => x.CaseEventType)
				.CustomType(typeof(NamedConstantUserType<SuitCaseEventType>));
			Map(x => x.CreateDate);
			Map(x => x.Amended);
			Map(x => x.DocumentType)
				.CustomType(typeof(NamedConstantUserType<DocumentType>));
			Map(x => x.EventDate);
			Map(x => x.JurisdictionCode).Length(JurisdictionCodeMaxLength);
			References(x => x.Operator);
			References(x => x.PropertyAccount);
			Map(x => x.AccountNumber);
			Map(x => x.StatisticType)
				.CustomType(typeof(NamedConstantUserType<StatisticType>));
			References(x => x.Subjurisdiction);
			Map(x => x.SubjurisdictionCode).Length(SubjurisdictionCodeMaxLength);
			Map(x => x.TotalDue);
		}
	}
}