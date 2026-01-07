using System;
using System.Collections.Generic;
using System.Linq;

using FluentAssert;

using JetBrains.Annotations;

using MediatR;

using NUnit.Framework;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Common.Messaging.Enterprise.Messages;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.DropDownLists;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.Converters.DropDownLists;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Controllers.Actions.Suit;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Processes;

namespace SuitSystem.Tests.Slow.Subcutaneous.LastActions
{
    [UsedImplicitly]
    public class SaleEventsUpdateHandlerTests
    {
        [TestFixture]
        public class When_a_tract_is_added_to_sale : SubcutaneousIntegrationTestWithRepositoryAndFileSystemResetBeforeEachTest
        {
            [Test][Retry(2)]
            public void Should_create_tract_added_to_sale_event_and_generate_last_actions()
            {
	            WorkingSetListItemModel activeWorkingSet = null;
                SuitCaseTractModel3 tract = null;
	            var county =TestObjects.AnyCounty;
	            var court =TestObjects.AnyCourt;
				var caseWrapper = Web.Tests.Subcutaneous.Wrappers.Subcutaneous
                    .NewSaleWorkingSet()
                    .GetModel(m => activeWorkingSet = m)
                    .NewSuit()
					.Set(x => x.County.SelectedValue = GetCountiesDropDownList.GetItem(county))
					.Set(x => x.CourtNumber.SelectedValue = CourtNumbersDropDownList.GetItem(court))
					.Set(x => x.FileDate = new DateTime(2011, 11, 8))
                    .Set(x => x.CauseNumber = "C1234")
                    .Save()
                    .ReturnToCase()
                    .NewTract()
                    .Save()
                    .GetModel(x => tract = x)
                    .NewPropertyAccount()
                    .Save()
                    .ReturnToCase();

                caseWrapper
                    .Edit()
                    .Set(x => x.JudgmentDate = new DateTime(2011, 11, 8))
                    .Update()
                    .ReturnToCase()
                    .SetWorkingSetToAddCaseTo(activeWorkingSet.Id)
                    .AddToWorkingSet()
                    .GotoMyWorkingSets()
                    .EditWorkingSet_ExpectSale(activeWorkingSet)
                    .GoToAddTracts()
                    .SelectTract(tract.Id)
                    .AddTractsToSale();

                var sale = IoCUtility.GetInstance<IMediator>().GetAllSales().Single();
                sale.SaleHistory.Count.ShouldBeEqualTo(2);
                var historyItem = sale.SaleHistory.Last();
                historyItem.Event.ShouldBeEqualTo(SaleEventType.TractAdded);

                var @case = Web.Tests.Subcutaneous.Wrappers.Subcutaneous.Repository.GetAll<Case>().Single();
                @case.CaseHistory.ShouldOnlyContain(
                    SuitCaseEventType.CaseCreated,
                    SuitCaseEventType.TractAddedToCase,
                    SuitCaseEventType.TractPropertyAccountAddedToCase,
                    SuitCaseEventType.CauseNumberAdded,
                    SuitCaseEventType.SuitFiled,
                    SuitCaseEventType.TractAddedToSale,
                    SuitCaseEventType.JudgmentTaken
                );
                @case.CaseHistory.Last().Event.ShouldBeEqualTo(SuitCaseEventType.TractAddedToSale);

                var expectedLastActions = sale.Tracts.Select(x => x.Tract).SelectMany(y => y.TractPropertyAccounts).Select(y => new LastAction
                {
                    Event = $"Tract {y.Tract.AccountNumber} added to sale {sale.SearchName}",
                    EventDate = historyItem.EventDate,
                    CreateDate = historyItem.CreateDate,
					AccountNumber = y.AccountNumber,
					JurisdictionKey = y.Jurisdiction.Key,
					CauseNumber = y.GetLastActionCauseNumber(),
                    JudgmentDate = y.GetLastActionJudgmentDate(),
                    JudgmentFromYear = y.JudgmentFromYear(),
                    JudgmentToYear = y.JudgmentToYear()
                });

                ITestFileSystemExtensions.VerifyLastActionMessages(expectedLastActions);
            }
        }

