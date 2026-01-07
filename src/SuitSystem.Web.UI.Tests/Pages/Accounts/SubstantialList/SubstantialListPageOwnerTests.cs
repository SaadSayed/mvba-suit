using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading;

using FluentAssert;

using FluentBrowserAutomation;

using JetBrains.Annotations;

using MediatR;

using MvbaCore.Services;

using NUnit.Framework;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Common.Messaging.SuitSystem.Messages;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service;
using SuitSystem.Core.Utilities.Json;
using SuitSystem.Core.Web.Actions.Account.Mediator;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.UI.Tests.UITestSetUp;
using SuitSystem.Web.UI.Tests.Wrappers;
using SuitSystem.Web.UI.Tests.Wrappers.Extensions;

using Hold = SuitSystem.Core.Domain.Hold;
using Jurisdiction = SuitSystem.Core.Domain.Jurisdiction;

namespace SuitSystem.Web.UI.Tests.Pages.Accounts.SubstantialList
{
    [UsedImplicitly]
    public class SubstantialListPageOwnerTests
    {
        private static Jurisdiction GetJurisdiction(IEnumerable<PropertyAccount> accounts)
        {
            var jurisdictionKey = accounts.First().JurisdictionKey;
            var mediator = IoCUtility.GetInstance<IMediator>();
            var jurisdiction = mediator.GetJurisdiction(jurisdictionKey);
            return jurisdiction;
        }

        private static SubstantialListQueryModel GetDefaultQueryModelForJurisdiction(Jurisdiction jurisdiction)
        {
            var baseUrl = BrowserTestBase.BaseUrl;
            if (baseUrl.Contains("/app/#/"))
            {
                baseUrl = baseUrl.Replace("/app/#/", "");
            }

            var request = WebRequest.Create(baseUrl + "/SubstantialList/Index");
            request.Credentials = CredentialCache.DefaultCredentials;
            var response = request.GetResponse();
            var defaultRequest = JsonReaderWriter.DeserializeFromJsonStream<SubstantialListRequestModel>(response.GetResponseStream());
            var mediator = IoCUtility.GetInstance<IMediator>();
            defaultRequest.Jurisdiction.SelectedValue = GetJurisdictionsForTaxCollectionThatAreActiveDropDownList.GetItem(jurisdiction, false);
            defaultRequest.IsPropertyOwnerSearch = true;
            var (queryModel, queryModelAlert) = mediator.Send(new TryGetSubstantialListQueryModelFromSubstantialListRequestModelOrAlert.Request(defaultRequest)).Result;
            if (queryModel is null)
            {
                Assert.Fail(queryModelAlert.Text);
            }

            return queryModel;
        }

        private static int GetOwnerResultCount(SubstantialListQueryModel query, bool expectNonZero = true)
        {
            var controllerService = IoCUtility.GetInstance<GetPropertyOwnersForSearch>();
            var result = controllerService.Get(query, null, null);
            if (result.TotalCount == 0 && expectNonZero)
            {
                new ManualResetEvent(false).WaitOne(TimeSpan.FromSeconds(1));
                result = controllerService.Get(query, null, null);
            }

            return result.TotalCount;
        }

        [TestFixture]
        public class SubstantialList_owner_download_tests : BrowserTestBase
        {
            protected override void BeforeFirstTest()
            {
                base.BeforeFirstTest();
                PreserveRavenDb = true;
                EnterprisePropertyAccountData.Populate("BosqueDataload.data");
            }

            [Test][Retry(2)]
            public void Given_an_account_is_selected__Should_be_able_to_download__DelinquentTaxStatement()
            {
                Start
                    .OnHomePage().Menu().Accounts().SubstantialList()
                    .ByOwner()
                    .SelectJurisdiction("Bosque County")
                    .Search()
                    .SelectAll()
                    .Show_download_menu()
                    .Download_Selected_DelinquentTaxStatement()
                    ;
            }

            [Test][Retry(2)]
            public void Given_an_account_is_selected__Should_be_able_to_download__to_Excel()
            {
                Start
                    .OnHomePage().Menu().Accounts().SubstantialList()
                    .ByOwner()
                    .SelectJurisdiction("Bosque County")
                    .Search()
                    .SelectAll()
                    .Show_download_menu()
                    .Download_toExcel()
                    ;
            }

