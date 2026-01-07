using System.Linq;

using FluentAssert;

using FluentBrowserAutomation;

using NUnit.Framework;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.EnterpriseData;
using SuitSystem.Core.Service.LastActions;
using SuitSystem.Core.Web.Actions;
using SuitSystem.Web.UI.Tests.Pages.Accounts;
using SuitSystem.Web.UI.Tests.UITestSetUp;
using SuitSystem.Web.UI.Tests.Wrappers;
using SuitSystem.Web.UI.Tests.Wrappers.Extensions;

namespace SuitSystem.Web.UI.Tests.Pages.LastAction
{
	[TestFixture]
	public class LastActionTractTests : BrowserTestBase
	{
        protected override void BeforeEachTest()
        {
            base.BeforeEachTest();
            // PreserveRavenDb = true;  -- can't do this as it breaks Should_record_last_action_for_tracts_created_from_enterprise_property_account
            EnterprisePropertyAccountData.Populate("BosqueDataload.data");
		}

		[Test][Retry(2)]
		public void Should_record_last_action_for_tracts_created_from_enterprise_property_account()
		{
			Start
				.OnHomePage().Menu().Batches()
				.AddNewBatch()
				.AddFromEnterpriseSearch()
				.AddPropertyAccountToBatch("Bosque County", AddToBatchAngular.AccountWasAddedToYourBatchMessage, "Richard")
				.Menu() // there are 2 dialogs with 'Add' Button on this page, so go to a diff page
				.WorkingSets()
				.Menu() // now we can click to 'Add' a new suit
				.NewSuitCase()
				.AddSuit_click_Create_Case()
				.FillMinimalFieldsWithCounty("Bosque")
				.Save()
				.ReturnToCaseDetail()
				.NewTract()
				.CreateFromBatch()
				.Save()
				.UiState(MessageQueueHelper.WaitForQueueToEmpty);

			var repository = IoCUtility.GetInstance<IRepository>();
			var tracts = repository.GetAll<Tract>();
			var ravenDbRepository = IoCUtility.GetInstance<IRavenDbRepository>();

			foreach (var propertyAccount in tracts.SelectMany(x => x.TractPropertyAccounts))
			{
				if (!(propertyAccount.EnterprisePropertyAccountId is null))
				{
					var enterprisePropertyAccount = ravenDbRepository.Get<EnterprisePropertyAccount>(propertyAccount.EnterprisePropertyAccountId);
                    // ReSharper disable once PossibleNullReferenceException
                    enterprisePropertyAccount.History.All(x => x.Description?.Contains($"Tract {propertyAccount.Tract.Case.GetCaseNumber()} added to Case {propertyAccount.AccountNumber}")??false).ShouldBeTrue();
				}
			}
		}

		[Test][Retry(2)]
		public void Should_record_last_action_for_suit_filed_tracts_in_enterprise_property_account()
		{
			const string causeNumber = "C12345";
			const string dateFiled = "6/1/2018";

			Start
				.OnHomePage().Menu().Batches()
				.AddNewBatch()
				.AddFromEnterpriseSearch()
				.AddPropertyAccountToBatch("Bosque County", AddToBatchAngular.AccountWasAddedToYourBatchMessage, "John")
				.Menu() // there are 2 dialogs with 'Add' Button on this page, so go to a diff page
				.WorkingSets()
				.Menu() // now we can click to 'Add' a new suit
				.NewSuitCase()
				.AddSuit_click_Create_Case()
				.FillMinimalFieldsWithCounty("Bosque")
				.Save()
				.UiState(
					x => x.InputWithLabel("Cause Number:").SetTo(causeNumber),
					x => x.InputWithLabel("Date Filed:").SetTo(dateFiled),
					x => x.InputWithLabel("Court Number:").SelectAnyOptionExcept("Select")
				)
				.Save()
				.NewTract()
				.CreateFromBatch()
				.Save()
				.UiState(x=>MessageQueueHelper.WaitForQueueToEmpty(x,new UpdateSuitLastActionAsync.Request(null).Priority));

			var repository = IoCUtility.GetInstance<IRepository>();
			var tracts = repository.GetAll<Tract>();
			var ravenDbRepository = IoCUtility.GetInstance<IRavenDbRepository>();

			foreach (var propertyAccount in tracts.SelectMany(x => x.TractPropertyAccounts))
			{
				if (!(propertyAccount.EnterprisePropertyAccountId is null))
				{
					var enterprisePropertyAccount = ravenDbRepository.Get<EnterprisePropertyAccount>(propertyAccount.EnterprisePropertyAccountId);
                    // ReSharper disable once PossibleNullReferenceException
                    enterprisePropertyAccount.GetSuitCauseNumber().ShouldBeEqualTo(causeNumber);
                    var historyDescriptions = enterprisePropertyAccount.History.Select(x => x.Description ?? "").ToList();
                    var expected = $"added to Case {causeNumber} (Suit Filed on {dateFiled})";
                    var matches = historyDescriptions.Any(x => x.Contains(expected));
                    matches.ShouldBeTrue();
				}
			}
		}

