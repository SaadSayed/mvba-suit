using System.Collections.Generic;
using System.Linq;
using System.Reflection;

using FluentAssert;

using NUnit.Framework;

using SuitSystem.Core.Common.Persistence.Domain;

namespace SuitSystem.Tests.Core.Common.Persistence.Domain
{
	public class AttributeExtensionTests
	{
		public class DomainEntityWithNaturalKeys : DomainEntity<DomainEntityWithNaturalKeys>
		{
			[NaturalKey]
			public int Age { get; set; }

			public string Description { get; set; }
			[NaturalKey]
			public string Name { get; set; }
		}

		[TestFixture]
		public class When_asked_for_properties_on_an_object
		{
			private DomainEntityWithNaturalKeys _input;
			private List<PropertyInfo> _result;

			[SetUp]
			public void BeforeEachTest()
			{
				_input = new DomainEntityWithNaturalKeys();
				_result = new List<PropertyInfo>();
			}

			[Test][Retry(2)]
			public void Given_a_domain_entity()
			{
				Test.Given(_input)
					.When(asked_to_get_natural_keys)
					.Should(return_properties_marked_natural_keys)
					.Verify();
			}

			private void asked_to_get_natural_keys()
			{
				_result = _input.GetNaturalKeys().ToList();
			}

			private void return_properties_marked_natural_keys()
			{
				_result.Count.ShouldBeEqualTo(2);
				_result.Any(x => x.Name == "Name").ShouldBeTrue();
				_result.Any(x => x.Name == "Age").ShouldBeTrue();
			}
		}
	}
}