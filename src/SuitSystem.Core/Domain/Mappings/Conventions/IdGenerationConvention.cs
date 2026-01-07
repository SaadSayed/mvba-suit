using FluentNHibernate.Conventions;
using FluentNHibernate.Conventions.Instances;

using JetBrains.Annotations;

namespace SuitSystem.Core.Domain.Mappings.Conventions
{
	[UsedImplicitly]
	public class IdGenerationConvention : IIdConvention
	{
		public void Apply(IIdentityInstance instance)
		{
			// Ultimately, the following commented out code is where we want to go, but
			// it requires us to generate the UniqueKeys table after running SchemaExport.
//            var tableClause = string.Format("TableName ='{0}'", instance.EntityType.Name);
//            instance.GeneratedBy.HiLo("UniqueKeys", "NextHighValue", "1000", p => p.AddParam("where", tableClause)); 
			instance.GeneratedBy.HiLo("UniqueKeys", "NextHighValue", "1000");
		}
	}
}