using JetBrains.Annotations;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Domain.UserTypes;

namespace SuitSystem.Core.Domain.Mappings
{
	[UsedImplicitly]
	public sealed class CitationMap : DomainEntityMap<Citation>
	{
		public const int CommentsMaxLength = 255;
		public const int ServiceAddressMaxLength = 2000;
		public const int ServicePartyMaxLength = 255;

		public CitationMap()
		{
			References(x => x.Defendant);
			Map(x => x.ServiceType)
				.CustomType(typeof(NamedConstantUserType<ServiceType>));
			Map(x => x.Outcome)
				.CustomType(typeof(NamedConstantUserType<ServiceOutcomeType>));
			Map(x => x.Comments).Length(CommentsMaxLength);
			Map(x => x.IssueDate);
			Map(x => x.CitationDate);
			Map(x => x.OutcomeDate);
			Map(x => x.ReturnDate);
			Map(x => x.SecretaryOfStateType)
				.CustomType(typeof(NamedConstantUserType<SecretaryOfStateType>));
			Map(x => x.ServiceAddress).Length(ServiceAddressMaxLength);
			Map(x => x.ServiceParty).Length(ServicePartyMaxLength);
			Map(x => x.ServicePartyType)
				.CustomType(typeof(NamedConstantUserType<ServicePartyType>));
			Map(x => x.FirstPublicationDate);
			Map(x => x.SecondPublicationDate);
			References(x => x.Newspaper);
		}
	}
}