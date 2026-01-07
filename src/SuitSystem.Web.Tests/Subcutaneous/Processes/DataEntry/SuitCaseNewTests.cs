using System.Linq;

using FluentAssert;

using NUnit.Framework;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;

namespace SuitSystem.Web.Tests.Subcutaneous.Processes.DataEntry
{
	[TestFixture]
	public class SuitCaseNewTests : SubcutaneousIntegrationTestWithRepositoryAndFileSystemResetBeforeEachTest
	{
		[Test][Retry(2)]
		public void Can_create_minimal_Intervention()
		{
			Wrappers.Subcutaneous
				.NewIntervention()
				.Save();

			var @case = Wrappers.Subcutaneous.Repository.GetAll<Case>().Single();
			@case.SuitType.ShouldBeEqualTo(SuitType.Intervention);
			@case.CaseHistory.Count.ShouldBeEqualTo(1);
			var historyItem = @case.CaseHistory.First();
			historyItem.Event.ShouldBeEqualTo(SuitCaseEventType.CaseCreated);
		}

		[Test][Retry(2)]
		public void Can_create_minimal_Suit()
		{
			Wrappers.Subcutaneous
				.NewSuit()
				.Save();

			var @case = Wrappers.Subcutaneous.Repository.GetAll<Case>().Single();
			@case.SuitType.ShouldBeEqualTo(SuitType.Suit);
			@case.CaseHistory.Count.ShouldBeEqualTo(1);
			var historyItem = @case.CaseHistory.First();
			historyItem.Event.ShouldBeEqualTo(SuitCaseEventType.CaseCreated);
		}
	}
}