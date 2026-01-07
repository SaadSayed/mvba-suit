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
	public class PacerDataAssetParserTests
	{
		[TestFixture]
		public class Given_a_group_for_has__No_asset : IntegrationTestBase
		{
			[Test][Retry(2)]
			public void Should_set_asset_to__NoAsset()
			{
				var lines = PacerDataReader.ReadPacerDataFile(PacerDataFileNames.BonnieWhite);
				var grouped = TryPopulateBankruptcyCaseFromPacerText.CreateGroups(lines);
				var parser = IoCUtility.GetInstance<MapPacerDataAsset>();
				var group = grouped.First(parser.IsMatch);

				var @case = new BankruptcyCase();
				parser.Populate(@case, group, false);
				@case.AssetType.ShouldBeEqualTo(AssetType.NoAsset);
			}
		}

		[TestFixture]
		public class Given_a_group_for_has__Unknown_assets : IntegrationTestBase
		{
			[Test][Retry(2)]
			public void Should_set_asset_to__Unknown_assets()
			{
				var lines = PacerDataReader.ReadPacerDataFile(PacerDataFileNames.Arctic);
				var grouped = TryPopulateBankruptcyCaseFromPacerText.CreateGroups(lines);
				var parser = IoCUtility.GetInstance<MapPacerDataAsset>();
				var group = grouped.First(parser.IsMatch);

				var @case = new BankruptcyCase();
				parser.Populate(@case, group, false);
				@case.AssetType.ShouldBeEqualTo(AssetType.UnknownAsset);
			}
		}

		[TestFixture]
		public class Given_a_group_that_has__Asset : IntegrationTestBase
		{
			[Test][Retry(2)]
			public void Should_set_asset_to__Asset()
			{
				var lines = PacerDataReader.ReadPacerDataFile(PacerDataFileNames.AmericanAirlines);
				var grouped = TryPopulateBankruptcyCaseFromPacerText.CreateGroups(lines);
				var parser = IoCUtility.GetInstance<MapPacerDataAsset>();
				var group = grouped.First(parser.IsMatch);

				var @case = new BankruptcyCase();
				parser.Populate(@case, group, false);
				@case.AssetType.ShouldBeEqualTo(AssetType.Asset);
			}
		}
	}
}