using FluentNHibernate.Conventions;
using FluentNHibernate.Conventions.Instances;

using JetBrains.Annotations;

namespace SuitSystem.Core.Domain.Mappings.Conventions
{
	[UsedImplicitly]
	public class ReferenceConvention : IReferenceConvention
	{
		public void Apply(IManyToOneInstance instance)
		{
			instance.ForeignKey($"FK_{instance.EntityType.Name}{instance.Name}Id");
		}
	}

	[UsedImplicitly]
	public class ManyToManyConvention : IHasManyToManyConvention
	{
		public void Apply(IManyToManyCollectionInstance instance)
		{
			instance.Key.ForeignKey($"FK_{instance.TableName}{instance.EntityType.Name}Id");
		}
	}

	[UsedImplicitly]
	public class OneToManyConvention : IHasManyConvention
	{
		public void Apply(IOneToManyCollectionInstance instance)
		{
			instance.Key.ForeignKey($"FK_{instance.TableName}{instance.EntityType.Name}Id");
		}
	}
}