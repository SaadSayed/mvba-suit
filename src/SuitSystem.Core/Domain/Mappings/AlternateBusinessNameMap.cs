using JetBrains.Annotations;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Domain.UserTypes;

namespace SuitSystem.Core.Domain.Mappings
{
	[UsedImplicitly]
	public sealed class AlternateBusinessNameMap : DomainEntityMap<AlternateBusinessName>
	{
		public const int NameMaxLength = 2000;

		public AlternateBusinessNameMap()
		{
			Table("OtherBusinessName");
			Map(x => x.Name).Length(NameMaxLength);
			Map(x => x.NameType)
				.CustomType(typeof(NamedConstantUserType<AlternateBusinessNameType>));
			References(x => x.BankruptcyCase);
			Map(x => x.DisplayOrderNumber);
		}
	}
}