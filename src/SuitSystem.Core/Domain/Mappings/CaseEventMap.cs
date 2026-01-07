using JetBrains.Annotations;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Domain.UserTypes;

namespace SuitSystem.Core.Domain.Mappings
{
	[UsedImplicitly]
	public class CaseEventMap : DomainEntityMap<CaseEvent>
	{
		public const int DetailsMaxLength = 4000;

		public CaseEventMap()
		{
			Map(x => x.Event)
				.CustomType(typeof(NamedConstantUserType<SuitCaseEventType>));
			Map(x => x.Document)
				.CustomType(typeof(NamedConstantUserType<DocumentType>));
			References(x => x.Case);
			Map(x => x.CreateDate);
			Map(x => x.EventDate);
			Map(x => x.Details).Length(DetailsMaxLength);
			References(x => x.CreatedBy);
			Map(x => x.ReferenceId);
		}
	}
}