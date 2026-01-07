using System.Linq;

using FluentAssert;

using FluentBrowserAutomation;

using NUnit.Framework;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Domain;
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
	public class LastActionBankruptcyTractTests : BaseBrowserTestWithCanChangeBankruptciesPermission
	{
        protected override void BeforeFirstTest()
        {
            base.BeforeFirstTest();
            PreserveRavenDb = true;
			EnterprisePropertyAccountData.Populate("BosqueDataload.data");
		}

		[Test][Retry(2)]
		public void Should_record_last_action_for_tracts_created_from_enterprise_property_account()
		{
			const string dateFiled = "8/2/2010";

			Start
				.OnHomePage().Menu().Batches()
				.AddNewBatch()
				.AddFromEnterpriseSearch()
				.AddPropertyAccountToBatch("Bosque County", AddToBatchAngular.AccountWasAddedToYourBatchMessage, "John")
				.Menu() // there are 2 dialogs with 'Add' Button on this page, so go to a diff page
				.WorkingSets()
				.Menu() // now we can click to 'Add' a new suit
				.Bankruptcy().AddNewBankruptcyCase()
				.FillPacerData()
				.UiState(x => x.InputWithLabel("Date Filed:").SetTo(dateFiled))
				.SaveWithPacerData()
				.ReturnToBankruptcyCaseDetails()
				.NewTract()
				.CreateFromBatch()
				.Save()
				.UiState(x => MessageQueueHelper.WaitForQueueToEmpty(x, new UpdateBankruptcyLastActionAsync.Request(null).Priority));

			var repository = IoCUtility.GetInstance<IRepository>();
			var tracts = repository.GetAll<BankruptcyTract>();
			var ravenDbRepository = IoCUtility.GetInstance<IRavenDbRepository>();

			foreach (var propertyAccount in tracts.SelectMany(x => x.BankruptcyPropertyAccounts))
			{
				if (!(propertyAccount.EnterprisePropertyAccountId is null))
				{
					var enterprisePropertyAccount = ravenDbRepository.Get<EnterprisePropertyAccount>(propertyAccount.EnterprisePropertyAccountId);
                    // ReSharper disable once PossibleNullReferenceException
                    enterprisePropertyAccount.GetBankruptcyCaseNumber().ShouldBeEqualTo(propertyAccount.BankruptcyTract.BankruptcyCase.CaseNumber);
					enterprisePropertyAccount.History.Any(x => x.Description?.Contains($"Tract {propertyAccount.AccountNumber} added to Bankruptcy Case {propertyAccount.BankruptcyTract.BankruptcyCase.CaseNumber} (Bankruptcy Pending). Filed on {dateFiled}") ?? false).ShouldBeTrue();
				}
			}
		}
	}
}