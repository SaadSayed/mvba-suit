using FluentNHibernate.Mapping;

using JetBrains.Annotations;

using SuitSystem.Core.Common.Persistence.Domain;

namespace SuitSystem.Core.Domain.Mappings.Components
{
	[UsedImplicitly]
	public class PhoneMap : ComponentMap<Phone>
	{
		public const int NumberMaxLength = 14;
		public const int ExtensionMaxLength = 4;

		public PhoneMap()
		{
			Map(x => x.Number).Length(NumberMaxLength);
			Map(x => x.Extension).Length(ExtensionMaxLength);
		}
	}
}