using System;
using System.Linq;

using FluentAssert;

using JetBrains.Annotations;

using MediatR;

using NUnit.Framework;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Web.Actions.Reference;
using SuitSystem.Core.Web.Actions.Reference.Mediator;
using SuitSystem.Web.Tests.Subcutaneous;

namespace SuitSystem.Web.Tests.Models.Converters
{
	[UsedImplicitly]
	public class ConvertToClerkTests
	{
		[TestFixture]
		public class When_creating_a_new_Clerk : SubcutaneousIntegrationTestBase
		{
			[Test][Retry(2)]
			public void Should_set_Inactive_to_false()
            {
                var county = TestObjects.AnyCounty;
                var clerkTypes = ClerkType.GetAll().ToList();
                var clerkType = clerkTypes[new Random().Next(clerkTypes.Count)];
                var courtesyTitles = CourtesyTitleType.GetAll().ToList();
                var courtesyTitle = courtesyTitles[new Random().Next(courtesyTitles.Count)];
                const string name = "Bob";

                var clerk = new Clerk();
                var source = new CreateClerk.Request
                {
                    CountyKey = county.Key,
                    ClerkTypeKey = clerkType.Key,
                    CourtesyTitleTypeKey = courtesyTitle.Key,
                    Name = name
                };
				IoCUtility.GetInstance<IMediator>().Send(new PopulateClerk.Request(source, clerk)).Wait();
				clerk.Inactive.ShouldBeFalse();
			}
		}
	}
}