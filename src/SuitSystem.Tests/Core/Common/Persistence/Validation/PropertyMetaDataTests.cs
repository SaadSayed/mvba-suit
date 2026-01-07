using System;
using System.Linq.Expressions;

using FluentAssert;

using NUnit.Framework;

using SuitSystem.Core.Common.Persistence.Validation;

namespace SuitSystem.Tests.Core.Common.Persistence.Validation
{
	public class PropertyMetaDataTests
	{
		public class TestObject
		{
			public string TestProperty { get; set; }
		}

		[TestFixture]
		public class When_asked_to_get_PropertyMetaData_From_a_Property_Expression
		{
			[Test][Retry(2)]
			public void Should_populate_the_PropertyInfo_field()
			{
				var testObject = new TestObject();
				Expression<Func<string>> input = () => testObject.TestProperty;
				var propertyMetaData = PropertyMetaData.From(input);
				propertyMetaData.ShouldNotBeNull();
				propertyMetaData.PropertyInfo.ShouldNotBeNull();
			}
		}
	}
}