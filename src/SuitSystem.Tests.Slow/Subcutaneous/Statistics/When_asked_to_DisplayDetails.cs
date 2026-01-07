using System.Linq;

using NUnit.Framework;

using SuitSystem.Core.Utilities.Json;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Statistics
{
    [TestFixture]
    public class When_asked_to_DisplayDetails : SubcutaneousIntegrationTestBase
    {
        [Test][Retry(2)]
        public void Given_Type_Suits_and_Jurisdiction_Anderson_County_SpecificStatisticType_SuitStatus_from_log_file__should_get_success()
        {
            var statisticRequest = JsonReaderWriter.DeserializeFromJsonString<StatisticRequestComponentModel>(SuitsAndersonSpecificSuitStatusJsonFromLog);
            TestObjects.GetOrCreateJurisdiction(statisticRequest.Jurisdiction.SelectedValues.First().Key);
            foreach (var selectedValueWithKey in statisticRequest.SuitFilingCounty.SelectedValues)
            {
                TestObjects.GetOrCreateCounty(selectedValueWithKey.Key);
            }
            SubcutaneousStatisticsControllerWrapper.DisplayDetails(statisticRequest); // implicit
        }

        private const string SuitsAndersonSpecificSuitStatusJsonFromLog = @"{
    ""$type"": ""SuitSystem.Core.Web.Models.JSON.StatisticRequestComponentModel, SuitSystem.Core"",
    ""CreateDateFrom"": null,
    ""CreateDateTo"": null,
    ""EventDateFrom"": ""01/01/2024"",
    ""EventDateTo"": ""12/31/2024"",
    ""IncludeDetails"": false,
    ""IncludeHistory"": false,
    ""ShowSubjurisdictions"": false,
    ""Jurisdiction"": {
      ""$type"": ""SuitSystem.Core.Web.Models.JSON.MultiSelectRequestModelHavingSelectedValuesWithKey, SuitSystem.Core"",
      ""SelectedValues"": {
        ""$type"": ""System.Collections.Generic.List`1[[SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core]], mscorlib"",
        ""$values"": [
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""L001""
          }
        ]
      }
    },
    ""Subjurisdiction"": {
      ""$type"": ""SuitSystem.Core.Web.Models.JSON.MultiSelectRequestModelHavingSelectedValuesWithKey, SuitSystem.Core"",
      ""SelectedValues"": {
        ""$type"": ""System.Collections.Generic.List`1[[SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core]], mscorlib"",
        ""$values"": []
      }
    },
    ""SuitStatusType"": {
      ""$type"": ""SuitSystem.Core.Web.Models.JSON.MultiSelectRequestModelHavingSelectedValuesWithKey, SuitSystem.Core"",
      ""SelectedValues"": {
        ""$type"": ""System.Collections.Generic.List`1[[SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core]], mscorlib"",
        ""$values"": [
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""suitfiled""
          }
        ]
      }
    },
    ""SuitFilingCounty"": {
      ""$type"": ""SuitSystem.Core.Web.Models.JSON.MultiSelectRequestModelHavingSelectedValuesWithKey, SuitSystem.Core"",
      ""SelectedValues"": {
        ""$type"": ""System.Collections.Generic.List`1[[SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core]], mscorlib"",
        ""$values"": [
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Anderson""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Andrews""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Angelina""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Aransas""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Archer""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Armstrong""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Atascosa""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Austin""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Bailey""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Bandera""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Bastrop""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Baylor""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Bee""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Bell""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Bexar""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Blanco""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Borden""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Bosque""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Bowie""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Brazoria""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Brazos""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Brewster""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Briscoe""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Brooks""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Brown""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Burleson""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Burnet""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Caldwell""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Calhoun""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Callahan""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Cameron""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Camp""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Carson""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Cass""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Castro""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Chambers""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Cherokee""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Childress""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Clay""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Cochran""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Coke""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Coleman""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Collin""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Collingsworth""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Colorado""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Comal""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Comanche""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Concho""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Cooke""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Coryell""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Cottle""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Crane""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Crockett""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Crosby""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Culberson""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Dallam""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Dallas""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Dawson""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""DeafSmith""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Delta""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Denton""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""DeWitt""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Dickens""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Dimmit""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Donley""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Duval""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Eastland""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Ector""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Edwards""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""ElPaso""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Ellis""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Erath""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Falls""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Fannin""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Fayette""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Fisher""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Floyd""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Foard""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""FortBend""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Franklin""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Freestone""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Frio""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Gaines""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Galveston""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Garza""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Gillespie""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Glasscock""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Goliad""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Gonzales""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Gray""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Grayson""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Gregg""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Grimes""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Guadalupe""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Hale""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Hall""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Hamilton""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Hansford""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Hardeman""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Hardin""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Harris""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Harrison""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Hartley""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Haskell""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Hays""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Hemphill""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Henderson""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Hidalgo""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Hill""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Hockley""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Hood""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Hopkins""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Houston""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Howard""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Hudspeth""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Hunt""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Hutchinson""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Irion""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Jack""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Jackson""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Jasper""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""JeffDavis""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Jefferson""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""JimHogg""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""JimWells""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Johnson""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Jones""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Karnes""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Kaufman""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Kendall""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Kenedy""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Kent""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Kerr""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Kimble""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""King""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Kinney""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Kleberg""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Knox""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""LaSalle""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Lamar""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Lamb""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Lampasas""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Lavaca""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Lee""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Leon""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Liberty""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Limestone""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Lipscomb""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""LiveOak""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Llano""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Loving""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Lubbock""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Lynn""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Madison""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Marion""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Martin""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Mason""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Matagorda""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Maverick""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""McCulloch""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""McLennan""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""McMullen""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Medina""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Menard""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Midland""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Milam""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Mills""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Mitchell""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Montague""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Montgomery""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Moore""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Morris""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Motley""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Nacogdoches""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Navarro""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Newton""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Nolan""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Nueces""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Ochiltree""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Oldham""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Orange""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""PaloPinto""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Panola""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Parker""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Parmer""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Pecos""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Polk""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Potter""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Presidio""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Rains""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Randall""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Reagan""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Real""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""RedRiver""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Reeves""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Refugio""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Roberts""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Robertson""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Rockwall""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Runnels""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Rusk""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Sabine""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""SanAugustine""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""SanJacinto""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""SanPatricio""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""SanSaba""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Schleicher""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Scurry""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Shackelford""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Shelby""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Sherman""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Smith""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Somervell""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Starr""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Stephens""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Sterling""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Stonewall""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Sutton""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Swisher""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Tarrant""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Taylor""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Terrell""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Terry""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Throckmorton""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Titus""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""TomGreen""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Travis""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Trinity""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Tyler""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Upshur""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Upton""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Uvalde""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""ValVerde""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""VanZandt""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Victoria""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Walker""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Waller""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Ward""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Washington""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Webb""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Wharton""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Wheeler""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Wichita""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Wilbarger""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Willacy""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Williamson""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Wilson""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Winkler""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Wise""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Wood""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Yoakum""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Young""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Zapata""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Zavala""
          }
        ]
      }
    },
    ""SuitDocumentType"": {
      ""$type"": ""SuitSystem.Core.Web.Models.JSON.MultiSelectRequestModelHavingSelectedValuesWithKey, SuitSystem.Core"",
      ""SelectedValues"": {
        ""$type"": ""System.Collections.Generic.List`1[[SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core]], mscorlib"",
        ""$values"": [
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""abstractofjudgment""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""adlitemreport""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""mineralappaffidavit""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""perspropappaffidavit""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""mineralapp""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""perspropapp""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""certifiedtaxaffidavit""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""citation""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""citationbyposting""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""citationbypublication""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""courtcostsjudgment""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""dismissalwithcosts""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""dismissal""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""dismissalanddissolution""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""dismissalforwantofprosecution""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""suitjudgment""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""lispendens""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""militaryserviceaffidavit""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""motionandordertoretain""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""motionappointingattorneyadlitem""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""nonsuit""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""persproptaxwarrantnoticeoflevy""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""mineralnoticeorder""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""persproptaxwarrantnoticeofsheriffssale""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""orderappointingattorneyadlitem""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""orderapprovingadlitemfees""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""mineralorder""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""persproporder""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""orderofsale""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""partialdismissal""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""partialnonsuit""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""partialrelease""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""petition""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""intervention""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""releaseofjudgment""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""releaseoflispendens""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""initialdisclosure""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""rule106motionorder""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""statementofevidence""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""takenothingjudgment""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""perspropwarrant""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""writofexecution""
          }
        ]
      }
    },
    ""SuitLetterType"": {
      ""$type"": ""SuitSystem.Core.Web.Models.JSON.MultiSelectRequestModelHavingSelectedValuesWithKey, SuitSystem.Core"",
      ""SelectedValues"": {
        ""$type"": ""System.Collections.Generic.List`1[[SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core]], mscorlib"",
        ""$values"": [
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""demand""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""defaultpayout-suit""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""inquiry-suit""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""inquiry-presuit""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""newlienholder""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""noticeoftrial-courtcosts-noamounts""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""noticeoftrial-courtcosts-withamounts""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""noticeoftrial-notaxamounts""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""noticeoftrial-withtaxamounts""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""payorset""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""defaultpayout-presuit""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""mild""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""mineral-presuit""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""newowner-suit""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""newowner-presuit""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""payorsell""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""persprop-presuit""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""perspropseizure-presuit""
          }
        ]
      }
    },
    ""StatisticReportSystemTypes"": {
      ""$type"": ""System.Collections.Generic.List`1[[SuitSystem.Core.Web.Models.JSON.SelectedValueWithKeyAndSelected, SuitSystem.Core]], mscorlib"",
      ""$values"": [
        {
          ""$type"": ""SuitSystem.Core.Web.Models.JSON.SelectedValueWithKeyAndSelected, SuitSystem.Core"",
          ""Key"": ""bankruptcies"",
          ""Selected"": false
        },
        {
          ""$type"": ""SuitSystem.Core.Web.Models.JSON.SelectedValueWithKeyAndSelected, SuitSystem.Core"",
          ""Key"": ""suits"",
          ""Selected"": true
        },
        {
          ""$type"": ""SuitSystem.Core.Web.Models.JSON.SelectedValueWithKeyAndSelected, SuitSystem.Core"",
          ""Key"": ""massmail"",
          ""Selected"": false
        }
      ]
    },
    ""StatisticReportTypeGranularity"": ""specific"",
    ""BankruptcyStatusType"": {
      ""$type"": ""SuitSystem.Core.Web.Models.JSON.MultiSelectRequestModelHavingSelectedValuesWithKey, SuitSystem.Core"",
      ""SelectedValues"": {
        ""$type"": ""System.Collections.Generic.List`1[[SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core]], mscorlib"",
        ""$values"": [
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Bankruptcy Filed""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Plan Confirmed""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Debtor Discharged""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Bankruptcy Dismissed""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Bankruptcy Closed""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""Bankruptcy Reinstated""
          }
        ]
      }
    },
    ""BankruptcyDocumentType"": {
      ""$type"": ""SuitSystem.Core.Web.Models.JSON.MultiSelectRequestModelHavingSelectedValuesWithKey, SuitSystem.Core"",
      ""SelectedValues"": {
        ""$type"": ""System.Collections.Generic.List`1[[SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core]], mscorlib"",
        ""$values"": [
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""proofofclaim""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""adminexpenseclaim""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""noticeofappearance""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""objectiontoplanchapter11""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""objectiontoplanchapter12and13""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""dropbalanceletter""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""dropbalancewithcheckletter""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""droptaxletter""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""responsetoobjectiontoclaim""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""objectiontouseofcashcollateral""
          }
        ]
      }
    },
    ""LetterTemplate"": {
      ""$type"": ""SuitSystem.Core.Web.Models.JSON.MultiSelectRequestModelHavingSelectedValuesWithKey, SuitSystem.Core"",
      ""SelectedValues"": {
        ""$type"": ""System.Collections.Generic.List`1[[SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core]], mscorlib"",
        ""$values"": [
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""3307clienti""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""3307clientii""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""3311""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""audit""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""defaultpayout""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""deferral""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""final""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""foreclosure""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""halfpayi""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""halfpayispecial""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""halfpayii""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""halfpayiiletterwithnotaxamounts""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""milddetail""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""statement""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""suit""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""noticeoftaxsale""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""taxlien""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""DPHRJJ""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""foreclosurenoticenodollaramounts""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""PYFHZL""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""haf""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""3311special""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""remindernotice""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""salenotice""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""statementii""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""halfpayiispecial""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""updateonly""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""noticeofintenttofilesuit""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""taxofficeaddress""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""correctionletter""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""salenoticeii""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""foreclosurespecial""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""halfpayirollback""
          },
          {
            ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
            ""Key"": ""DSWRPB""
          }
        ]
      }
    },
    ""SuitStatus"": {
      ""$type"": ""SuitSystem.Core.Web.Models.JSON.SelectedValueWithKeyAndSelected, SuitSystem.Core"",
      ""Key"": ""suits-status"",
      ""Selected"": true
    },
    ""SuitSales"": {
      ""$type"": ""SuitSystem.Core.Web.Models.JSON.SelectedValueWithKeyAndSelected, SuitSystem.Core"",
      ""Key"": ""suits-sales"",
      ""Selected"": false
    },
    ""SuitResales"": {
      ""$type"": ""SuitSystem.Core.Web.Models.JSON.SelectedValueWithKeyAndSelected, SuitSystem.Core"",
      ""Key"": ""suits-resales"",
      ""Selected"": false
    },
    ""SuitLetters"": {
      ""$type"": ""SuitSystem.Core.Web.Models.JSON.SelectedValueWithKeyAndSelected, SuitSystem.Core"",
      ""Key"": ""suits-letters"",
      ""Selected"": false
    },
    ""SuitDocuments"": {
      ""$type"": ""SuitSystem.Core.Web.Models.JSON.SelectedValueWithKeyAndSelected, SuitSystem.Core"",
      ""Key"": ""suits-documents"",
      ""Selected"": false
    },
    ""BankruptcyStatus"": {
      ""$type"": ""SuitSystem.Core.Web.Models.JSON.SelectedValueWithKeyAndSelected, SuitSystem.Core"",
      ""Key"": ""bankruptcies-status"",
      ""Selected"": true
    },
    ""BankruptcyDocuments"": {
      ""$type"": ""SuitSystem.Core.Web.Models.JSON.SelectedValueWithKeyAndSelected, SuitSystem.Core"",
      ""Key"": ""bankruptcies-documents"",
      ""Selected"": true
    },
    ""SuitTypes"": {
      ""$type"": ""System.Collections.Generic.List`1[[SuitSystem.Core.Web.Models.JSON.SelectedValueWithKeyAndSelected, SuitSystem.Core]], mscorlib"",
      ""$values"": [
        {
          ""$type"": ""SuitSystem.Core.Web.Models.JSON.SelectedValueWithKeyAndSelected, SuitSystem.Core"",
          ""Key"": ""intervention"",
          ""Selected"": false
        },
        {
          ""$type"": ""SuitSystem.Core.Web.Models.JSON.SelectedValueWithKeyAndSelected, SuitSystem.Core"",
          ""Key"": ""suit"",
          ""Selected"": true
        },
        {
          ""$type"": ""SuitSystem.Core.Web.Models.JSON.SelectedValueWithKeyAndSelected, SuitSystem.Core"",
          ""Key"": ""taxwarrant"",
          ""Selected"": false
        }
      ]
    }
}";
    }
}