        [TestFixture]
        public class When_a_tract_without_enterprise_id_is_added_to_sale : SubcutaneousIntegrationTestWithRepositoryAndFileSystemResetBeforeEachTest
        {
            [Test][Retry(2)]
            public void Should_create_tract_added_to_sale_event_and_generate_last_actions()
            {
	            WorkingSetListItemModel activeWorkingSet = null;
                SuitCaseTractModel3 tract = null;
	            var county =TestObjects.AnyCounty;
	            var court =TestObjects.AnyCourt;
				var caseWrapper = Web.Tests.Subcutaneous.Wrappers.Subcutaneous
                    .NewSaleWorkingSet()
                    .GetModel(m => activeWorkingSet = m)
                    .NewSuit()
					.Set(x => x.County.SelectedValue = GetCountiesDropDownList.GetItem(county))
	                .Set(x => x.CourtNumber.SelectedValue = CourtNumbersDropDownList.GetItem(court))
					.Set(x => x.FileDate = new DateTime(2011, 11, 8))
                    .Set(x => x.CauseNumber = "C1234")
                    .Save()
                    .ReturnToCase()
                    .NewTract()
                    .Save()
                    .GetModel(x => tract = x)
                    .NewPropertyAccount()
                    .Save()
                    .ReturnToCase();

                caseWrapper
                    .Edit()
                    .Set(x => x.JudgmentDate = new DateTime(2011, 11, 8))
                    .Update()
                    .ReturnToCase()
                    .SetWorkingSetToAddCaseTo(activeWorkingSet.Id)
                    .AddToWorkingSet()
                    .GotoMyWorkingSets()
                    .EditWorkingSet_ExpectSale(activeWorkingSet)
                    .GoToAddTracts()
                    .SelectTract(tract.Id)
                    .AddTractsToSale();

                var sale = IoCUtility.GetInstance<IMediator>().GetAllSales().Single();
                sale.SaleHistory.Count.ShouldBeEqualTo(2);
                var historyItem = sale.SaleHistory.Last();
                historyItem.Event.ShouldBeEqualTo(SaleEventType.TractAdded);

                var @case = Web.Tests.Subcutaneous.Wrappers.Subcutaneous.Repository.GetAll<Case>().Single();
                @case.CaseHistory.ShouldOnlyContain(
                    SuitCaseEventType.CaseCreated,
                    SuitCaseEventType.TractAddedToCase,
                    SuitCaseEventType.TractPropertyAccountAddedToCase,
                    SuitCaseEventType.CauseNumberAdded,
                    SuitCaseEventType.SuitFiled,
                    SuitCaseEventType.JudgmentTaken,
                    SuitCaseEventType.TractAddedToSale
                );

                @case.CaseHistory.Last().Event.ShouldBeEqualTo(SuitCaseEventType.TractAddedToSale);

                ITestFileSystemExtensions.VerifyLastActionMessages(new List<LastAction>());
            }
        }

        [TestFixture]
        public class When_a_tract_is_bid_in_trust_in_a_sale : SubcutaneousIntegrationTestWithRepositoryAndFileSystemResetBeforeEachTest
        {
            [Test][Retry(2)]
            public void Should_create_tract_bid_in_trust_event_and_generate_last_actions()
            {
	            WorkingSetListItemModel activeWorkingSet = null;
                SuitCaseTractModel3 tract = null;
	            var county =TestObjects.AnyCounty;
	            var court =TestObjects.AnyCourt;
				var caseWrapper = Web.Tests.Subcutaneous.Wrappers.Subcutaneous
                    .NewSaleWorkingSet()
                    .GetModel(m => activeWorkingSet = m)
                    .NewSuit()
					.Set(x => x.County.SelectedValue = GetCountiesDropDownList.GetItem(county))
					.Set(x => x.CourtNumber.SelectedValue = CourtNumbersDropDownList.GetItem(court))
					.Set(x => x.FileDate = new DateTime(2011, 11, 8))
                    .Set(x => x.CauseNumber = "C1234")
                    .Save()
                    .ReturnToCase()
                    .NewTract()
                    .Save()
                    .GetModel(x => tract = x)
                    .NewPropertyAccount()
                    .Save()
                    .ReturnToCase();

                caseWrapper
                    .Edit()
                    .Set(x => x.JudgmentDate = new DateTime(2011, 11, 8))
                    .Update()
                    .ReturnToCase()
                    .SetWorkingSetToAddCaseTo(activeWorkingSet.Id)
                    .AddToWorkingSet()
                    .GotoMyWorkingSets()
                    .EditWorkingSet_ExpectSale(activeWorkingSet)
                    .GoToAddTracts()
                    .SelectTract(tract.Id)
                    .AddTractsToSale()
                    .GotoEditTract(tract.Id)
                    .Set(x => x.MinimumBid = 50)
                    .Set(x => x.Status.SelectedValue = GetTractSaleStatusesDropDownList.GetItem(TractSaleStatus.BidInTrust))
                    .Set(x => x.PurchasePrice = 50)
                    .Set(x => x.Trustee = "TrusteeName")
                    .Update();

                var sale = IoCUtility.GetInstance<IMediator>().GetAllSales().Single();
                sale.SaleHistory.Count.ShouldBeEqualTo(3);
                var historyItem = sale.SaleHistory.Last();
                historyItem.Event.ShouldBeEqualTo(SaleEventType.TractBidInTrust);

                var @case = Web.Tests.Subcutaneous.Wrappers.Subcutaneous.Repository.GetAll<Case>().Single();
                @case.CaseHistory.ShouldOnlyContain(
                    SuitCaseEventType.CaseCreated,
                    SuitCaseEventType.TractAddedToCase,
                    SuitCaseEventType.TractPropertyAccountAddedToCase,
                    SuitCaseEventType.CauseNumberAdded,
                    SuitCaseEventType.SuitFiled,
                    SuitCaseEventType.JudgmentTaken,
                    SuitCaseEventType.TractAddedToSale,
                    SuitCaseEventType.TractBidInTrustInSale
                );
                @case.CaseHistory.Last().Event.ShouldBeEqualTo(SuitCaseEventType.TractBidInTrustInSale);

                var expectedLastActions = sale.Tracts.Select(x => x.Tract).SelectMany(y => y.TractPropertyAccounts).Select(y => new LastAction
                {
                    Event = $"Tract {y.Tract.AccountNumber} is Bid in Trust in sale {sale.SearchName}",
                    EventDate = historyItem.EventDate,
                    CreateDate = historyItem.CreateDate,
					AccountNumber = y.AccountNumber,
					JurisdictionKey = y.Jurisdiction.Key,
					CauseNumber = y.GetLastActionCauseNumber(),
                    JudgmentDate = y.GetLastActionJudgmentDate(),
                    JudgmentFromYear = y.JudgmentFromYear(),
                    JudgmentToYear = y.JudgmentToYear()
                });

                ITestFileSystemExtensions.VerifyLastActionMessages(expectedLastActions);
            }
        }

