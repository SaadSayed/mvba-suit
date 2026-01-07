using System.Linq;

using FluentAssert;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Pacer;
using SuitSystem.Core.Web.Actions.Bankruptcy.Mediator;
using SuitSystem.Tests.Core.PacerData;

namespace SuitSystem.Tests.Core
{
	[UsedImplicitly]
	public class PacerDataChapterParserTests
	{
		[TestFixture]
		public class Given_a_Case_that_already_has_a_ChapterType : IntegrationTestBase
		{
			[Test][Retry(2)]
			public void Should_replace_the_existing_ChapterType()
			{
				var lines = PacerDataReader.ReadPacerDataFile(PacerDataFileNames.AmericanAirlines);
				var grouped = TryPopulateBankruptcyCaseFromPacerText.CreateGroups(lines);
				var parser = IoCUtility.GetInstance<MapPacerDataChapter>();
				var group = grouped.First(parser.IsMatch);

				var existingChapterType = ChapterType.Chapter9;
				var @case = new BankruptcyCase
					{
						ChapterType = existingChapterType
					};
				parser.Populate(@case, group, false);
				@case.ChapterType.Key.ShouldNotBeEqualTo(existingChapterType.Key);
			}
		}
		[TestFixture]
		public class Given_a_group_for_a_chapter_11_case : IntegrationTestBase
		{
			[Test][Retry(2)]
			public void Should_set_the_type_to_Chapter_11()
			{
				var lines = PacerDataReader.ReadPacerDataFile(PacerDataFileNames.AmericanAirlines);
				var grouped = TryPopulateBankruptcyCaseFromPacerText.CreateGroups(lines);
				var parser = IoCUtility.GetInstance<MapPacerDataChapter>();
				var group = grouped.First(parser.IsMatch);

				var @case = new BankruptcyCase();
				parser.Populate(@case, group, false);
				@case.ChapterType.ShouldBeEqualTo(ChapterType.Chapter11);
			}
		}

		[TestFixture]
		public class Given_a_group_for_a_chapter_12_case : IntegrationTestBase
		{
			[Test][Retry(2)]
			public void Should_set_the_type_to_Chapter_12()
			{
				var lines = PacerDataReader.ReadPacerDataFile(PacerDataFileNames.JoeBaker);
				var grouped = TryPopulateBankruptcyCaseFromPacerText.CreateGroups(lines);
				var parser = IoCUtility.GetInstance<MapPacerDataChapter>();
				var group = grouped.First(parser.IsMatch);

				var @case = new BankruptcyCase();
				parser.Populate(@case, group, false);
				@case.ChapterType.ShouldBeEqualTo(ChapterType.Chapter12);
			}
		}

		[TestFixture]
		public class Given_a_group_for_a_chapter_13_case : IntegrationTestBase
		{
			[Test][Retry(2)]
			public void Should_set_the_type_to_Chapter_13()
			{
				var lines = PacerDataReader.ReadPacerDataFile(PacerDataFileNames.StarlaSmith);
				var grouped = TryPopulateBankruptcyCaseFromPacerText.CreateGroups(lines);
				var parser = IoCUtility.GetInstance<MapPacerDataChapter>();
				var group = grouped.First(parser.IsMatch);

				var @case = new BankruptcyCase();
				parser.Populate(@case, group, false);
				@case.ChapterType.ShouldBeEqualTo(ChapterType.Chapter13);
			}

			[Test][Retry(2)]
			public void Given_Chapter_is_on_line_following_Assigned_to__should_set_the_Chapter()
			{
				const string lines = @"
Assigned to: 
Chapter 13
Voluntary
Asset";
				var grouped = TryPopulateBankruptcyCaseFromPacerText.CreateGroups(lines);
				var parser = IoCUtility.GetInstance<MapPacerDataChapter>();
				var group = grouped.First(parser.IsMatch);

				var @case = new BankruptcyCase();
				parser.Populate(@case, group, false);
				@case.ChapterType.ShouldBeEqualTo(ChapterType.Chapter13);
			}
		}

		[TestFixture]
		public class Given_a_group_for_a_chapter_7_case : IntegrationTestBase
		{
			[Test][Retry(2)]
			public void Should_set_the_type_to_Chapter_7()
			{
				var lines = PacerDataReader.ReadPacerDataFile(PacerDataFileNames.DavidTaylor);
				var grouped = TryPopulateBankruptcyCaseFromPacerText.CreateGroups(lines);
				var parser = IoCUtility.GetInstance<MapPacerDataChapter>();
				var group = grouped.First(parser.IsMatch);

				var @case = new BankruptcyCase();
				parser.Populate(@case, group, false);
				@case.ChapterType.ShouldBeEqualTo(ChapterType.Chapter7);
			}

			[Test][Retry(2)]
			public void Given_hearing_location_line_comes_before_the_chapter_line__should_set_the_type_to_Chapter_7()
			{
				const string lines = @"Assigned to: Judge Robert D. Martin
Hearing Location: Madison
Chapter 7
Voluntary
No asset    
Date filed:      10/13/2005";
				var grouped = TryPopulateBankruptcyCaseFromPacerText.CreateGroups(lines);
				var parser = IoCUtility.GetInstance<MapPacerDataChapter>();
				var group = grouped.First(parser.IsMatch);

				var @case = new BankruptcyCase();
				parser.Populate(@case, group, false);
				@case.ChapterType.ShouldBeEqualTo(ChapterType.Chapter7);
			}
		}

		[TestFixture]
		public class Given_a_group_for_a_chapter_9_case : IntegrationTestBase
		{
			[Test][Retry(2)]
			public void Should_set_the_type_to_Chapter_9()
			{
				var lines = PacerDataReader.ReadPacerDataFile(PacerDataFileNames.LostRivers);
				var grouped = TryPopulateBankruptcyCaseFromPacerText.CreateGroups(lines);
				var parser = IoCUtility.GetInstance<MapPacerDataChapter>();
				var group = grouped.First(parser.IsMatch);

				var @case = new BankruptcyCase();
				parser.Populate(@case, group, false);
				@case.ChapterType.ShouldBeEqualTo(ChapterType.Chapter9);
			}
		}
	}
}