            [Test][Retry(2)]
            public void Given_an_account_is_selected__Should_be_able_to_download_selected_to_Word()
            {
                Start
                    .OnHomePage().Menu().Accounts().SubstantialList()
                    .ByOwner()
                    .SelectJurisdiction("Bosque County")
                    .Search()
                    .SelectAll()
                    .Show_download_menu()
                    .Download_selected_owner_accounts_toWord()
                    ;
            }

            [Test][Retry(2)]
            public void Given_an_account_is_selected__Should_NOT_be_able_to_download_all_to_Word()
            {
                Start
                    .OnHomePage().Menu().Accounts().SubstantialList()
                    .ByOwner()
                    .SelectJurisdiction("Bosque County")
                    .Search()
                    .SelectAll()
                    .Show_download_menu()
                    .UiState(
                        x => SubstantialListPageWrapper.Controls.DownloadToWord_All_Owners(x).IsVisible().ShouldBeFalse()
                    )
                    ;
            }

            [Test][Retry(2)]
            public void Given_Jurisdiction_is_Selected_AND_searched_and_no_accounts_are_selected__Should_be_able_to_download__to_Excel()
            {
                Start
                    .OnHomePage().Menu().Accounts().SubstantialList()
                    .ByOwner()
                    .SelectJurisdiction("Bosque County")
                    .Search()
                    .Show_download_menu()
                    .Download_toExcel()
                    ;
            }

            [Test][Retry(2)]
            public void Given_Jurisdiction_is_Selected_AND_searched_and_no_accounts_are_selected__Should_be_able_to_download__to_Word()
            {
                Start
                    .OnHomePage().Menu().Accounts().SubstantialList()
                    .ByOwner()
                    .SelectJurisdiction("Bosque County")
                    .Search()
                    .Show_download_menu()
                    .Download_all_owner_accounts_toWord()
                    ;
            }

            [Test][Retry(2)]
            public void Given_Jurisdiction_is_Selected_AND_searched_and_no_accounts_are_selected__Should_NOT_be_able_to_download__DelinquentTaxStatement()
            {
                Start
                    .OnHomePage().Menu().Accounts().SubstantialList()
                    .ByOwner()
                    .SelectJurisdiction("Bosque County")
                    .Search()
                    .Show_download_menu()
                    .UiState(
                        x => SubstantialListPageWrapper.Controls.DownloadWorksheet(x).IsVisible().ShouldBeFalse()
                    )
                    ;
            }

            [Test][Retry(2)]
            public void Given_Jurisdiction_is_Selected_AND_searched_and_no_accounts_are_selected__Should_NOT_be_able_to_download__Worksheet()
            {
                Start
                    .OnHomePage().Menu().Accounts().SubstantialList()
                    .ByOwner()
                    .SelectJurisdiction("Bosque County")
                    .Search()
                    .Show_download_menu()
                    .UiState(
                        x => SubstantialListPageWrapper.Controls.DownloadSelectedDelinquentTaxStatement(x).IsVisible().ShouldBeFalse()
                    )
                    ;
            }

            [Test][Retry(2)]
            public void Given_Jurisdiction_is_Selected_AND_searched_and_no_accounts_are_selected__Should_NOT_be_able_to_download_selected_to_Word()
            {
                Start
                    .OnHomePage().Menu().Accounts().SubstantialList()
                    .ByOwner()
                    .SelectJurisdiction("Bosque County")
                    .Search()
                    .Show_download_menu()
                    .UiState(
                        x => SubstantialListPageWrapper.Controls.DownloadToWord_Selected_Owners(x).IsVisible().ShouldBeFalse()
                    )
                    ;
            }

            [Test][Retry(2)]
            public void Given_Jurisdiction_is_Selected_but_not_searched__Should_be_able_to_download__to_Excel()
            {
                Start
                    .OnHomePage().Menu().Accounts().SubstantialList()
                    .ByOwner()
                    .SelectJurisdiction("Bosque County")
                    .Show_download_menu()
                    .Download_toExcel()
                    ;
            }

