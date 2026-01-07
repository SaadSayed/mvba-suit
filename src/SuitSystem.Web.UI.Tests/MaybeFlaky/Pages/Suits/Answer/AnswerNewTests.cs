using System.Linq;

using FluentAssert;

using FluentBrowserAutomation;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.Query;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Persistence.NHibernate;
using SuitSystem.Web.UI.Tests.UITestSetUp;
using SuitSystem.Web.UI.Tests.Wrappers;
using SuitSystem.Web.UI.Tests.Wrappers.Extensions;

namespace SuitSystem.Web.UI.Tests.MaybeFlaky.Pages.Suits.Answer
{
	[UsedImplicitly]
	public class AnswerNewTests
	{
		[TestFixture]
		public class When_an_attorney_is_selected_from_impact_search_results : BrowserTestBase
		{
			[Test][Retry(2)]
			public void Should_populate_the_attorney_fields()
            {
                var unitOfWork = IoCUtility.GetInstance<IUnitOfWork>();
                var repository = IoCUtility.With(unitOfWork).GetInstance<IRepository>();
                const string countyName = "Anderson";

				var county = repository.TryGet(new GetObjectByKey<County>(countyName));
				if (!(county is null))
				{
					county.EFilingEnabled = true;
					county.EFilingLinkEnabled = true;
					repository.Save(county);
                    unitOfWork.Commit();
                }

				Start
					.WithANewSuit_click_Create_Case()
					.FillMinimalFieldsWithCounty(countyName)
					.Save()
					.ReturnToCaseDetail()
					.NewDefendant()
					.FillMinimalFields()
					.Save()
					.ReturnToCase()
					.AddAnswer()
					.UiState("populate address",
						x => x.WaitUntil(y =>
						{
							y.InputWithLabel("Answer Type:").SetTo("Disclaimer");
							return x.InputWithId("answerDefendantIds_0").IsVisible().IsTrue;
						}, errorMessage: "choose Disclaimer, wait for defendants to show"),
						x => x.InputWithLabel("Name:").SetTo("John Smith"),
						x => x.InputWithLabel("Bar Number:").SetTo("12312312"),
						x => x.InputWithLabel("Firm Name:").SetTo("John Smith LLC"),
						x => x.InputWithLabel("Care of:").SetTo("Mary"),
						x => x.InputWithLabel("Street:").SetTo("700 Jeffrey Way"),
						x => x.InputWithLabel("Zip:").SetTo("78665").Tab(),
						x => x.InputWithLabel("State:").SetTo("Texas").Tab(),
						x => x.InputWithLabel("Phone:").SetTo(" 5125551212"),
						x => x.InputWithId("attorney_phone_extension").SetTo("1231"),
						x => x.InputWithLabel("Fax:").SetTo(" 5125552121"),
						x => x.InputWithId("attorney_fax_extension").SetTo("3212"),
						x => x.InputWithLabel("Email:").SetTo("js@johnsmithllc.com")
					)
					.select_a_defendant()
					.Save()
					.AddNew()
					.UiState("set answer type and name",
						x => x.WaitUntil(y =>
						{
							y.InputWithLabel("Answer Type:").SetTo("Disclaimer");
							return x.InputWithId("answerDefendantIds_0").IsVisible().IsTrue;
						}, errorMessage: "choose Disclaimer again, wait for defendants to show"),
						x => x.InputWithLabel("Name:").SetTo("John Smith")
					)
					.SearchImpact()
					.UiState("pick first search result",
						x => x.RadioOptionWithId("attorney_0").SelectIt())
					.Add_and_return_to_New_Answer_page()
					.UiState("verify attorney info is populated from search result",
						x => x.WaitUntil(y => y.InputWithLabel("Name:").HasTextValue("John Smith"), errorMessage: "wait for name field to be populated"),
						x => x.InputWithLabel("Name:").ShouldBeEqualTo("John Smith"),
						x => x.InputWithLabel("Bar Number:").ShouldBeEqualTo("12312312"),
						x => x.InputWithLabel("Firm Name:").ShouldBeEqualTo("John Smith LLC"),
						x => x.InputWithLabel("Care of:").ShouldBeEqualTo("Mary"),
						x => x.InputWithLabel("Street:").ShouldBeEqualTo("700 Jeffrey Way"),
						x => x.InputWithLabel("City:").ShouldBeEqualTo("Round Rock"),
						x => x.InputWithLabel("State:").SelectedOptionShouldBeEqualTo("Texas"),
						x => x.InputWithLabel("Zip:").ShouldBeEqualTo("78665"),
						x => x.InputWithLabel("Phone:").ShouldBeEqualTo("(512) 555-1212"),
						x => x.InputWithId("attorney_phone_extension").ShouldBeEqualTo("1231"),
						x => x.InputWithLabel("Fax:").ShouldBeEqualTo("(512) 555-2121"),
						x => x.InputWithId("attorney_fax_extension").ShouldBeEqualTo("3212"),
						x => x.InputWithLabel("Email:").ShouldBeEqualTo("js@johnsmithllc.com"),
						x => x.HiddenWithId("id").Element.GetAttribute("data-value").ShouldBeEqualTo("")
					)
					.select_a_defendant()
					.Save();
			}
		}

		[TestFixture]
		public class When_an_attorney_is_selected_from_eFileTexas_search_results : BaseBrowserTestWithCanChangeLookupDataPermission
		{
			private const string CountyName = "Bastrop";

