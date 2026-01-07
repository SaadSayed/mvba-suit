using System.Collections.Generic;

using FluentAssert;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Web.Models.DocumentModelMappers;
using SuitSystem.Core.Web.Models.JSON;

using CreditsForCase = SuitSystem.Core.Web.Models.JSON.CreditsForCase;

namespace SuitSystem.Web.Tests.Models.DocumentModelMappers
{
	[UsedImplicitly]
	public class MapCreditsTests
	{
		[TestFixture]
		public class When_asked_to_map
		{
			[Test][Retry(2)]
			public void Given_a_value__Should_map_the_value()
			{
				var source = new MiscellaneousDocumentsModel
				{
					CreditsForCases = new List<CreditsForCase>
					{
						new CreditsForCase
						{
							CaseId = 1,
							Credits = 10
						}
					}
				};
				var container = new TemplateAggregateListContainer();
				MapCredits.Map(source, container);
				container.CreditsForCases.Count.ShouldBeEqualTo(1);
				container.CreditsForCases[0].Credits.ShouldBeEqualTo(10);
			}
		}
	}
}