using System;

using FluentNHibernate.Conventions;
using FluentNHibernate.Conventions.Instances;

using JetBrains.Annotations;

using SuitSystem.Core.Common.Persistence.Domain;

namespace SuitSystem.Core.Domain.Mappings.Conventions
{
	[UsedImplicitly]
	public class ComponentConvention : IComponentConvention
	{
		public void Apply(IComponentInstance instance)
		{
			if (Attribute.IsDefined(instance.Property.MemberInfo, typeof(NaturalKeyAttribute)))
			{
				foreach (var property in instance.Properties)
				{
					var columnName = $"{instance.Name}{property.Name}";
					property.Column(columnName);
					property.UniqueKey("NaturalKey");
				}
			}
		}
	}
}