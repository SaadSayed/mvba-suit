using System;
using System.Linq;

using FluentAssert;

using FluentBrowserAutomation;

using MediatR;

using NUnit.Framework;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Persistence.NHibernate;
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
	public class LastActionSaleTractTests : BrowserTestBase
	{
        protected override void BeforeFirstTest()
        {
            base.BeforeFirstTest();
            PreserveRavenDb = true;
            EnterprisePropertyAccountData.Populate("BosqueDataload.data");
        }

        protected override void BeforeEachTest()
		{
			base.BeforeEachTest();

            var mediator = IoCUtility.GetInstance<IMediator>();
            var lawOfficers = mediator.GetAllLawOfficers();
            const string countyName = "Bosque";
            var county = mediator.GetAllCounties().First(x => x.Name == countyName);
            if (lawOfficers.All(x => x.County != county))
            {
                var unitOfWorkForWeb = IoCUtility.GetInstance<IUnitOfWork>();
                var lawOfficer = new LawOfficer
                {
                    Name = "Bob Law",
                    LawOfficerType = LawOfficerType.Sheriff,
                    County = county
                };
                var alert = mediator.SaveToSqlServer(lawOfficer);
                alert.IsSuccess().ShouldBeTrue(alert.Text);
                unitOfWorkForWeb.Commit();
            }
        }

        [Test][Retry(2)]
		public void Should_record_last_action_for_tracts_that_are_sale_pending()
		{
			const string causeNumber = "C12345";
			const string dateFiled = "6/1/2012";
			const string saleDate = "06/02/2013";

			Start.OnHomePage().Menu().WorkingSets().CreateNewWorkingSet().UiState(
					x => x.InputWithLabel("Name:").SetTo(Guid.NewGuid().ToString()),
					x => x.InputWithLabel("Working Set Type:").SetTo("Sale"),
					x => x.InputWithLabel("Sale Date:").SetTo(saleDate),
					x => x.InputWithLabel("County:").SetTo("Bosque"))
				.Save_Sale_click_button_with_id_addWorkingSet()
				.Menu().Batches()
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
				.NewPlaintiff().AsMvbaClient().Save().ReturnToCase()
				.NewDefendant().FillMinimalFields().Save().BackToCase()
				.NewTract()
				.CreateFromBatch()
				.Save()
				.BackToCase()
				.Edit().UiState(
					x => x.InputWithLabel("Judgment Type:").SetTo("Judgment"),
					x => x.InputWithLabel("Judgment Date:").SetTo("6/2/2013")
				).Save()
				.AddToActiveWorkingSet()
				.Menu().WorkingSets().EditFirstAsSale()
				.AddTracts().SelectAll()
				.AddTractsToSale()
				.UiState(x=>MessageQueueHelper.WaitForQueueToEmpty(x, new UpdateSuitLastActionAsync.Request(null).Priority));

			var repository = IoCUtility.GetInstance<IRepository>();
			var tracts = repository.GetAll<Tract>();
			var ravenDbRepository = IoCUtility.GetInstance<IRavenDbRepository>();

			foreach (var propertyAccount in tracts.SelectMany(x => x.TractPropertyAccounts))
			{
				if (!(propertyAccount.EnterprisePropertyAccountId is null))
				{
					var enterprisePropertyAccount = ravenDbRepository.Get<EnterprisePropertyAccount>(propertyAccount.EnterprisePropertyAccountId);
                    // ReSharper disable once PossibleNullReferenceException
                    enterprisePropertyAccount.History.Any(x => x.Description?.Contains($"Tract {propertyAccount.AccountNumber} added to sale Bosque {saleDate}") ?? false).ShouldBeTrue();
				}
			}
		}
	}
}