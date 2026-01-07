using JetBrains.Annotations;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Domain.UserTypes;

namespace SuitSystem.Core.Domain.Mappings
{
	[UsedImplicitly]
	public sealed class AlternateNameMap : DomainEntityMap<AlternateName>
	{
		public const int NameMaxLength = 2000;

		public AlternateNameMap()
		{
			Table("OtherName");
			Map(x => x.Name).Length(NameMaxLength);
			Map(x => x.NameType)
				.CustomType(typeof(NamedConstantUserType<AlternateNameType>));
			References(x => x.Participant);
			Map(x => x.DisplayOrderNumber);
		}
	}
}