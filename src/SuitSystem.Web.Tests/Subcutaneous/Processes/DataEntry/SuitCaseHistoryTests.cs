using System.Linq;

using FluentAssert;

using NUnit.Framework;

using SuitSystem.Core.Domain;

namespace SuitSystem.Web.Tests.Subcutaneous.Processes.DataEntry
{
	[TestFixture]
	public class SuitCaseHistoryTests : SubcutaneousIntegrationTestWithRepositoryAndFileSystemResetBeforeEachTest
	{
		[Test][Retry(2)]
		public void Should_be_able_to_save_Comments()
		{
			const string comments = "opkasopkdpao";

			Wrappers.Subcutaneous
				.NewSuit()
				.Save()
                .ReturnToCase()
                .NewDefendant()
				.Save()
				.SaveComment(comments)
				.ReturnToCase()
				.GotoCaseHistory()
				.Set(x => x.Comment = comments)
				.SaveComments();

			var @case = Repository.GetAll<Case>().Single();

			var comment = @case.CaseHistory.Last();
			comment.Details.ShouldBeEqualTo(comments);
			comment.Document.ShouldNotBeNull("Case comment should save DocumentType.None not null");
		}
	}
}