using System;

using FluentNHibernate.Conventions;
using FluentNHibernate.Conventions.Instances;

using JetBrains.Annotations;

using SuitSystem.Core.Common.Persistence.Domain;

namespace SuitSystem.Core.Domain.Mappings.Conventions
{
	[UsedImplicitly]
	public class NaturalKeyConventionForReferences : IReferenceConvention
	{
		public void Apply(IManyToOneInstance instance)
		{
			instance.Column($"{instance.Property.Name}Id");
			if (Attribute.IsDefined(instance.Property.MemberInfo, typeof(NaturalKeyAttribute)))
			{
				instance.UniqueKey("NaturalKey");
			}
		}
	}
}