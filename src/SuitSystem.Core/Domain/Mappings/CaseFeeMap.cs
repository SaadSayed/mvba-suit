using JetBrains.Annotations;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Domain.UserTypes;

namespace SuitSystem.Core.Domain.Mappings
{
	[UsedImplicitly]
	public class CaseFeeMap : DomainEntityMap<CaseFee>
	{
		public const int DescriptionMaxLength = 255;
		public const int PayeeMaxLength = 255;

		public CaseFeeMap()
		{
			Map(x => x.DisplayOrderNumber);
			Map(x => x.Description).Length(DescriptionMaxLength);
			Map(x => x.Payee).Length(PayeeMaxLength);
			Map(x => x.Paid);
			Map(x => x.Type)
				.CustomType(typeof(NamedConstantUserType<SuitCaseFeeType>));
			Map(x => x.Amount);
			References(x => x.Case);
		}
	}
}