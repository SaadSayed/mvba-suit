using JetBrains.Annotations;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Domain.UserTypes;

namespace SuitSystem.Core.Domain.Mappings
{
	[UsedImplicitly]
	public class BankruptcyCaseEventMap : DomainEntityMap<BankruptcyCaseEvent>
	{
		public const int DetailsMaxLength = 4000;

		public BankruptcyCaseEventMap()
		{
			Map(x => x.Event)
				.CustomType(typeof(NamedConstantUserType<BankruptcyCaseEventType>));
			Map(x => x.Document)
				.CustomType(typeof(NamedConstantUserType<DocumentType>));
			References(x => x.BankruptcyCase);
			Map(x => x.CreateDate);
			Map(x => x.EventDate);
			Map(x => x.Details).Length(DetailsMaxLength);
			References(x => x.CreatedBy);
			Map(x => x.ReferenceId);
			HasMany(x => x.BankruptcyClaims)
				.Cascade.All()
				.Inverse();
		}
	}
}