		[Test][Retry(2)]
		public void Should_record_last_action_for_dismissed_tract_in_enterprise_property_account()
		{
			Start
				.OnHomePage().Menu().Batches()
				.AddNewBatch()
				.AddFromEnterpriseSearch()
				.AddPropertyAccountToBatch("Bosque County", AddToBatchAngular.AccountWasAddedToYourBatchMessage, "John")
				.Menu() // there are 2 dialogs with 'Add' Button on this page, so go to a diff page
				.WorkingSets()
				.Menu() // now we can click to 'Add' a new suit
				.NewSuitCase()
				.AddSuit_click_Create_Case()
				.FillMinimalFieldsWithCounty("Bosque")
				.Save()
                .ReturnToCaseDetail()
				.NewTract()
				.CreateFromBatch()
				.Save()
				.Deactivate()
                .UiState(x => MessageQueueHelper.WaitForQueueToEmpty(x, new UpdateSuitLastActionAsync.Request(null).Priority)); ;

			var repository = IoCUtility.GetInstance<IRepository>();
			var tracts = repository.GetAll<Tract>();
			var ravenDbRepository = IoCUtility.GetInstance<IRavenDbRepository>();

			foreach (var propertyAccount in tracts.SelectMany(x => x.TractPropertyAccounts))
			{
				if (!(propertyAccount.EnterprisePropertyAccountId is null))
				{
					var enterprisePropertyAccount = ravenDbRepository.Get<EnterprisePropertyAccount>(propertyAccount.EnterprisePropertyAccountId);
                    // ReSharper disable once PossibleNullReferenceException
                    enterprisePropertyAccount.GetSuitCauseNumber().ShouldBeEqualTo(null);
					enterprisePropertyAccount.GetJudgmentDate().ShouldBeEqualTo(null);
                    var descriptions = enterprisePropertyAccount.History.Select(x => x.Description ?? "").ToList();
                    var expected = $"Tract {propertyAccount.AccountNumber} deactivated in Case {propertyAccount.Tract.Case.GetCaseNumber()}";
                    var matches = descriptions.Any(x => x.Contains(expected));
                    matches.ShouldBeTrue();
				}
			}
		}

		[Test][Retry(2)]
		public void Should_record_last_action_for_judgment_taken_tracts_in_enterprise_property_account()
		{
			const string causeNumber = "C12345";
			const string dateFiled = "6/1/2018";
			const string judgmentDate = "6/2/2018";

			Start
				.OnHomePage().Menu().Batches()
				.AddNewBatch()
				.AddFromEnterpriseSearch()
				.AddPropertyAccountToBatch("Bosque County", AddToBatchAngular.AccountWasAddedToYourBatchMessage, "John")
				.Menu() // there are 2 dialogs with 'Add' Button on this page, so go to a diff page
				.WorkingSets()
				.Menu() // now we can click to 'Add' a new suit
				.NewSuitCase()
				.AddSuit_click_Create_Case()
				.FillMinimalFieldsWithCounty("Bosque")
				.Save()
				.UiState(
					x => x.InputWithLabel("Cause Number:").SetTo(causeNumber),
					x => x.InputWithLabel("Date Filed:").SetTo(dateFiled),
					x => x.InputWithLabel("Court Number:").SelectAnyOptionExcept("Select")
				)
				.Save()
				.NewTract()
				.CreateFromBatch()
				.Save()
				.BackToCase()
				.Edit()
				.UiState(
					x => x.InputWithLabel("Judgment Type:").SetTo(JudgmentType.Judgment.Description),
					x => x.InputWithLabel("Judgment Date:").SetTo(judgmentDate)
				)
				.Save()
                .UiState(x => MessageQueueHelper.WaitForQueueToEmpty(x, new UpdateSuitLastActionAsync.Request(null).Priority));

            var repository = IoCUtility.GetInstance<IRepository>();
			var tracts = repository.GetAll<Tract>();
			var ravenDbRepository = IoCUtility.GetInstance<IRavenDbRepository>();

			foreach (var propertyAccount in tracts.SelectMany(x => x.TractPropertyAccounts))
			{
				if (!(propertyAccount.EnterprisePropertyAccountId is null))
				{
					var enterprisePropertyAccount = ravenDbRepository.Get<EnterprisePropertyAccount>(propertyAccount.EnterprisePropertyAccountId);
                    // ReSharper disable once PossibleNullReferenceException
                    enterprisePropertyAccount.GetSuitCauseNumber().ShouldBeEqualTo(causeNumber);
					enterprisePropertyAccount.GetJudgmentDate().DisplayAs_9_23_1976().ShouldBeEqualTo(judgmentDate);
                    var descriptions = enterprisePropertyAccount.History.Select(x => x.Description ?? "").ToList();
                    var expected = $"Judgment Taken on {judgmentDate} ({causeNumber})";
                    var matches = descriptions.Any(x => x.Contains(expected));
                    matches.ShouldBeTrue();
				}
			}
		}
	}
}