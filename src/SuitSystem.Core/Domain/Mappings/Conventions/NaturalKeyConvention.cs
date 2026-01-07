using FluentNHibernate.Conventions;
using FluentNHibernate.Conventions.Instances;

using JetBrains.Annotations;

using SuitSystem.Core.Common.Persistence.Domain;

namespace SuitSystem.Core.Domain.Mappings.Conventions
{
	[UsedImplicitly]
	public class NaturalKeyConvention : AttributePropertyConvention<NaturalKeyAttribute>
	{
		protected override void Apply(NaturalKeyAttribute attribute, IPropertyInstance instance)
		{
			instance.UniqueKey("NaturalKey");
		}
	}
}