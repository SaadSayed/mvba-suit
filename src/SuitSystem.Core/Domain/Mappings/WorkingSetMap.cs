using JetBrains.Annotations;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Domain.UserTypes;

namespace SuitSystem.Core.Domain.Mappings
{
	[UsedImplicitly]
	public class WorkingSetMap : DomainEntityMap<WorkingSet>
	{
		public const int NameMaxLength = 255;
		public const int CommentMaxLength = 1000;

		public WorkingSetMap()
		{
			Map(x => x.Name).Length(NameMaxLength);
			Map(x => x.Comment).Length(CommentMaxLength);
			References(x => x.CreatedBy);
			References(x => x.SharedBy);
			Map(x => x.CreateDate);
			Map(x => x.SharedDate);
			Map(x => x.WorkingSetType)
				.CustomType(typeof(NamedConstantUserType<WorkingSetType>));
			Map(x => x.IsCurrent);
			Map(x => x.DisplayOrderNumber);
			References(x => x.Owner);
			Map(x => x.ReferenceId);
		}
	}
}