            [Test][Retry(2)]
            public void Given_Jurisdiction_is_Selected_but_not_searched__Should_be_able_to_download__to_Word()
            {
                Start
                    .OnHomePage().Menu().Accounts().SubstantialList()
                    .ByOwner()
                    .SelectJurisdiction("Bosque County")
                    .Show_download_menu()
                    .Download_all_owner_accounts_toWord()
                    ;
            }

            [Test][Retry(2)]
            public void Given_Jurisdiction_is_Selected_but_not_searched__Should_NOT_be_able_to_download__DelinquentTaxStatement()
            {
                Start
                    .OnHomePage().Menu().Accounts().SubstantialList()
                    .ByOwner()
                    .SelectJurisdiction("Bosque County")
                    .Show_download_menu()
                    .UiState(
                        x => SubstantialListPageWrapper.Controls.DownloadSelectedDelinquentTaxStatement(x).IsVisible().ShouldBeFalse()
                    )
                    ;
            }

            [Test][Retry(2)]
            public void Given_Jurisdiction_is_Selected_but_not_searched__Should_NOT_be_able_to_download__Worksheet()
            {
                Start
                    .OnHomePage().Menu().Accounts().SubstantialList()
                    .ByOwner()
                    .SelectJurisdiction("Bosque County")
                    .Show_download_menu()
                    .UiState(
                        x => SubstantialListPageWrapper.Controls.DownloadWorksheet(x).IsVisible().ShouldBeFalse()
                    )
                    ;
            }

            [Test][Retry(2)]
            public void Given_Jurisdiction_is_Selected_but_not_searched__Should_NOT_be_able_to_download_selected_to_Word()
            {
                Start
                    .OnHomePage().Menu().Accounts().SubstantialList()
                    .ByOwner()
                    .SelectJurisdiction("Bosque County")
                    .Show_download_menu()
                    .UiState(
                        x => SubstantialListPageWrapper.Controls.DownloadToWord_Selected_Owners(x).IsVisible().ShouldBeFalse()
                    )
                    ;
            }

            protected override void AfterLastTest()
            {
                // The download bar at the bottom of Chrome can affect the scrolling to find a control in other tests.
                BrowserContext.CloseBrowser();
                base.AfterLastTest();
            }
        }

        [TestFixture]
        public class When_asked_to_Search_by_Property_Owner : BrowserTestBase
        {
            private IList<PropertyAccount> _bosqueData;
            private IList<PropertyAccount> _bowieData;
            private IList<PropertyAccount> _andersonData;

            protected override void BeforeFirstTest()
            {
                base.BeforeFirstTest();
                PreserveRavenDb = true;
                _bosqueData = EnterprisePropertyAccountData.Populate("BosqueDataload.data");
                _bowieData = EnterprisePropertyAccountData.Populate(); // bowie
                _andersonData = EnterprisePropertyAccountData.Populate("AndersonDataload.data"); // bowie
            }

            [Test][Retry(2)]
            public void Given_an_account_has_2_holds_one_excluded_and_one_selected_in_the_filter__it_should_not_appear_in_the_filter_results_due_to_the_excluded_hold()
            {
                var jurisdiction = GetJurisdiction(_bowieData);
                var query = GetDefaultQueryModelForJurisdiction(jurisdiction);
                query.ExcludedHoldKeys.Add(Hold.CreateKey("Over 65 Deferral"));
                var initialCount = GetOwnerResultCount(query);
                initialCount.ShouldBeGreaterThan(0);

                query.FilterByHold = "Other";
                var expectedCount = GetOwnerResultCount(query);
                expectedCount.ShouldBeLessThan(initialCount);

                Start
                    .OnHomePage().Menu().Accounts().SubstantialList()
                    .ByOwner()
                    .SelectJurisdiction(jurisdiction.ContractSortName)
                    .Exclude_Over_65_Deferral()
                    .Search()
                    .UiState(x => x.DropDownListWithId("filterByHold").Select("Other"))
                    .Filter(expectedCount)
                    ;
            }

