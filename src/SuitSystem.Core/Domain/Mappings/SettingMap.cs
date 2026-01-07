using JetBrains.Annotations;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Domain.UserTypes;

namespace SuitSystem.Core.Domain.Mappings
{
	[UsedImplicitly]
	public class SettingMap : DomainEntityMap<Setting>
	{
		public const int OtherLocationMaxLength = 500;

		public SettingMap()
		{
			Map(x => x.SettingDate);
			Map(x => x.SettingTime);
			References(x => x.County);
			Map(x => x.CourtType)
				.CustomType(typeof(NamedConstantUserType<CourtType>));
			Map(x => x.SettingType)
				.CustomType(typeof(NamedConstantUserType<SettingType>));
			Map(x => x.SettingLocationType)
				.CustomType(typeof(NamedConstantUserType<SettingLocationType>));
			Map(x => x.OtherLocation).Length(OtherLocationMaxLength);
			References(x => x.Court);
			References(x => x.CreatedBy);
			Map(x => x.CreateDate);
			HasMany(x => x.Cases)
				.OrderBy(nameof(SettingCase.DisplayOrderNumber))
				.Cascade.All()
				.Inverse();
			HasMany(x => x.SettingHistory)
				.Cascade.All()
				.Inverse();
		}
	}
}