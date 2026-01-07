using FluentAssert;

using NUnit.Framework;

using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Web.Tests.Models.JSON
{
	[TestFixture]
	public class BatchListItemModelTests
	{
		[Test][Retry(2)]
		public void Given_a_batch_id__should_strip_the_Batch_SLASH_prefix_from_the_id()
		{
			const string id = "Batch/foo";
			var item = new BatchListItemModel(id, "Bar", false);
			item.Id.ShouldBeEqualTo("foo");
		}
	}
}