            [Test][Retry(2)]
            public void Given_Bosque_County_and_Cannot_owe_any_taxes_before_2012___should_return_correct_results()
            {
                var query = GetDefaultQueryModelForJurisdiction(GetJurisdiction(_bosqueData));
                var initialCount = GetOwnerResultCount(query);
                initialCount.ShouldBeGreaterThan(0);
                const int cannotOweAnyTaxesBefore = 2012;
                query.CannotOweAnyTaxesBefore = cannotOweAnyTaxesBefore;
                var expectedCount = GetOwnerResultCount(query);
                expectedCount.ShouldNotBeEqualTo(0);
                expectedCount.ShouldBeLessThan(initialCount);

                Start
                    .OnHomePage().Menu().Accounts().SubstantialList()
                    .ByOwner()
                    .SelectJurisdiction("Bosque County")
                    .Search(initialCount)
                    .SetCantHaveTaxesBefore(cannotOweAnyTaxesBefore)
                    .Search(expectedCount)
                    ;
            }

            [Test][Retry(2)]
            public void Given_Bosque_County_and_Cannot_owe_any_taxes_after_2012___should_return_correct_results()
            {
                WithIsAdminPermission();
                var query = GetDefaultQueryModelForJurisdiction(GetJurisdiction(_bosqueData));
                var initialCount = GetOwnerResultCount(query);
                initialCount.ShouldBeGreaterThan(0);
                const int cannotOweAnyTaxesAfter = 2012;
                query.CannotOweAnyTaxesAfter = cannotOweAnyTaxesAfter;
                var expectedCount = GetOwnerResultCount(query);
                expectedCount.ShouldNotBeEqualTo(0);
                expectedCount.ShouldBeLessThan(initialCount);

                Start
                    .OnHomePage().Menu().Accounts().SubstantialList()
                    .ByOwner()
                    .SelectJurisdiction("Bosque County")
                    .Search(initialCount)
                    .SetCantHaveTaxesAfter(cannotOweAnyTaxesAfter)
                    .Search(expectedCount)
                    ;
            }

            [Test][Retry(2)]
            public void Given_Bosque_County_and_MostRecentTaxesMustBeAfter_2012___should_return_correct_results()
            {
                WithIsAdminPermission();
                var query = GetDefaultQueryModelForJurisdiction(GetJurisdiction(_bosqueData));
                var initialCount = GetOwnerResultCount(query);
                initialCount.ShouldBeGreaterThan(0);
                const int mostRecentTaxesMustBeAfter = 2012;
                query.MostRecentTaxesMustBeAfter = mostRecentTaxesMustBeAfter;
                var expectedCount = GetOwnerResultCount(query);
                expectedCount.ShouldNotBeEqualTo(0);
                expectedCount.ShouldBeLessThan(initialCount);

                Start
                    .OnHomePage().Menu().Accounts().SubstantialList()
                    .ByOwner()
                    .SelectJurisdiction("Bosque County")
                    .Search(initialCount)
                    .SetMostRecentTaxesMustBeAfter(mostRecentTaxesMustBeAfter)
                    .Search(expectedCount)
                    ;
            }

            [Test][Retry(2)]
            public void Given_Bosque_County_and_RealPropertyTypeCantHaveTaxesBefore_2012___should_return_correct_results()
            {
                WithIsAdminPermission();
                var query = GetDefaultQueryModelForJurisdiction(GetJurisdiction(_bosqueData));
                var initialCount = GetOwnerResultCount(query);
                initialCount.ShouldBeGreaterThan(0);
                const int realPropertyTypeCannotOweAnyTaxesBefore = 2012;
                query.RealPropertyTypeCannotOweAnyTaxesBefore = realPropertyTypeCannotOweAnyTaxesBefore;
                var expectedCount = GetOwnerResultCount(query);
                expectedCount.ShouldNotBeEqualTo(0);
                expectedCount.ShouldBeLessThan(initialCount);

                Start
                    .OnHomePage().Menu().Accounts().SubstantialList()
                    .ByOwner()
                    .SelectJurisdiction("Bosque County")
                    .Search(initialCount)
                    .SetRealPropertyTypeCantHaveTaxesBefore(realPropertyTypeCannotOweAnyTaxesBefore)
                    .Search(expectedCount)
                    ;
            }

