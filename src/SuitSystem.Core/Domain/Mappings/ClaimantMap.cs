using JetBrains.Annotations;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Domain.UserTypes;

namespace SuitSystem.Core.Domain.Mappings
{
	[UsedImplicitly]
	public sealed class ClaimantMap : DomainEntityMap<Claimant>
	{
		public ClaimantMap()
		{
			References(x => x.BankruptcyCase);
			References(x => x.Jurisdiction);
			Map(x => x.IsFullClaimant);
			Map(x => x.Inactive);
			Map(x => x.DisplayOrderNumber);
			Map(x => x.ClientNoticeStatus)
				.CustomType(typeof(NamedConstantUserType<ClientNoticeStatusType>));
			HasMany(x => x.BankruptcyClaims)
				.Cascade.All()
				.Inverse();
		}
	}
}