        [TestFixture]
        public class When_a_tract_is_changed_from_bid_in_trust_to_sale_pending_in_a_sale : SubcutaneousIntegrationTestWithRepositoryAndFileSystemResetBeforeEachTest
        {
            [Test][Retry(2)]
            public void Should_create_tract_change_from_bid_in_trust_to_sale_pending_event_and_generate_last_actions()
            {
	            WorkingSetListItemModel activeWorkingSet = null;
                SuitCaseTractModel3 tract = null;
	            var county =TestObjects.AnyCounty;
	            var court =TestObjects.AnyCourt;
				var caseWrapper = Web.Tests.Subcutaneous.Wrappers.Subcutaneous
                    .NewSaleWorkingSet()
                    .GetModel(m => activeWorkingSet = m)
                    .NewSuit()
					.Set(x => x.County.SelectedValue = GetCountiesDropDownList.GetItem(county))
	                .Set(x => x.CourtNumber.SelectedValue = CourtNumbersDropDownList.GetItem(court))
					.Set(x => x.FileDate = new DateTime(2011, 11, 8))
                    .Set(x => x.CauseNumber = "C1234")
                    .Save()
                    .ReturnToCase()
                    .NewTract()
                    .Save()
                    .GetModel(x => tract = x)
                    .NewPropertyAccount()
                    .Save()
                    .ReturnToCase();

                caseWrapper
                    .Edit()
                    .Set(x => x.JudgmentDate = new DateTime(2011, 11, 8))
                    .Update()
                    .ReturnToCase()
                    .SetWorkingSetToAddCaseTo(activeWorkingSet.Id)
                    .AddToWorkingSet()
                    .GotoMyWorkingSets()
                    .EditWorkingSet_ExpectSale(activeWorkingSet)
                    .GoToAddTracts()
                    .SelectTract(tract.Id)
                    .AddTractsToSale()
                    .GotoEditTract(tract.Id)
                    .Set(x => x.MinimumBid = 50)
                    .Set(x => x.Status.SelectedValue = GetTractSaleStatusesDropDownList.GetItem(TractSaleStatus.BidInTrust))
                    .Set(x => x.PurchasePrice = 50)
                    .Set(x => x.Trustee = "TrusteeName")
                    .Update()
                    .Set(x => x.Status.SelectedValue = GetTractSaleStatusesDropDownList.GetItem(TractSaleStatus.SalePending))
                    .Update();

                var sale = IoCUtility.GetInstance<IMediator>().GetAllSales().Single();
                sale.SaleHistory.Count.ShouldBeEqualTo(4);
                var historyItem = sale.SaleHistory.Last();
                historyItem.Event.ShouldBeEqualTo(SaleEventType.TractSalePending);
                historyItem.Details.ShouldBeEqualTo($"Tract {tract.AccountNumber} changed from {TractSaleStatus.BidInTrust.Description} to {TractSaleStatus.SalePending.Description}");

                var @case = Web.Tests.Subcutaneous.Wrappers.Subcutaneous.Repository.GetAll<Case>().Single();
                @case.CaseHistory.ShouldOnlyContain(
                    SuitCaseEventType.CaseCreated,
                    SuitCaseEventType.TractAddedToCase,
                    SuitCaseEventType.TractPropertyAccountAddedToCase,
                    SuitCaseEventType.CauseNumberAdded,
                    SuitCaseEventType.SuitFiled,
                    SuitCaseEventType.JudgmentTaken,
                    SuitCaseEventType.TractAddedToSale,
                    SuitCaseEventType.TractBidInTrustInSale,
                    SuitCaseEventType.TractSalePending
                );
                @case.CaseHistory.Last().Event.ShouldBeEqualTo(SuitCaseEventType.TractSalePending);

                var expectedLastActions = sale.Tracts.Select(x => x.Tract).SelectMany(y => y.TractPropertyAccounts).Select(y => new LastAction
                {
                    Event = $"Tract {y.Tract.AccountNumber} changed from {TractSaleStatus.BidInTrust.Description} to {TractSaleStatus.SalePending.Description} in sale {sale.SearchName}",
                    EventDate = historyItem.EventDate,
                    CreateDate = historyItem.CreateDate,
					AccountNumber = y.AccountNumber,
					JurisdictionKey = y.Jurisdiction.Key,
					CauseNumber = y.GetLastActionCauseNumber(),
                    JudgmentDate = y.GetLastActionJudgmentDate(),
                    JudgmentFromYear = y.JudgmentFromYear(),
                    JudgmentToYear = y.JudgmentToYear()
                });

                ITestFileSystemExtensions.VerifyLastActionMessages(expectedLastActions);
            }
        }