            [Test][Retry(2)]
            public void Given_Bosque_County_and_RealPropertyTypeMostRecentTaxesMustBeAfter_2012___should_return_correct_results()
            {
                WithIsAdminPermission();
                var query = GetDefaultQueryModelForJurisdiction(GetJurisdiction(_bosqueData));
                var initialCount = GetOwnerResultCount(query);
                initialCount.ShouldBeGreaterThan(0);
                const int realPropertyTypeMostRecentTaxesMustBeAfter = 2012;
                query.RealPropertyTypeMostRecentTaxesMustBeAfter = realPropertyTypeMostRecentTaxesMustBeAfter;
                var expectedCount = GetOwnerResultCount(query);
                expectedCount.ShouldNotBeEqualTo(0);
                expectedCount.ShouldBeLessThan(initialCount);

                Start
                    .OnHomePage().Menu().Accounts().SubstantialList()
                    .ByOwner()
                    .SelectJurisdiction("Bosque County")
                    .Search(initialCount)
                    .SetRealPropertyTypeMostRecentTaxesMustBeAfter(realPropertyTypeMostRecentTaxesMustBeAfter)
                    .Search(expectedCount)
                    ;
            }

            [Test][Retry(2)]
            public void Given_Bosque_County_and_PersonalPropertyTypeCantHaveTaxesBefore_2012___should_return_correct_results()
            {
                WithIsAdminPermission();
                var query = GetDefaultQueryModelForJurisdiction(GetJurisdiction(_bosqueData));
                var initialCount = GetOwnerResultCount(query);
                initialCount.ShouldBeGreaterThan(0);
                const int personalPropertyTypeCannotOweAnyTaxesBefore = 2012;
                query.PersonalPropertyTypeCannotOweAnyTaxesBefore = personalPropertyTypeCannotOweAnyTaxesBefore;
                var expectedCount = GetOwnerResultCount(query);
                expectedCount.ShouldNotBeEqualTo(0);
                expectedCount.ShouldBeLessThan(initialCount);

                Start
                    .OnHomePage().Menu().Accounts().SubstantialList()
                    .ByOwner()
                    .SelectJurisdiction("Bosque County")
                    .Search(initialCount)
                    .SetPersonalPropertyTypeCantHaveTaxesBefore(personalPropertyTypeCannotOweAnyTaxesBefore)
                    .Search(expectedCount)
                    ;
            }

            [Test][Retry(2)]
            public void Given_Bosque_County_and_PersonalPropertyTypeMostRecentTaxesMustBeAfter_2012___should_return_correct_results()
            {
                WithIsAdminPermission();
                var query = GetDefaultQueryModelForJurisdiction(GetJurisdiction(_bosqueData));
                var initialCount = GetOwnerResultCount(query);
                initialCount.ShouldBeGreaterThan(0);
                const int personalPropertyTypeMostRecentTaxesMustBeAfter = 2012;
                query.PersonalPropertyTypeMostRecentTaxesMustBeAfter = personalPropertyTypeMostRecentTaxesMustBeAfter;
                var expectedCount = GetOwnerResultCount(query);
                expectedCount.ShouldNotBeEqualTo(0);
                expectedCount.ShouldBeLessThan(initialCount);

                Start
                    .OnHomePage().Menu().Accounts().SubstantialList()
                    .ByOwner()
                    .SelectJurisdiction("Bosque County")
                    .Search(initialCount)
                    .SetPersonalPropertyTypeMostRecentTaxesMustBeAfter(personalPropertyTypeMostRecentTaxesMustBeAfter)
                    .Search(expectedCount)
                    ;
            }

