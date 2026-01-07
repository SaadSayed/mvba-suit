using JetBrains.Annotations;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Domain.UserTypes;

namespace SuitSystem.Core.Domain.Mappings
{
	[UsedImplicitly]
	public class EntityMap : KeyEntityMap<Entity>
	{
		public const int ContractLongNameMaxLength = 255;
		public const int EntityCodeMaxLength = 255;

		public EntityMap()
		{
			Map(x => x.ContractLongName).Length(ContractLongNameMaxLength);
			Map(x => x.EntityCode).Length(EntityCodeMaxLength);
			Map(x => x.IsActive);
			References(x => x.Jurisdiction);
			Map(x => x.ProcessingSequence);
			Map(x => x.ContractStatus)
				.CustomType(typeof(NamedConstantUserType<ContractStatus>));
		}
	}
}