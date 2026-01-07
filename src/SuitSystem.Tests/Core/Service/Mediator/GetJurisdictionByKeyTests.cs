using System;

using FluentAssert;

using MediatR;

using NUnit.Framework;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Tests.Core.Service.Mediator
{
	[TestFixture]
	public class TryGetJurisdictionByKeyTests : IntegrationTestBase
	{
		[Test][Retry(2)]
		public void Given_jurisdiction_key_contains_a_valid_Jurisdiction_key__Should_return_the_Jurisdiction()
		{
			const string key = "L001";
			var jurisdiction = new Jurisdiction
			{
				PlaintiffLongName = "Bob",
				JurisdictionCode = key
			};
			IoCUtility.GetInstance<IRepository>().Save(jurisdiction);
			var mediator = IoCUtility.GetInstance<IMediator>();
			var result = mediator.TryGetJurisdiction(key);
			result.ShouldNotBeNull();
			result.ShouldBeSameInstanceAs(jurisdiction);
		}

		[Test][Retry(2)]
		public void Given_jurisdiction_key_contains_an_invalid_Jurisdiction_key__Should_return_null()
		{
			const string key = "LUnknown";
			var mediator = IoCUtility.GetInstance<IMediator>();
			var result = mediator.TryGetJurisdiction(key);
			result.ShouldBeNull();
		}

		[Test][Retry(2)]
		public void Given_jurisdiction_key_contains_only_whitespace__Should_return_null()
		{
			const string key = "\t\r\n ";
			var mediator = IoCUtility.GetInstance<IMediator>();
			var result = mediator.TryGetJurisdiction(key);
			result.ShouldBeNull();
		}

		[Test][Retry(2)]
		public void Given_jurisdiction_key_does_not_start_with_L__Should_return_null()
		{
			const string key = "test";
			var jurisdiction = new Jurisdiction
			{
				PlaintiffLongName = "Bob",
				JurisdictionCode = key
			};
			IoCUtility.GetInstance<IRepository>().Save(jurisdiction);
			var mediator = IoCUtility.GetInstance<IMediator>();
			var result = mediator.TryGetJurisdiction(key);
			result.ShouldBeNull();
		}

		[Test][Retry(2)]
		public void Given_jurisdiction_key_is_empty__Should_return_null()
		{
			const string key = "";
			var mediator = IoCUtility.GetInstance<IMediator>();
			var result = mediator.TryGetJurisdiction(key);
			result.ShouldBeNull();
		}
	}
	[TestFixture]
	public class GetJurisdictionByKeyTests : IntegrationTestBase
	{
		[Test][Retry(2)]
		public void Given_jurisdiction_key_contains_a_valid_Jurisdiction_key__Should_return_the_Jurisdiction()
		{
			const string key = "L001";
			var jurisdiction = new Jurisdiction
			{
				PlaintiffLongName = "Bob",
				JurisdictionCode = key
			};
			IoCUtility.GetInstance<IRepository>().Save(jurisdiction);
			var mediator = IoCUtility.GetInstance<IMediator>();
			var result = mediator.GetJurisdiction(key);
			result.ShouldNotBeNull();
			result.ShouldBeSameInstanceAs(jurisdiction);
		}

		[Test][Retry(2)]
		public void Given_jurisdiction_key_contains_an_invalid_Jurisdiction_key__Should_throw()
		{
			const string key = "LUnknown";
			var mediator = IoCUtility.GetInstance<IMediator>();
			Assert.Throws<ArgumentOutOfRangeException>(() => mediator.GetJurisdiction(key));
		}
	}
}