            [Test][Retry(2)]
            public void Given_Anderson_County_and_OilPropertyTypeCantHaveTaxesBefore_2012___should_return_correct_results()
            {
                WithIsAdminPermission();
                var query = GetDefaultQueryModelForJurisdiction(GetJurisdiction(_andersonData));
                var initialCount = GetOwnerResultCount(query);
                initialCount.ShouldBeGreaterThan(0);
                const int oilPropertyTypeCannotOweAnyTaxesBefore = 2012;
                query.OilPropertyTypeCannotOweAnyTaxesBefore = oilPropertyTypeCannotOweAnyTaxesBefore;
                var expectedCount = GetOwnerResultCount(query);
                expectedCount.ShouldNotBeEqualTo(0);
                expectedCount.ShouldBeLessThan(initialCount);

                Start
                    .OnHomePage().Menu().Accounts().SubstantialList()
                    .ByOwner()
                    .SelectJurisdiction("Anderson County")
                    .Search(initialCount)
                    .SetOilPropertyTypeCantHaveTaxesBefore(oilPropertyTypeCannotOweAnyTaxesBefore)
                    .Search(expectedCount)
                    ;
            }

            [Test][Retry(2)]
            public void Given_Anderson_County_and_OilPropertyTypeMostRecentTaxesMustBeAfter_2012___should_return_correct_results()
            {
                WithIsAdminPermission();
                var query = GetDefaultQueryModelForJurisdiction(GetJurisdiction(_andersonData));
                var initialCount = GetOwnerResultCount(query);
                initialCount.ShouldBeGreaterThan(0);
                const int oilPropertyTypeMostRecentTaxesMustBeAfter = 2012;
                query.OilPropertyTypeMostRecentTaxesMustBeAfter = oilPropertyTypeMostRecentTaxesMustBeAfter;
                var expectedCount = GetOwnerResultCount(query);
                expectedCount.ShouldNotBeEqualTo(0);
                expectedCount.ShouldBeLessThan(initialCount);

                Start
                    .OnHomePage().Menu().Accounts().SubstantialList()
                    .ByOwner()
                    .SelectJurisdiction("Anderson County")
                    .Search(initialCount)
                    .SetOilPropertyTypeMostRecentTaxesMustBeAfter(oilPropertyTypeMostRecentTaxesMustBeAfter)
                    .Search(expectedCount)
                    ;
            }

            [Test][Retry(2)]
            public void Given_Anderson_County_and_OtherPropertyTypeCantHaveTaxesBefore_2012___should_return_correct_results()
            {
                WithIsAdminPermission();
                var query = GetDefaultQueryModelForJurisdiction(GetJurisdiction(_andersonData));
                var initialCount = GetOwnerResultCount(query);
                initialCount.ShouldBeGreaterThan(0);
                const int otherPropertyTypeCannotOweAnyTaxesBefore = 2012;
                query.OtherPropertyTypeCannotOweAnyTaxesBefore = otherPropertyTypeCannotOweAnyTaxesBefore;
                var expectedCount = GetOwnerResultCount(query);
                expectedCount.ShouldNotBeEqualTo(0);
                expectedCount.ShouldBeLessThan(initialCount);

                Start
                    .OnHomePage().Menu().Accounts().SubstantialList()
                    .ByOwner()
                    .SelectJurisdiction("Anderson County")
                    .Search(initialCount)
                    .SetOtherPropertyTypeCantHaveTaxesBefore(otherPropertyTypeCannotOweAnyTaxesBefore)
                    .Search(expectedCount)
                    ;
            }

            [Test][Retry(2)]
            public void Given_Anderson_County_and_OtherPropertyTypeMostRecentTaxesMustBeAfter_2018___should_return_correct_results()
            {
                WithIsAdminPermission();
                var query = GetDefaultQueryModelForJurisdiction(GetJurisdiction(_andersonData));
                var initialCount = GetOwnerResultCount(query);
                initialCount.ShouldBeGreaterThan(0);
                const int otherPropertyTypeMostRecentTaxesMustBeAfter = 2018;
                query.OtherPropertyTypeMostRecentTaxesMustBeAfter = otherPropertyTypeMostRecentTaxesMustBeAfter;
                var expectedCount = GetOwnerResultCount(query);
                expectedCount.ShouldNotBeEqualTo(0);
                expectedCount.ShouldBeLessThan(initialCount);

                Start
                    .OnHomePage().Menu().Accounts().SubstantialList()
                    .ByOwner()
                    .SelectJurisdiction("Anderson County")
                    .Search(initialCount)
                    .SetOtherPropertyTypeMostRecentTaxesMustBeAfter(otherPropertyTypeMostRecentTaxesMustBeAfter)
                    .Search(expectedCount)
                    ;
            }

