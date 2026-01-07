using JetBrains.Annotations;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Domain.UserTypes;

namespace SuitSystem.Core.Domain.Mappings
{
	[UsedImplicitly]
	public sealed class LawOfficerMap : DomainEntityMap<LawOfficer>
	{
		public const int NameMaxLength = 255;
		public const int DeputyNameMaxLength = 255;
		public const int ContactNameMaxLength = 255;
		public const int CommentMaxLength = 1000;

		public LawOfficerMap()
		{
			Map(x => x.Name).Length(NameMaxLength);
			Map(x => x.ContactName).Length(ContactNameMaxLength);
			Map(x => x.DeputyName).Length(DeputyNameMaxLength);
			Map(x => x.Comment).Length(CommentMaxLength);
			Map(x => x.PrecinctNumber);
			Map(x => x.Inactive);
			Map(x => x.DateLastUpdated);
            References(x => x.LastUpdatedBy);
            Map(x => x.IsServiceOfficer);
			Component(x => x.Address);
			Component(x => x.Phone)
				.ColumnPrefix(nameof(LawOfficer.Phone));
			Component(x => x.Fax)
				.ColumnPrefix(nameof(LawOfficer.Fax));
			References(x => x.County)
				.Not.Nullable();
			Map(x => x.LawOfficerType)
				.CustomType(typeof(NamedConstantUserType<LawOfficerType>));
		}
	}
}