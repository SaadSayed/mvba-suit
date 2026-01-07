using JetBrains.Annotations;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Domain.UserTypes;

namespace SuitSystem.Core.Domain.Mappings
{
	[UsedImplicitly]
	public class SettingEventMap : DomainEntityMap<SettingEvent>
	{
		public const int DetailsMaxLength = 4000;

		public SettingEventMap()
		{
			Map(x => x.Event)
				.CustomType(typeof(NamedConstantUserType<SettingEventType>));
			Map(x => x.Document)
				.CustomType(typeof(NamedConstantUserType<DocumentType>));
			References(x => x.Setting);
			Map(x => x.CreateDate);
			Map(x => x.EventDate);
			Map(x => x.Details).Length(DetailsMaxLength);
			References(x => x.CreatedBy);
			Map(x => x.ReferenceId);
		}
	}
}