            [Test][Retry(2)]
            public void Given_Anderson_County_and_UnknownPropertyTypeCantHaveTaxesBefore_2012___should_return_correct_results()
            {
                WithIsAdminPermission();
                var query = GetDefaultQueryModelForJurisdiction(GetJurisdiction(_andersonData));
                var initialCount = GetOwnerResultCount(query);
                initialCount.ShouldBeGreaterThan(0);
                const int unknownPropertyTypeCannotOweAnyTaxesBefore = 2012;
                query.UnknownPropertyTypeCannotOweAnyTaxesBefore = unknownPropertyTypeCannotOweAnyTaxesBefore;
                var expectedCount = GetOwnerResultCount(query);
                expectedCount.ShouldNotBeEqualTo(0);
                expectedCount.ShouldBeLessThan(initialCount);

                Start
                    .OnHomePage().Menu().Accounts().SubstantialList()
                    .ByOwner()
                    .SelectJurisdiction("Anderson County")
                    .Search(initialCount)
                    .SetUnknownPropertyTypeCantHaveTaxesBefore(unknownPropertyTypeCannotOweAnyTaxesBefore)
                    .Search(expectedCount)
                    ;
            }

            [Test][Retry(2)]
            public void Given_Anderson_County_and_UnknownPropertyTypeMostRecentTaxesMustBeAfter_2012___should_return_correct_results()
            {
                WithIsAdminPermission();
                var query = GetDefaultQueryModelForJurisdiction(GetJurisdiction(_andersonData));
                var initialCount = GetOwnerResultCount(query);
                initialCount.ShouldBeGreaterThan(0);
                const int unknownPropertyTypeMostRecentTaxesMustBeAfter = 2012;
                query.UnknownPropertyTypeMostRecentTaxesMustBeAfter = unknownPropertyTypeMostRecentTaxesMustBeAfter;
                var expectedCount = GetOwnerResultCount(query);
                expectedCount.ShouldNotBeEqualTo(0);
                expectedCount.ShouldBeLessThan(initialCount);

                Start
                    .OnHomePage().Menu().Accounts().SubstantialList()
                    .ByOwner()
                    .SelectJurisdiction("Anderson County")
                    .Search(initialCount)
                    .SetUnknownPropertyTypeMostRecentTaxesMustBeAfter(unknownPropertyTypeMostRecentTaxesMustBeAfter)
                    .Search(expectedCount)
                    ;
            }

            [Test][Retry(2)]
            public void Given_Anderson_County_and_MobileHomePropertyTypeCantHaveTaxesBefore_2012___should_return_correct_results()
            {
                WithIsAdminPermission();
                var query = GetDefaultQueryModelForJurisdiction(GetJurisdiction(_andersonData));
                var initialCount = GetOwnerResultCount(query);
                initialCount.ShouldBeGreaterThan(0);
                const int mobileHomePropertyTypeCannotOweAnyTaxesBefore = 2012;
                query.MobileHomePropertyTypeCannotOweAnyTaxesBefore = mobileHomePropertyTypeCannotOweAnyTaxesBefore;
                var expectedCount = GetOwnerResultCount(query);
                expectedCount.ShouldNotBeEqualTo(0);
                expectedCount.ShouldBeLessThan(initialCount);

                Start
                    .OnHomePage().Menu().Accounts().SubstantialList()
                    .ByOwner()
                    .SelectJurisdiction("Anderson County")
                    .Search(initialCount)
                    .SetMobileHomePropertyTypeCantHaveTaxesBefore(mobileHomePropertyTypeCannotOweAnyTaxesBefore)
                    .Search(expectedCount)
                    ;
            }

