using FluentAssert;

using MediatR;

using NUnit.Framework;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Utilities.Json;
using SuitSystem.Core.Web.Actions.Reference;
using SuitSystem.Web.Tests.Subcutaneous;

namespace SuitSystem.Tests.Slow.Subcutaneous.Reference.Suit.Subjurisdictions
{
    public class When_asked_to_Create : SubcutaneousIntegrationTestBase
    {
        [Test][Retry(2)]
        public void Given_Subjurisdiction_without_Entity_from_log_file__should_get_valid_Key()
        {
            var request = JsonReaderWriter.DeserializeFromJsonString<CreateSubjurisdictionAngular.Request>(SubjurisdictionWithoutEntityJsonFromLog);
            var jurisdiction = TestObjects.GetOrCreateJurisdiction();
            request.JurisdictionId = jurisdiction.Id.ToString();
            var result = IoCUtility.GetInstance<IMediator>().Send(request).Result; // implicit
            var subjurisdictionModel = result.Item;
            subjurisdictionModel.ShouldNotBeNull();
            // ReSharper disable once PossibleNullReferenceException
            subjurisdictionModel.Id.ShouldNotBeEqualTo(0);
            subjurisdictionModel.Key.ShouldBeEqualTo(jurisdiction.Key + "_" + subjurisdictionModel.SubjurisdictionCode);
        }

        private const string SubjurisdictionWithoutEntityJsonFromLog = @"{
    ""$type"": ""SuitSystem.Core.Web.Actions.Reference.CreateSubjurisdiction+Request, SuitSystem.Core"",
    ""ContractSortName"": ""County Road"",
    ""SubjurisdictionCode"": ""RD"",
    ""IsSelectForProcessing"": true,
    ""ContractLongName"": ""County Road"",
    ""ContractShortName"": ""RD"",
    ""IsClient"": true,
    ""SuitName"": ""The County of Bandera, Texas"",
    ""SelfCollect"": false,
    ""JurisdictionId"": ""220909689"",
    ""AttorneyFeeRate"": ""0.15"",
    ""IsReport"": true,
    ""Fee3311Rate"": ""0"",
    ""Fee3311Enabled"": false,
    ""PenaltyAndInterestRate"": {
      ""$type"": ""SuitSystem.Core.Web.Models.JSON.DropDownListRequestModelHavingSelectedValueWithKey, SuitSystem.Core"",
      ""SelectedValue"": {
        ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
        ""Key"": ""R""
      }
    },
    ""Entity"": {
      ""$type"": ""SuitSystem.Core.Web.Models.JSON.DropDownListRequestModelHavingSelectedValueWithId, SuitSystem.Core"",
      ""SelectedValue"": {
        ""$type"": ""SuitSystem.Core.Models.SelectedValueWithId, SuitSystem.Core"",
        ""Id"": 0
      }
    },
    ""ContractStatus"": {
      ""$type"": ""SuitSystem.Core.Web.Models.JSON.DropDownListRequestModelHavingSelectedValueWithKey, SuitSystem.Core"",
      ""SelectedValue"": {
        ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
        ""Key"": ""active""
      }
    },
    ""CollectionFees"": null,
    ""SubjurisdictionDataloadComment"": null,
    ""SubjurisdictionType"": {
      ""$type"": ""SuitSystem.Core.Web.Models.JSON.DropDownListRequestModelHavingSelectedValueWithKey, SuitSystem.Core"",
      ""SelectedValue"": {
        ""$type"": ""SuitSystem.Core.Models.SelectedValueWithKey, SuitSystem.Core"",
        ""Key"": ""Road District""
      }
    },
    ""BankruptcyCollectionFeeRate"": ""0""
  }";
    }
}
