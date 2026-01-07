using JetBrains.Annotations;

namespace SuitSystem.Core.Domain.Mappings
{
	[UsedImplicitly]
	public sealed class NewspaperMap : DomainEntityMap<Newspaper>
	{
		public const int NameMaxLength = 255;
		public const int CommentMaxLength = 255;
		public const int EmailMaxLength = 255;
		public const int ContactNameMaxLength = 255;

		public NewspaperMap()
		{
			Map(x => x.Name).Length(NameMaxLength);
			Map(x => x.Comment).Length(CommentMaxLength);
			Map(x => x.Inactive);
			References(x => x.County)
				.Not.Nullable();
			Map(x => x.ContactName).Length(ContactNameMaxLength);
			Map(x => x.Email).Length(EmailMaxLength);
			Map(x => x.PublicationDay);
			Component(x => x.Address);
			Component(x => x.Phone)
				.ColumnPrefix(nameof(Newspaper.Phone));
			Component(x => x.Fax)
				.ColumnPrefix(nameof(Newspaper.Fax));
		}
	}
}