        [TestFixture]
        public class When_a_tract_is_changed_from_sold__to_sale_pending_in_a_sale : SubcutaneousIntegrationTestWithRepositoryAndFileSystemResetBeforeEachTest
        {
            [Test][Retry(2)]
            public void Should_create_tract_changed_from_sold_to_sale_pending_event_and_generate_last_actions()
            {
	            WorkingSetListItemModel activeWorkingSet = null;
                SuitCaseTractModel3 tract = null;
	            var county =TestObjects.AnyCounty;
	            var court =TestObjects.AnyCourt;
				var caseWrapper = Web.Tests.Subcutaneous.Wrappers.Subcutaneous
                    .NewSaleWorkingSet()
                    .GetModel(m => activeWorkingSet = m)
                    .NewSuit()
					.Set(x => x.County.SelectedValue = GetCountiesDropDownList.GetItem(county))
					.Set(x => x.CourtNumber.SelectedValue = CourtNumbersDropDownList.GetItem(court))
					.Set(x => x.FileDate = new DateTime(2011, 11, 8))
                    .Set(x => x.CauseNumber = "C1234")
                    .Save()
                    .ReturnToCase()
                    .NewTract()
                    .Save()
                    .GetModel(x => tract = x)
                    .NewPropertyAccount()
                    .Save()
                    .ReturnToCase();

                caseWrapper
                    .Edit()
                    .Set(x => x.JudgmentDate = new DateTime(2011, 11, 8))
                    .Update()
                    .ReturnToCase()
                    .SetWorkingSetToAddCaseTo(activeWorkingSet.Id)
                    .AddToWorkingSet()
                    .GotoMyWorkingSets()
                    .EditWorkingSet_ExpectSale(activeWorkingSet)
                    .GoToAddTracts()
                    .SelectTract(tract.Id)
                    .AddTractsToSale()
                    .GotoEditTract(tract.Id)
                    .Set(x => x.MinimumBid = 50)
                    .Set(x => x.Status.SelectedValue = GetTractSaleStatusesDropDownList.GetItem(TractSaleStatus.Sold))
                    .Set(x => x.PurchasePrice = 50)
                    .Set(x => x.PurchaserName = "PurchaserName")
                    .Set(x => x.PurchaserAddress.Street = "123 street")
                    .Set(x => x.PurchaserAddress.City = "Austin")
                    .Set(x => x.PurchaserAddress.State.SelectedValue = GetStateDropDownListForCountryAngular.GetItem(State.GetFor(SystemDefaults.DefaultStateCode)))
                    .Set(x => x.PurchaserAddress.ZipCode = "78655")
                    .Set(x => x.PurchaserAddress.ZipPlus = "1234")
                    .Update()
                    .Set(x => x.Status.SelectedValue = GetTractSaleStatusesDropDownList.GetItem(TractSaleStatus.SalePending))
                    .Update();

                var sale = IoCUtility.GetInstance<IMediator>().GetAllSales().Single();
                sale.SaleHistory.Count.ShouldBeEqualTo(4);
                var historyItem = sale.SaleHistory.Last();
                historyItem.Event.ShouldBeEqualTo(SaleEventType.TractSalePending);
                historyItem.Details.ShouldBeEqualTo($"Tract {tract.AccountNumber} changed from {TractSaleStatus.Sold.Description} to {TractSaleStatus.SalePending.Description}");

                var @case = Web.Tests.Subcutaneous.Wrappers.Subcutaneous.Repository.GetAll<Case>().Single();
                @case.CaseHistory.ShouldOnlyContain(
                    SuitCaseEventType.CaseCreated,
                    SuitCaseEventType.TractAddedToCase,
                    SuitCaseEventType.TractPropertyAccountAddedToCase,
                    SuitCaseEventType.CauseNumberAdded,
                    SuitCaseEventType.SuitFiled,
                    SuitCaseEventType.JudgmentTaken,
                    SuitCaseEventType.TractAddedToSale,
                    SuitCaseEventType.TractSoldInSale,
                    SuitCaseEventType.TractSalePending
                );
                @case.CaseHistory.Last().Event.ShouldBeEqualTo(SuitCaseEventType.TractSalePending);

                var expectedLastActions = sale.Tracts.Select(x => x.Tract).SelectMany(y => y.TractPropertyAccounts).Select(y => new LastAction
                {
                    Event = $"Tract {y.Tract.AccountNumber} changed from {TractSaleStatus.Sold.Description} to {TractSaleStatus.SalePending.Description} in sale {sale.SearchName}",
                    EventDate = historyItem.EventDate,
                    CreateDate = historyItem.CreateDate,
					AccountNumber = y.AccountNumber,
					JurisdictionKey = y.Jurisdiction.Key,
					CauseNumber = y.GetLastActionCauseNumber(),
                    JudgmentDate = y.GetLastActionJudgmentDate(),
                    JudgmentFromYear = y.JudgmentFromYear(),
                    JudgmentToYear = y.JudgmentToYear()
                });

                ITestFileSystemExtensions.VerifyLastActionMessages(expectedLastActions);
            }
        }

