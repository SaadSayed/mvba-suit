using JetBrains.Annotations;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Domain.UserTypes;

namespace SuitSystem.Core.Domain.Mappings
{
	[UsedImplicitly]
	public class SaleEventMap : DomainEntityMap<SaleEvent>
	{
		public const int DetailsMaxLength = 4000;
		public SaleEventMap()
		{
			Map(x => x.Event)
				.CustomType(typeof(NamedConstantUserType<SaleEventType>));
			Map(x => x.Document)
				.CustomType(typeof(NamedConstantUserType<DocumentType>));
			References(x => x.Sale);
			Map(x => x.CreateDate);
			Map(x => x.EventDate);
			Map(x => x.Details).Length(4000);
			References(x => x.CreatedBy);
			Map(x => x.ReferenceId);
		}
	}
}