			[Test][Retry(2)]
			public void Should_be_able_to_clear_the__eFiling_Service_Contact__field()
			{
				SuitPlaintiffEditPageWrapper.CreateCachedAttorneyServiceResult(new ServiceContact { FirstName = "John", LastName = "Arnold", ServiceContactID = "x" });

                var unitOfWork = IoCUtility.GetInstance<IUnitOfWork>();
                var repository = IoCUtility.With(unitOfWork).GetInstance<IRepository>();
                var county = repository.TryGet(new GetObjectByKey<County>(CountyName));
				if (!(county is null))
				{
					county.EFilingEnabled = true;
					county.EFilingLinkEnabled = true;
					repository.Save(county);
                    unitOfWork.Commit();
                }

				var wrapper = Start
					.WithANewSuit_click_Create_Case()
					.FillMinimalFieldsWithCounty(CountyName)
					.Save()
					.ReturnToCaseDetail()
					.NewDefendant()
					.FillMinimalFields()
					.Save()
					.ReturnToCase()
					.AddAnswer()
					.UiState("populate address verify accumail",
						x => x.WaitUntil(y =>
						{
							y.InputWithLabel("Answer Type:").SetTo("Disclaimer");
							return x.InputWithId("answerDefendantIds_0").IsVisible().IsTrue;
						}, errorMessage: "choose Disclaimer, wait for defendants to show"),
						x => x.InputWithLabel("Name:").SetTo("John Arnold")
					)
					.select_a_defendant()
					.Save()
					.SearchServiceContacts()
					.UiState("pick first search result",
						x => x.RadioOptionWithId("serviceContactSearchResultId_0").SelectIt())
					.Add_and_return_to_New_Answer_page()
					.UiState("verify attorney info is populated from search result",
						x => x.WaitUntil(y => !y.TextBoxWithLabel("eFiling Service Contact:").HasTextValue(""), errorMessage: "wait for name field to be populated"),
						x => x.TextBoxWithLabel("eFiling Service Contact:").ShouldNotHaveTextValue(""),
						x => x.HiddenWithId("id").Text().ShouldNotBeEqualTo("0")
					)
					.Save();

				var answers = repository.GetAll<Core.Domain.Answer>().ToList();
				answers.Any().ShouldBeTrue();
				var answer = answers.First();
				var attorney = answer.Attorney;
                // ReSharper disable once PossibleNullReferenceException
                string.IsNullOrEmpty(attorney.EFileTexasServiceContactEmail).ShouldBeFalse();
				string.IsNullOrEmpty(attorney.EFileTexasServiceContactGuid).ShouldBeFalse();
				attorney.EFileTexasServiceContactLastUpdated.ShouldNotBeNull();

				var url = "";

				wrapper
					.ClearServiceContact()
					.UiState(
						x => x.TextBoxWithLabel("eFiling Service Contact:").ShouldBeEqualTo("")
					)
					.Save()
					.UiState(x => url = x.Browser.Url)
					.ReturnToCase()
					.UiState(x => x.GoToUrl(url))
					.UiState(
						x => x.TextBoxWithLabel("eFiling Service Contact:").ShouldBeEqualTo("")
					);
			}

			[Test][Retry(2)]
			public void Should_populate_the_attorney_fields_including_GUID()
			{
				SuitPlaintiffEditPageWrapper.CreateCachedAttorneyServiceResult(new ServiceContact { FirstName = "John", LastName = "Arnold", Email = "john.arnold@mvbalaw.com", ServiceContactID = "x" });

                var unitOfWork = IoCUtility.GetInstance<IUnitOfWork>();
                var repository = IoCUtility.With(unitOfWork).GetInstance<IRepository>();
                var county = repository.TryGet(new GetObjectByKey<County>(CountyName));
				if (!(county is null))
				{
					county.EFilingEnabled = true;
					county.EFilingLinkEnabled = true;
					repository.Save(county);
                    unitOfWork.Commit();
                }

				Start
					.WithANewSuit_click_Create_Case()
					.FillMinimalFieldsWithCounty(CountyName)
					.Save()
					.ReturnToCaseDetail()
					.NewDefendant()
					.FillMinimalFields()
					.Save()
					.ReturnToCase()
					.AddAnswer()
					.UiState("populate address verify accumail",
						x => x.WaitUntil(y =>
						{
							y.InputWithLabel("Answer Type:").SetTo("Disclaimer");
							return x.InputWithId("answerDefendantIds_0").IsVisible().IsTrue;
						}, errorMessage: "choose Disclaimer, wait for defendants to show"),
						x => x.InputWithLabel("Name:").SetTo("John Arnold")
					)
					.select_a_defendant()
					.Save()
					.SearchServiceContacts()
					.UiState("pick first search result",
						x => x.RadioOptionWithId("serviceContactSearchResultId_0").SelectIt())
					.Add_and_return_to_New_Answer_page()
					.UiState("verify attorney info is populated from search result",
						x => x.WaitUntil(y => y.TextBoxWithId("eFileTexasServiceContactEmail").Text() != "", errorMessage: "wait for selected service contact data to populate"),
						x => x.WaitUntil(y => !y.InputWithLabel("Name:").HasTextValue(""), errorMessage: "wait for name field to be populated"),
						x => x.TextBoxWithId("eFileTexasServiceContactEmail").Text().ShouldNotBeEqualTo(""),
						x => x.TextBoxWithLabel("eFiling Service Contact:").ShouldNotHaveTextValue(""),
						x => x.HiddenWithId("id").Text().ShouldNotBeEqualTo("0")
					)
					.Save();
			}
		}
	}
}