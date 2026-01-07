using System.Linq;

using FluentAssert;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Pacer;
using SuitSystem.Core.Web.Actions.Bankruptcy.Mediator;
using SuitSystem.Tests.Core.PacerData;

// ReSharper disable IdentifierTypo

namespace SuitSystem.Tests.Core
{
	[UsedImplicitly]
	public class PacerDataAssignedToParserTests
	{
		[TestFixture]
		public class Given_name_that_has_title__Judge : IntegrationTestBase
		{
			[Test][Retry(2)]
			public void Should_find_the_name_and_remove_the_title()
			{
				var lines = PacerDataReader.ReadPacerDataFile(PacerDataFileNames.AmericanAirlines);
				var grouped = TryPopulateBankruptcyCaseFromPacerText.CreateGroups(lines);
				var parser = IoCUtility.GetInstance<MapPacerDataAssignedTo>();
				var group = grouped.First(parser.IsMatch);

				var @case = new BankruptcyCase();
				parser.Populate(@case, group, false);
				@case.Judge.ShouldBeEqualTo("Sean H. Lane");
			}
		}

		[TestFixture]
		public class Given_name_that_has_title__Chief_Judge : IntegrationTestBase
		{
			[Test][Retry(2)]
			public void Should_find_the_name_and_remove_the_title()
			{
				var lines = PacerDataReader.ReadPacerDataFile(PacerDataFileNames.DavidsonProSe);
				var grouped = TryPopulateBankruptcyCaseFromPacerText.CreateGroups(lines);
				var parser = IoCUtility.GetInstance<MapPacerDataAssignedTo>();
				var group = grouped.First(parser.IsMatch);

				var @case = new BankruptcyCase();
				parser.Populate(@case, group, false);
				@case.Judge.ShouldBeEqualTo("Bill Parker");
			}
		}

		[TestFixture]
		public class Given_name_that_has_title__Bankruptcy_Judge : IntegrationTestBase
		{
			[Test][Retry(2)]
			public void Should_find_the_name_and_remove_the_title()
			{
				const string lines = "U.S. Bankruptcy Court\nSouthern District of Texas (Houston)\nBankruptcy Petition #: 20-34416\n\nAssigned to: Bankruptcy Judge Christopher M. Lopez\nChapter 7\nVoluntary\nNo asset\n\nDate filed:\t  09/02/2020\n341 meeting:\t  10/06/2020\nDeadline for objecting to discharge:\t  12/07/2020\nDeadline for financial mgmt. course:\t  12/07/2020\n\nDebtor\nReina Torres Mejia\n317 Hatton Rd.\nWharton, TX 77488\nWHARTON-TX\nSSN / ITIN: xxx-xx-6359\n\nrepresented by\tChristopher Todd Morrison\nAttorney at Law\n1306 Dorothy Street\nHouston, Tx 77008\n713-863-1001\nFax : 713-863-0024\nEmail: attyctm2100@yahoo.com\n\nTrustee\nChristopher R Murray\nJones Murray & Beatty LLP\n4119 Montrose Blvd.\nSte. 230\nHouston, TX 77006\n832-529-3027";
				var grouped = TryPopulateBankruptcyCaseFromPacerText.CreateGroups(lines);
				var parser = IoCUtility.GetInstance<MapPacerDataAssignedTo>();
				var group = grouped.First(parser.IsMatch);

				var @case = new BankruptcyCase();
				parser.Populate(@case, group, false);
				@case.Judge.ShouldBeEqualTo("Christopher M. Lopez");
			}
		}

		[TestFixture]
		public class Given_name_that_has_title__Chief_Bkptcy_Judge : IntegrationTestBase
		{
			[Test][Retry(2)]
			public void Should_find_the_name_and_remove_the_title()
			{
				const string lines = "U.S. Bankruptcy Court\nWestern District of Texas (Waco)\nBankruptcy Petition #: 20-60622-rbk\n\nAssigned to: Chief Bkptcy Judge Ronald B. King\nChapter 13\nVoluntary\nAsset\n\nDate filed:\t  09/11/2020\n\nDebtor\nMaria Correa\n1019 South 27th Street\nTemple, TX 76504\nBELL-TX\nSSN / ITIN: xxx-xx-6692\naka Maria M. Castillo-Correa\n\nrepresented by\tEd L. Laughlin2\n1509 W. Avenue J\nTemple, TX 76504\n(254)773-8399\nEmail: ed@edlaughlin.com\n\nTrustee\nG. Ray Hendren\n4505 Spicewood Springs Rd\nSte. 205\nAustin, TX 78759\n(512) 474-6309";
				var grouped = TryPopulateBankruptcyCaseFromPacerText.CreateGroups(lines);
				var parser = IoCUtility.GetInstance<MapPacerDataAssignedTo>();
				var group = grouped.First(parser.IsMatch);

				var @case = new BankruptcyCase();
				parser.Populate(@case, group, false);
				@case.Judge.ShouldBeEqualTo("Ronald B. King");
			}
		}
		[TestFixture]
		public class Given_name_that_does_not_have_a_title : IntegrationTestBase
		{
			[Test][Retry(2)]
			public void Should_find_the_name()
			{
				var lines = PacerDataReader.ReadPacerDataFile(PacerDataFileNames.Arctic);
				var grouped = TryPopulateBankruptcyCaseFromPacerText.CreateGroups(lines);
				var parser = IoCUtility.GetInstance<MapPacerDataAssignedTo>();
				var group = grouped.First(parser.IsMatch);

				var @case = new BankruptcyCase();
				parser.Populate(@case, group, false);
				@case.Judge.ShouldBeEqualTo("Kevin Gross");
			}
		}
		[TestFixture]
		public class Given_assigned_to_is_not_at_the_start_of_a_group : IntegrationTestBase
		{
			[Test][Retry(2)]
			public void Should_find_the_name()
			{
				var lines = PacerDataReader.ReadPacerDataFile(PacerDataFileNames.GregoryHunt);
				var grouped = TryPopulateBankruptcyCaseFromPacerText.CreateGroups(lines);
				var parser = IoCUtility.GetInstance<MapPacerDataAssignedTo>();
				var group = grouped.First(parser.IsMatch);

				var @case = new BankruptcyCase();
				parser.Populate(@case, group, false);
				@case.Judge.ShouldBeEqualTo("D. Michael Lynn");
			}
		}
	}
}