        [TestFixture]
        public class When_a_tract_is_reactivated_in_the_sale : SubcutaneousIntegrationTestWithRepositoryAndFileSystemResetBeforeEachTest
        {
            [Test][Retry(2)]
            public void Should_create_tract_reactivated_in_sale_event_and_generate_last_actions()
            {
	            WorkingSetListItemModel activeWorkingSet = null;
                SuitCaseTractModel3 tract = null;
	            var county =TestObjects.AnyCounty;
	            var court =TestObjects.AnyCourt;
				var caseWrapper = Web.Tests.Subcutaneous.Wrappers.Subcutaneous
                    .NewSaleWorkingSet()
                    .GetModel(m => activeWorkingSet = m)
                    .NewSuit()
					.Set(x => x.County.SelectedValue = GetCountiesDropDownList.GetItem(county))
	                .Set(x => x.CourtNumber.SelectedValue = CourtNumbersDropDownList.GetItem(court))
					.Set(x => x.FileDate = new DateTime(2011, 11, 8))
                    .Set(x => x.CauseNumber = "C1234")
                    .Save()
                    .ReturnToCase()
                    .NewTract()
                    .Save()
                    .GetModel(x => tract = x)
                    .NewPropertyAccount()
                    .Save()
                    .ReturnToCase();

                caseWrapper
                    .Edit()
                    .Set(x => x.JudgmentType.SelectedValue = GetJudgmentTypesDropDownList.GetItem(JudgmentType.Judgment))
                    .Set(x => x.JudgmentDate = new DateTime(2011, 11, 8))
                    .Update()
                    .ReturnToCase()
                    .SetWorkingSetToAddCaseTo(activeWorkingSet.Id)
                    .AddToWorkingSet()
                    .GotoMyWorkingSets()
                    .EditWorkingSet_ExpectSale(activeWorkingSet)
                    .GoToAddTracts()
                    .SelectTract(tract.Id)
                    .AddTractsToSale()
                    .GoToRemoveTracts()
                    .SelectTract(tract.Id)
                    .RemoveTractsFromSale(ReasonToRemoveTractFromSale.Withdrawn)
                    .GoToReactivateTracts()
                    .SelectTract(tract.Id)
                    .ReactivateTracts();

                var sale = IoCUtility.GetInstance<IMediator>().GetAllSales().Single();
                sale.SaleHistory.Count.ShouldBeEqualTo(4);
                var historyItem = sale.SaleHistory.Last();
                historyItem.Event.ShouldBeEqualTo(SaleEventType.TractReactivated);

                var @case = Web.Tests.Subcutaneous.Wrappers.Subcutaneous.Repository.GetAll<Case>().Single();
                @case.CaseHistory.ShouldOnlyContain(
                    SuitCaseEventType.CaseCreated,
                    SuitCaseEventType.TractAddedToCase,
                    SuitCaseEventType.TractPropertyAccountAddedToCase,
                    SuitCaseEventType.CauseNumberAdded,
                    SuitCaseEventType.SuitFiled,
                    SuitCaseEventType.JudgmentTaken,
                    SuitCaseEventType.TractAddedToSale,
                    SuitCaseEventType.TractWithdrawnFromSale,
                    SuitCaseEventType.TractReactivatedInSale
                );
                @case.CaseHistory.Last().Event.ShouldBeEqualTo(SuitCaseEventType.TractReactivatedInSale);

                var expectedLastActions = sale.Tracts.Select(x => x.Tract).SelectMany(y => y.TractPropertyAccounts).Select(y => new LastAction
                {
                    Event = $"Tract {y.Tract.AccountNumber} reactivated in sale {sale.SearchName}",
                    EventDate = historyItem.EventDate,
                    CreateDate = historyItem.CreateDate,
					AccountNumber = y.AccountNumber,
					JurisdictionKey = y.Jurisdiction.Key,
					CauseNumber = y.GetLastActionCauseNumber(),
                    JudgmentDate = y.GetLastActionJudgmentDate(),
                    JudgmentFromYear = y.JudgmentFromYear(),
                    JudgmentToYear = y.JudgmentToYear()
                });

                ITestFileSystemExtensions.VerifyLastActionMessages(expectedLastActions);
            }
        }

