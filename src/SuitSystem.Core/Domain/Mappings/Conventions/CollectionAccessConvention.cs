using FluentNHibernate.Conventions;
using FluentNHibernate.Conventions.Inspections;
using FluentNHibernate.Conventions.Instances;

using JetBrains.Annotations;

namespace SuitSystem.Core.Domain.Mappings.Conventions
{
	[UsedImplicitly]
	public class CollectionAccessConvention : ICollectionConvention
	{
		public void Apply(ICollectionInstance instance)
		{
			instance.Access.CamelCaseField(CamelCasePrefix.Underscore);
		}
	}
}