            [Test][Retry(2)]
            public void Given_Anderson_County_and_MobileHomePropertyTypeMostRecentTaxesMustBeAfter_2012___should_return_correct_results()
            {
                WithIsAdminPermission();
                var query = GetDefaultQueryModelForJurisdiction(GetJurisdiction(_andersonData));
                var initialCount = GetOwnerResultCount(query);
                initialCount.ShouldBeGreaterThan(0);
                const int mobileHomePropertyTypeMostRecentTaxesMustBeAfter = 2012;
                query.MobileHomePropertyTypeMostRecentTaxesMustBeAfter = mobileHomePropertyTypeMostRecentTaxesMustBeAfter;
                var expectedCount = GetOwnerResultCount(query);
                expectedCount.ShouldNotBeEqualTo(0);
                expectedCount.ShouldBeLessThan(initialCount);

                Start
                    .OnHomePage().Menu().Accounts().SubstantialList()
                    .ByOwner()
                    .SelectJurisdiction("Anderson County")
                    .Search(initialCount)
                    .SetMobileHomePropertyTypeMostRecentTaxesMustBeAfter(mobileHomePropertyTypeMostRecentTaxesMustBeAfter)
                    .Search(expectedCount)
                    ;
            }

            [Test][Retry(2)]
            public void Given_Bosque_County_and_Must_owe_in__current_tax_year___should_return_correct_results()
            {
                var currentYear = IoCUtility.GetInstance<ISystemService>().CurrentDateTime.GetCurrentTaxYear();
                var query = GetDefaultQueryModelForJurisdiction(GetJurisdiction(_bosqueData));
                var initialCount = GetOwnerResultCount(query);
                initialCount.ShouldBeGreaterThan(0);
                query.MustOweIn = currentYear;
                var expectedCount = GetOwnerResultCount(query);
                expectedCount.ShouldNotBeEqualTo(0);
                expectedCount.ShouldBeLessThan(initialCount);

                Start
                    .OnHomePage().Menu().Accounts().SubstantialList()
                    .ByOwner()
                    .SelectJurisdiction("Bosque County")
                    .Search(initialCount)
                    .SetMustHaveTaxYear_to_CurrentYear()
                    .Search(expectedCount)
                    ;
            }

            [Test][Retry(2)]
            public void Given_Bosque_County_and_Must_owe_in__current_tax_year_and_Cannot_owe_any_taxes_before_2012___should_return_correct_results()
            {
                var query = GetDefaultQueryModelForJurisdiction(GetJurisdiction(_bosqueData));
                var initialCount = GetOwnerResultCount(query);
                initialCount.ShouldBeGreaterThan(0);
                query.MustOweIn = IoCUtility.GetInstance<ISystemService>().CurrentDateTime.GetCurrentTaxYear();
                const int cannotOweAnyTaxesBefore = 2012;
                query.CannotOweAnyTaxesBefore = cannotOweAnyTaxesBefore;
                var expectedCount = GetOwnerResultCount(query);
                expectedCount.ShouldNotBeEqualTo(0);
                expectedCount.ShouldBeLessThan(initialCount);

                Start
                    .OnHomePage().Menu().Accounts().SubstantialList()
                    .ByOwner()
                    .SelectJurisdiction("Bosque County")
                    .Search(initialCount)
                    .SetMustHaveTaxYear_to_CurrentYear()
                    .SetCantHaveTaxesBefore(cannotOweAnyTaxesBefore)
                    .Search(expectedCount)
                    ;
            }

            [Test][Retry(2)]
            public void Given_Bowie_CAD_and_exclude_Over_65_Deferral_is_checked__should_return_at_least_1_owner()
            {
                var jurisdiction = GetJurisdiction(_bowieData);
                var query = GetDefaultQueryModelForJurisdiction(jurisdiction);
                query.ExcludedHoldKeys.Add("Over65Deferral");
                var expectedCount = GetOwnerResultCount(query);
                expectedCount.ShouldBeGreaterThan(0);

                Start
                    .OnHomePage().Menu().Accounts().SubstantialList()
                    .ByOwner()
                    .SelectJurisdiction(jurisdiction.ContractSortName)
                    .Exclude_Over_65_Deferral()
                    .Search(expectedCount);
            }
        }
    }
}