        [TestFixture]
        public class When_a_tract_is_removed_from_the_sale : SubcutaneousIntegrationTestWithRepositoryAndFileSystemResetBeforeEachTest
        {
            [Test][Retry(2)]
            public void Should_create_tract_removed_from_sale_event_and_generate_last_actions()
            {
	            WorkingSetListItemModel activeWorkingSet = null;
                SuitCaseTractModel3 tract = null;
	            var county =TestObjects.AnyCounty;
	            var court =TestObjects.AnyCourt;

				var caseWrapper = Web.Tests.Subcutaneous.Wrappers.Subcutaneous
                    .NewSaleWorkingSet()
                    .GetModel(m => activeWorkingSet = m)
                    .NewSuit()
					.Set(x => x.County.SelectedValue = GetCountiesDropDownList.GetItem(county))
					.Set(x => x.CourtNumber.SelectedValue = CourtNumbersDropDownList.GetItem(court))
					.Set(x => x.FileDate = new DateTime(2011, 11, 8))
                    .Set(x => x.CauseNumber = "C1234")
                    .Save()
                    .ReturnToCase()
                    .NewTract()
                    .Save()
                    .GetModel(x => tract = x)
                    .NewPropertyAccount()
                    .Save()
                    .ReturnToCase();

                caseWrapper
                    .Edit()
                    .Set(x => x.JudgmentDate = new DateTime(2011, 11, 8))
                    .Update()
                    .ReturnToCase()
                    .SetWorkingSetToAddCaseTo(activeWorkingSet.Id)
                    .AddToWorkingSet()
                    .GotoMyWorkingSets()
                    .EditWorkingSet_ExpectSale(activeWorkingSet)
                    .GoToAddTracts()
                    .SelectTract(tract.Id)
                    .AddTractsToSale()
                    .GoToRemoveTracts()
                    .SelectTract(tract.Id)
                    .RemoveTractsFromSale(ReasonToRemoveTractFromSale.Delete);

                var sale = IoCUtility.GetInstance<IMediator>().GetAllSales().Single();
                sale.SaleHistory.Count.ShouldBeEqualTo(3);
                var historyItem = sale.SaleHistory.Last();
                historyItem.Event.ShouldBeEqualTo(SaleEventType.TractRemoved);

                var @case = Web.Tests.Subcutaneous.Wrappers.Subcutaneous.Repository.GetAll<Case>().Single();
                @case.CaseHistory.ShouldOnlyContain(
                    SuitCaseEventType.CaseCreated,
                    SuitCaseEventType.TractAddedToCase,
                    SuitCaseEventType.TractPropertyAccountAddedToCase,
                    SuitCaseEventType.CauseNumberAdded,
                    SuitCaseEventType.SuitFiled,
                    SuitCaseEventType.JudgmentTaken,
                    SuitCaseEventType.TractAddedToSale,
                    SuitCaseEventType.TractRemovedFromSale
                );
                @case.CaseHistory.Last().Event.ShouldBeEqualTo(SuitCaseEventType.TractRemovedFromSale);

                var expectedLastActions = sale.Tracts.Select(x => x.Tract).SelectMany(y => y.TractPropertyAccounts).Select(y => new LastAction
                {
                    Event = $"Tract {y.Tract.AccountNumber} removed from sale {sale.SearchName}",
                    EventDate = historyItem.EventDate,
                    CreateDate = historyItem.CreateDate,
					AccountNumber = y.AccountNumber,
					JurisdictionKey = y.Jurisdiction.Key,
					CauseNumber = y.GetLastActionCauseNumber(),
                    JudgmentDate = y.GetLastActionJudgmentDate(),
                    JudgmentFromYear = y.JudgmentFromYear(),
                    JudgmentToYear = y.JudgmentToYear()
                });

                ITestFileSystemExtensions.VerifyLastActionMessages(expectedLastActions);
            }
        }

