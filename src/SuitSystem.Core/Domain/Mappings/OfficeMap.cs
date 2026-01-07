using JetBrains.Annotations;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Domain.UserTypes;

namespace SuitSystem.Core.Domain.Mappings
{
	[UsedImplicitly]
	public sealed class OfficeMap : KeyEntityMap<Office>
	{
		public const int NameMaxLength = 255;
		public const int OfficeCommentMaxLength = 255;

		public OfficeMap()
		{
			Map(x => x.Name).Length(NameMaxLength);
			Map(x => x.OfficeComment).Length(OfficeCommentMaxLength);
			Component(x => x.MailingAddress)
				.ColumnPrefix(nameof(Office.MailingAddress));
			Component(x => x.ShippingAddress)
				.ColumnPrefix(nameof(Office.ShippingAddress));
			Component(x => x.FaxPhoneNumber)
				.ColumnPrefix(nameof(Office.FaxPhoneNumber));
			Component(x => x.PhoneNumber)
				.ColumnPrefix(nameof(Office.PhoneNumber));
			Component(x => x.AlternatePhoneNumber)
				.ColumnPrefix(nameof(Office.AlternatePhoneNumber));
			Map(x => x.OfficeType)
				.CustomType(typeof(NamedConstantUserType<OfficeType>));
		}
	}
}