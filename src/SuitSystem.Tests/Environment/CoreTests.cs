using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;

using FluentNHibernate;

using JetBrains.Annotations;

using MvbaCore.CodeQuery;

using NUnit.Framework;

using SuitSystem.Core.Common.Persistence;
using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Tests.Core.Common;

using MethodAttributeTestBase = SuitSystem.Tests.Core.Common.MethodAttributeTestBase;

namespace SuitSystem.Tests.Environment
{
	[UsedImplicitly]
	public class CoreTests
	{
		private const string AssemblyName = "SuitSystem.Core";

        [TestFixture]
        [Ignore("manual")]
        public class When_checking_Converter_methods : MethodAttributeTestBase
		{
			protected override IEnumerable<Type> Types
			{
				get
				{
					var assembly = Assembly.Load(AssemblyName);
					return assembly.GetTypes().Where(x => x.Name.EndsWith("Converter"));
				}
			}
		}


		[TestFixture]
		public class When_checking_domain_entity_mappings
		{
			[Test][Retry(2)]
			[Ignore("manual")]
			public void Should_have_mapping_for_every_read_write_domain_object_property()
			{
				var assembly = Assembly.Load(AssemblyName);
				var maps = assembly
					.GetTypes()
					.Where(x => x.Name.EndsWith("Map"))
					.Where(x => typeof(IMappingProvider).IsAssignableFrom(x));

				var result = new StringBuilder();
				foreach (var mapType in maps)
				{
					var mappingProvider = (IMappingProvider)mapType.CreateInstance();
					var classMapping = mappingProvider.GetClassMapping();
					var mappedProperties = classMapping.Properties.Select(x => x.Name).ToHashSet();
					classMapping.Components.Select(x => x.Name).ToHashSet().ForEach(x => mappedProperties.Add(x));
					classMapping.Collections.Select(x => x.Name).ToHashSet().ForEach(x => mappedProperties.Add(x));
					classMapping.References.Select(x => x.Name).ToHashSet().ForEach(x => mappedProperties.Add(x));

					var classProperties = classMapping.Type.GetProperties()
						.ThatHaveASetter().ThatHaveAGetter().Select(x => x.Name).ToHashSet();
					classProperties.Remove(nameof(DomainEntity.Id));

					var unMappedProperties = classProperties.Except(mappedProperties).ToList();

					if (unMappedProperties.Any())
					{
						result.AppendFormat(" {0} has following unmapped properties: ", classMapping.Type.Name);
						result.Append(unMappedProperties.ToList().Join(", "));
						result.Append(" - please add a mapping to " + classMapping.Type.Name);
						result.Append(System.Environment.NewLine);
					}
				}

				if (result.Length > 0)
				{
					Assert.Fail(result.ToString());
				}
			}
		}

		[TestFixture]
		public class When_checking_domain_entity_properties
		{
			[Test][Retry(2)]
			public void Should_not_be_able_to_write_to_properties_that_return_a_collection_of_domain_entities()
			{
				var result = new StringBuilder();

				var assembly = Assembly.Load(AssemblyName);
				var entities = assembly.GetTypes()
					.Where(x => typeof(IPersistent).IsAssignableFrom(x))
					// ReSharper disable once PossibleNullReferenceException
					.Where(x=>!x.Namespace.StartsWith("SuitSystem.Core.Common"))
					.OrderBy(x => x.Name);
				foreach (var entity in entities)
				{
					var properties = entity.GetProperties()
						.Where(x => typeof(IEnumerable).IsAssignableFrom(x.PropertyType))
						.Where(x => x.PropertyType != typeof(string))
						.OrderBy(x => x.Name);

					foreach (var property in properties)
					{
						var setter = property.GetSetMethod();
						if (!(setter is null))
						{
							result.AppendLine(entity.Name + "." + property.Name + " should have a private setter so the developer doesn't accidentally replace the list.");
						}
					}
				}

				if (result.Length > 0)
				{
					Assert.Fail(result.ToString());
				}
			}
		}
	}
}