        [TestFixture]
        public class When_a_tract_is_sold_in_a_sale : SubcutaneousIntegrationTestWithRepositoryAndFileSystemResetBeforeEachTest
        {
            [Test][Retry(2)]
            public void Should_create_tract_sold_event_and_generate_last_actions()
            {
	            WorkingSetListItemModel activeWorkingSet = null;
                SuitCaseTractModel3 tract = null;
	            var county =TestObjects.AnyCounty;
	            var court =TestObjects.AnyCourt;
				var caseWrapper = Web.Tests.Subcutaneous.Wrappers.Subcutaneous
                    .NewSaleWorkingSet()
                    .GetModel(m => activeWorkingSet = m)
                    .NewSuit()
					.Set(x => x.County.SelectedValue = GetCountiesDropDownList.GetItem(county))
	                .Set(x => x.CourtNumber.SelectedValue = CourtNumbersDropDownList.GetItem(court))
					.Set(x => x.FileDate = new DateTime(2011, 11, 8))
                    .Set(x => x.CauseNumber = "C1234")
                    .Save()
                    .ReturnToCase()
                    .NewTract()
                    .Save()
                    .GetModel(x => tract = x)
                    .NewPropertyAccount()
                    .Save()
                    .ReturnToCase();

                caseWrapper
                    .Edit()
                    .Set(x => x.JudgmentDate = new DateTime(2011, 11, 8))
                    .Update()
                    .ReturnToCase()
                    .SetWorkingSetToAddCaseTo(activeWorkingSet.Id)
                    .AddToWorkingSet()
                    .GotoMyWorkingSets()
                    .EditWorkingSet_ExpectSale(activeWorkingSet)
                    .GoToAddTracts()
                    .SelectTract(tract.Id)
                    .AddTractsToSale()
                    .GotoEditTract(tract.Id)
                    .Set(x => x.MinimumBid = 50)
                    .Set(x => x.Status.SelectedValue = GetTractSaleStatusesDropDownList.GetItem(TractSaleStatus.Sold))
                    .Set(x => x.PurchasePrice = 50)
                    .Set(x => x.PurchaserName = "PurchaserName")
                    .Set(x => x.PurchaserAddress.Street = "123 street")
                    .Set(x => x.PurchaserAddress.City = "Austin")
                    .Set(x => x.PurchaserAddress.State.SelectedValue = GetStateDropDownListForCountryAngular.GetItem(State.GetFor(SystemDefaults.DefaultStateCode)))
                    .Set(x => x.PurchaserAddress.ZipCode = "78655")
                    .Set(x => x.PurchaserAddress.ZipPlus = "1234")
                    .Update();

                var sale = IoCUtility.GetInstance<IMediator>().GetAllSales().Single();
                sale.SaleHistory.Count.ShouldBeEqualTo(3);
                var historyItem = sale.SaleHistory.Last();
                historyItem.Event.ShouldBeEqualTo(SaleEventType.TractSold);

                var @case = Web.Tests.Subcutaneous.Wrappers.Subcutaneous.Repository.GetAll<Case>().Single();
                @case.CaseHistory.ShouldOnlyContain(
                    SuitCaseEventType.CaseCreated,
                    SuitCaseEventType.TractAddedToCase,
                    SuitCaseEventType.TractPropertyAccountAddedToCase,
                    SuitCaseEventType.CauseNumberAdded,
                    SuitCaseEventType.SuitFiled,
                    SuitCaseEventType.JudgmentTaken,
                    SuitCaseEventType.TractAddedToSale,
                    SuitCaseEventType.TractSoldInSale
                );
                @case.CaseHistory.Last().Event.ShouldBeEqualTo(SuitCaseEventType.TractSoldInSale);

                var expectedLastActions = sale.Tracts.Select(x => x.Tract).SelectMany(y => y.TractPropertyAccounts).Select(y => new LastAction
                {
                    Event = $"Tract {y.Tract.AccountNumber} sold in sale {sale.SearchName}",
                    EventDate = historyItem.EventDate,
                    CreateDate = historyItem.CreateDate,
					AccountNumber = y.AccountNumber,
					JurisdictionKey = y.Jurisdiction.Key,
					CauseNumber = y.GetLastActionCauseNumber(),
                    JudgmentDate = y.GetLastActionJudgmentDate(),
                    JudgmentFromYear = y.JudgmentFromYear(),
                    JudgmentToYear = y.JudgmentToYear()
                });

                ITestFileSystemExtensions.VerifyLastActionMessages(expectedLastActions);
            }
        }

