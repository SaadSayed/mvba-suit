using System;

using FluentAssert;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Core.Web.Models.DocumentModelMappers;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Core.Xpertdoc.TemplateData;

namespace SuitSystem.Web.Tests.Models.DocumentModelMappers
{
	[UsedImplicitly]
	public class MapDeadlineDateTests
	{
		[TestFixture]
		public class When_asked_to_map
		{
			[Test][Retry(2)]
			public void Given_a_date__Should_map_the_date()
			{
				var source = new LetterModel
				{
					DeadlineDate = new DateTime(2016, 4, 15)
				};
				var templateData = new TemplateData();
				MapDeadlineDate.Map(source, templateData);
				templateData.DeadlineDate.ShouldBeEqualTo(source.DeadlineDate);
			}
		}
	}
}