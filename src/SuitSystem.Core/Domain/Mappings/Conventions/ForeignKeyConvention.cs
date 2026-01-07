using System;

using FluentNHibernate;

using JetBrains.Annotations;

namespace SuitSystem.Core.Domain.Mappings.Conventions
{
	[UsedImplicitly]
	public class ForeignKeyConvention : FluentNHibernate.Conventions.ForeignKeyConvention
	{
		protected override string GetKeyName(Member property, Type type)
		{
			return $"{(property is null ? type.Name : property.Name)}Id";
		}
	}
}