        [TestFixture]
        public class When_a_tract_is_withdrawn_from_the_sale : SubcutaneousIntegrationTestWithRepositoryAndFileSystemResetBeforeEachTest
        {
            [Test][Retry(2)]
            public void Should_create_tract_withdrawn_from_sale_event_and_generate_last_actions()
            {
	            WorkingSetListItemModel activeWorkingSet = null;
                SuitCaseTractModel3 tract = null;
	            var county =TestObjects.AnyCounty;
	            var court =TestObjects.AnyCourt;

				var caseWrapper = Web.Tests.Subcutaneous.Wrappers.Subcutaneous
                    .NewSaleWorkingSet()
                    .GetModel(m => activeWorkingSet = m)
                    .NewSuit()
					.Set(x => x.County.SelectedValue = GetCountiesDropDownList.GetItem(county))
					.Set(x => x.CourtNumber.SelectedValue = CourtNumbersDropDownList.GetItem(court))
					.Set(x => x.FileDate = new DateTime(2011, 11, 8))
                    .Set(x => x.CauseNumber = "C1234")
                    .Save()
                    .ReturnToCase()
                    .NewTract()
                    .Save()
                    .GetModel(x => tract = x)
                    .NewPropertyAccount()
                    .Save()
                    .ReturnToCase();

                caseWrapper
                    .Edit()
                    .Set(x => x.JudgmentType.SelectedValue = GetJudgmentTypesDropDownList.GetItem(JudgmentType.Judgment))
                    .Set(x => x.JudgmentDate = new DateTime(2011, 11, 8))
                    .Update()
                    .ReturnToCase()
                    .SetWorkingSetToAddCaseTo(activeWorkingSet.Id)
                    .AddToWorkingSet()
                    .GotoMyWorkingSets()
                    .EditWorkingSet_ExpectSale(activeWorkingSet)
                    .GoToAddTracts()
                    .SelectTract(tract.Id)
                    .AddTractsToSale()
                    .GoToRemoveTracts()
                    .SelectTract(tract.Id)
                    .RemoveTractsFromSale(ReasonToRemoveTractFromSale.Withdrawn);

                var sale = IoCUtility.GetInstance<IMediator>().GetAllSales().Single();
                sale.SaleHistory.Count.ShouldBeEqualTo(3);
                var historyItem = sale.SaleHistory.Last();
                historyItem.Event.ShouldBeEqualTo(SaleEventType.TractWithdrawn);

                var @case = Web.Tests.Subcutaneous.Wrappers.Subcutaneous.Repository.GetAll<Case>().Single();
                @case.CaseHistory.ShouldOnlyContain(
                    SuitCaseEventType.CaseCreated,
                    SuitCaseEventType.TractAddedToCase,
                    SuitCaseEventType.TractPropertyAccountAddedToCase,
                    SuitCaseEventType.CauseNumberAdded,
                    SuitCaseEventType.SuitFiled,
                    SuitCaseEventType.JudgmentTaken,
                    SuitCaseEventType.TractAddedToSale,
                    SuitCaseEventType.TractWithdrawnFromSale
                );
                @case.CaseHistory.Last().Event.ShouldBeEqualTo(SuitCaseEventType.TractWithdrawnFromSale);


                var expectedLastActions = sale.Tracts.Select(x => x.Tract).SelectMany(y => y.TractPropertyAccounts).Select(y => new LastAction
                {
                    Event = $"Tract {y.Tract.AccountNumber} withdrawn from sale {sale.SearchName}",
                    EventDate = historyItem.EventDate,
                    CreateDate = historyItem.CreateDate,
					AccountNumber = y.AccountNumber,
					JurisdictionKey = y.Jurisdiction.Key,
					CauseNumber = y.GetLastActionCauseNumber(),
                    JudgmentDate = y.GetLastActionJudgmentDate(),
                    JudgmentFromYear = y.JudgmentFromYear(),
                    JudgmentToYear = y.JudgmentToYear()
                });

                ITestFileSystemExtensions.VerifyLastActionMessages(expectedLastActions);
            }
        }
    }
}