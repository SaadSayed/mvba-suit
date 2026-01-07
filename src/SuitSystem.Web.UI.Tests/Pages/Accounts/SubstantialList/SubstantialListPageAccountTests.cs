using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;

using FluentAssert;

using FluentBrowserAutomation;

using JetBrains.Annotations;

using MediatR;

using MvbaCore.Services;

using NUnit.Framework;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Common.Messaging.SuitSystem.Messages;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service;
using SuitSystem.Core.Utilities.Json;
using SuitSystem.Core.Web.Actions.Account.Mediator;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.UI.Tests.UITestSetUp;
using SuitSystem.Web.UI.Tests.Wrappers;
using SuitSystem.Web.UI.Tests.Wrappers.Extensions;

using Jurisdiction = SuitSystem.Core.Domain.Jurisdiction;

namespace SuitSystem.Web.UI.Tests.Pages.Accounts.SubstantialList
{
    [UsedImplicitly]
    public class SubstantialListPageAccountTests
    {
        private static int GetAccountResultCount(SubstantialListQueryModel query)
        {
            var controllerService = IoCUtility.GetInstance<GetPropertyAccountsForSearchAngular>();
            var result = controllerService.Get(query, null);
            return result.TotalCount;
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
            var (queryModel, queryModelAlert) = mediator.Send(new TryGetSubstantialListQueryModelFromSubstantialListRequestModelOrAlert.Request(defaultRequest)).Result;
            if (queryModel is null)
            {
                Assert.Fail(queryModelAlert.Text);
            }

            return queryModel;
        }

        private static Jurisdiction GetJurisdiction(IEnumerable<PropertyAccount> accounts)
        {
            var jurisdictionKey = accounts.First().JurisdictionKey;
            var mediator = IoCUtility.GetInstance<IMediator>();
            var jurisdiction = mediator.GetJurisdiction(jurisdictionKey);
            return jurisdiction;
        }

        private static PropertyAccountSearchResponseModel GetMatchingAccounts(SubstantialListQueryModel query)
        {
            var controllerService = IoCUtility.GetInstance<GetPropertyAccountsForSearchAngular>();
            var result = controllerService.Get(query, null);
            return result;
        }

        [TestFixture]
        public class SubstantialList_account_download_tests : BrowserTestBase
        {
            protected override void BeforeEachTest()
            {
                base.BeforeEachTest();
                EnterprisePropertyAccountData.Populate("BosqueDataload.data");
            }

            [Test][Retry(2)]
            public void Given_an_account_is_selected__Should_be_able_to_download__DelinquentTaxStatement()
            {
                Start
                    .OnHomePage().Menu().Accounts().SubstantialList()
                    .SelectJurisdiction("Bosque County")
                    .Search()
                    .CheckFirst()
                    .Show_download_menu()
                    .Download_Selected_DelinquentTaxStatement()
                    ;
            }

            [Test][Retry(2)]
            public void Given_an_account_is_selected__Should_be_able_to_download__to_Excel()
            {
                Start
                    .OnHomePage().Menu().Accounts().SubstantialList()
                    .SelectJurisdiction("Bosque County")
                    .Search()
                    .CheckFirst()
                    .Show_download_menu()
                    .Download_toExcel()
                    ;
            }

            [Test][Retry(2)]
            public void Given_an_account_is_selected__Should_be_able_to_download__Worksheet()
            {
                Start
                    .OnHomePage().Menu().Accounts().SubstantialList()
                    .SelectJurisdiction("Bosque County")
                    .Search()
                    .CheckFirst()
                    .Show_download_menu()
                    .Download_Worksheet()
                    ;
            }

            [Test][Retry(2)]
            public void Given_an_account_is_selected__Should_be_able_to_download_selected_to_Word()
            {
                Start
                    .OnHomePage().Menu().Accounts().SubstantialList()
                    .SelectJurisdiction("Bosque County")
                    .Search()
                    .CheckFirst()
                    .Show_download_menu()
                    .Download_selected_accounts_toWord()
                    ;
            }

            [Test][Retry(2)]
            public void Given_an_account_is_selected__Should_NOT_be_able_to_download_all_to_Word()
            {
                Start
                    .OnHomePage().Menu().Accounts().SubstantialList()
                    .SelectJurisdiction("Bosque County")
                    .Search()
                    .CheckFirst()
                    .Show_download_menu()
                    .UiState(
                        x => SubstantialListPageWrapper.Controls.DownloadToWord_All_Accounts(x).IsVisible().ShouldBeFalse()
                    )
                    ;
            }

            [Test][Retry(2)]
            public void Given_Jurisdiction_is_Selected_AND_searched_and_no_accounts_are_selected__Should_be_able_to_download__to_Excel()
            {
                Start
                    .OnHomePage().Menu().Accounts().SubstantialList()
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
                    .SelectJurisdiction("Bosque County")
                    .Search()
                    .Show_download_menu()
                    .Download_all_accounts_toWord()
                    ;
            }

            [Test][Retry(2)]
            public void Given_Jurisdiction_is_Selected_AND_searched_and_no_accounts_are_selected__Should_NOT_be_able_to_download__DelinquentTaxStatement()
            {
                Start
                    .OnHomePage().Menu().Accounts().SubstantialList()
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
                    .SelectJurisdiction("Bosque County")
                    .Search()
                    .Show_download_menu()
                    .UiState(
                        x => SubstantialListPageWrapper.Controls.DownloadToWord_Selected_Accounts(x).IsVisible().ShouldBeFalse()
                    )
                    ;
            }

            [Test][Retry(2)]
            public void Given_Jurisdiction_is_Selected_but_not_searched__Should_be_able_to_download__to_Excel()
            {
                Start
                    .OnHomePage().Menu().Accounts().SubstantialList()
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
                    .SelectJurisdiction("Bosque County")
                    .Show_download_menu()
                    .Download_all_accounts_toWord()
                    ;
            }

            [Test][Retry(2)]
            public void Given_Jurisdiction_is_Selected_but_not_searched__Should_NOT_be_able_to_download__DelinquentTaxStatement()
            {
                Start
                    .OnHomePage().Menu().Accounts().SubstantialList()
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
                    .SelectJurisdiction("Bosque County")
                    .Show_download_menu()
                    .UiState(
                        x => SubstantialListPageWrapper.Controls.DownloadToWord_Selected_Accounts(x).IsVisible().ShouldBeFalse()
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
        public class When_asked_to_Search_by_Property_Account : BrowserTestBase
        {
            private IList<PropertyAccount> _bosqueData;
            private IList<PropertyAccount> _andersonData;

            protected override void BeforeEachTest()
            {
                base.BeforeEachTest();
                _bosqueData = EnterprisePropertyAccountData.Populate("BosqueDataload.data");
                EnterprisePropertyAccountData.Populate(); // bowie
                _andersonData = EnterprisePropertyAccountData.Populate("AndersonDataload.data");
            }

            [Test][Retry(2)]
            public void Given_Anderson_County_and_Attorney_Fees_is_not_checked__should_return_correct_results()
            {
                var query = GetDefaultQueryModelForJurisdiction(GetJurisdiction(_andersonData));
                query.AccountsWithNoAttorneyFees = Option_IncludeExclude.Include;
                var accounts = GetMatchingAccounts(query);
                var expectedCount = accounts.TotalCount;
                expectedCount.ShouldBeGreaterThan(0);
                var account = accounts.List.First();
                var name = account.OwnerName;
                var baseTax = account.BaseTax;
                var yearsDue = account.YearsDue;
                var totalDue = account.TotalDue;

                Start
                    .OnHomePage().Menu().Accounts().SubstantialList()
                    .SelectJurisdiction("Anderson County")
                    .UiState(x => SubstantialListPageWrapper.Controls.AttorneyFees(x).UncheckIt())
                    .Search(expectedCount)
                    .UiState(
                        x =>
                        {
                            var rows = x.DivsWithClassName("property-acount-by-jurisdiction-row").ToList();
                            rows.Any(y => y.Text().Contains(name).IsTrue).ShouldBeTrue();
                            x.SpansWithClassName("baseTax").First().ShouldContainText(baseTax.ToString("C2"));
                            x.SpansWithClassName("yearsDue").First().ShouldContainText(yearsDue);
                            x.SpansWithClassName("totalDue").First().ShouldContainText(totalDue.ToString("C2"));
                        }
                    );
            }

            [Test][Retry(2)]
            public void Given_Anderson_County_and_Attorney_Fees_is_not_checked_and_Not_Delinquent_is_not_checked__should_return_correct_results()
            {
                var query = GetDefaultQueryModelForJurisdiction(GetJurisdiction(_andersonData));
                query.AccountsWithNoAttorneyFees = Option_IncludeExclude.Include;
                query.NonDelinquent = Option_IncludeExclude.Include;
                var accounts = GetMatchingAccounts(query);
                var expectedCount = accounts.TotalCount;
                expectedCount.ShouldBeGreaterThan(0);
                var account = accounts.List.First();
                var name = account.OwnerName;
                var baseTax = account.BaseTax;
                var yearsDue = account.YearsDue;
                var totalDue = account.TotalDue;

                Start
                    .OnHomePage().Menu().Accounts().SubstantialList()
                    .SelectJurisdiction("Anderson County")
                    .UiState(x => SubstantialListPageWrapper.Controls.AttorneyFees(x).UncheckIt())
                    .UiState(x => SubstantialListPageWrapper.Controls.NonDelinquent(x).UncheckIt())
                    .Search(expectedCount)
                    .UiState(
                        x =>
                        {
                            var rows = x.DivsWithClassName("property-acount-by-jurisdiction-row").ToList();
                            rows.Any(y => y.Text().Contains(name).IsTrue).ShouldBeTrue();
                            x.SpansWithClassName("baseTax").First().ShouldContainText(baseTax.ToString("C2"));
                            x.SpansWithClassName("yearsDue").First().ShouldContainText(yearsDue);
                            x.SpansWithClassName("totalDue").First().ShouldContainText(totalDue.ToString("C2"));
                        }
                    );
            }

            [Test][Retry(2)]
            public void Given_Anderson_County_and_Attorney_Fees_is_not_checked_and_Not_Delinquent_is_not_checked_and_Oil_is_not_checked__should_return_correct_results()
            {
                var query = GetDefaultQueryModelForJurisdiction(GetJurisdiction(_andersonData));
                query.AccountsWithNoAttorneyFees = Option_IncludeExclude.Include;
                query.NonDelinquent = Option_IncludeExclude.Include;
                query.PropertyTypes.Remove("oil").ShouldBeTrue();
                var accounts = GetMatchingAccounts(query);
                var expectedCount = accounts.TotalCount;
                expectedCount.ShouldBeGreaterThan(0);
                var account = accounts.List.First();
                var name = account.OwnerName;

                Start
                    .OnHomePage().Menu().Accounts().SubstantialList()
                    .SelectJurisdiction("Anderson County")
                    .UiState(x => SubstantialListPageWrapper.Controls.AttorneyFees(x).UncheckIt())
                    .UiState(x => SubstantialListPageWrapper.Controls.NonDelinquent(x).UncheckIt())
                    .UiState(x => SubstantialListPageWrapper.Controls.Oil(x).Click())
                    .UiState(x => SubstantialListPageWrapper.Controls.Oil(x).Text.ShouldBeEqualTo("X"))
                    .Search(expectedCount)
                    .UiState(
                        x =>
                        {
                            var rows = x.DivsWithClassName("property-acount-by-jurisdiction-row").ToList();
                            rows.Any(y => y.Text().Contains(name).IsTrue).ShouldBeTrue();
                        }
                    );
            }

            [Test][Retry(2)]
            public void Given_Bosque_County_and_Cannot_owe_any_taxes_before_2012__should_return_correct_results()
            {
                const int cannotOweAnyTaxesBefore = 2012;
                var query = GetDefaultQueryModelForJurisdiction(GetJurisdiction(_bosqueData));
                var initialCount = GetAccountResultCount(query);
                initialCount.ShouldBeGreaterThan(0);
                query.CannotOweAnyTaxesBefore = cannotOweAnyTaxesBefore;
                var expectedCount = GetAccountResultCount(query);
                expectedCount.ShouldBeGreaterThan(0);
                expectedCount.ShouldBeLessThan(initialCount);

                Start
                    .OnHomePage().Menu().Accounts().SubstantialList()
                    .SelectJurisdiction("Bosque County")
                    .Search(initialCount)
                    .SetCantHaveTaxesBefore(cannotOweAnyTaxesBefore)
                    .Search(expectedCount)
                    ;
            }

            [Test][Retry(2)]
            public void Given_Bosque_County_and_Cannot_owe_any_taxes_after_2012__should_return_correct_results()
            {
                WithIsAdminPermission();
                const int cannotOweAnyTaxesAfter = 2012;
                var query = GetDefaultQueryModelForJurisdiction(GetJurisdiction(_bosqueData));
                var initialCount = GetAccountResultCount(query);
                initialCount.ShouldBeGreaterThan(0);
                query.CannotOweAnyTaxesAfter = cannotOweAnyTaxesAfter;
                var expectedCount = GetAccountResultCount(query);
                expectedCount.ShouldBeGreaterThan(0);
                expectedCount.ShouldBeLessThan(initialCount);

                Start
                    .OnHomePage().Menu().Accounts().SubstantialList()
                    .SelectJurisdiction("Bosque County")
                    .Search(initialCount)
                    .SetCantHaveTaxesAfter(cannotOweAnyTaxesAfter)
                    .Search(expectedCount)
                    ;
            }

            [Test][Retry(2)]
            public void Given_Bosque_County_and_MostRecentTaxesMustBeAfter_2012__should_return_correct_results()
            {
                WithIsAdminPermission();
                const int mostRecentTaxesMustBeAfter = 2012;
                var query = GetDefaultQueryModelForJurisdiction(GetJurisdiction(_bosqueData));
                var initialCount = GetAccountResultCount(query);
                initialCount.ShouldBeGreaterThan(0);
                query.MostRecentTaxesMustBeAfter = mostRecentTaxesMustBeAfter;
                var expectedCount = GetAccountResultCount(query);
                expectedCount.ShouldBeGreaterThan(0);
                expectedCount.ShouldBeLessThan(initialCount);

                Start
                    .OnHomePage().Menu().Accounts().SubstantialList()
                    .SelectJurisdiction("Bosque County")
                    .Search(initialCount)
                    .SetMostRecentTaxesMustBeAfter(mostRecentTaxesMustBeAfter)
                    .Search(expectedCount)
                    ;
            }

            [Test][Retry(2)]
            public void Given_Bosque_County_and_RealPropertyTypeCantHaveTaxesBefore_2012__should_return_correct_results()
            {
                WithIsAdminPermission();
                const int realPropertyTypeCannotOweAnyTaxesBefore = 2012;
                var query = GetDefaultQueryModelForJurisdiction(GetJurisdiction(_bosqueData));
                var initialCount = GetAccountResultCount(query);
                initialCount.ShouldBeGreaterThan(0);
                query.RealPropertyTypeCannotOweAnyTaxesBefore = realPropertyTypeCannotOweAnyTaxesBefore;
                var expectedCount = GetAccountResultCount(query);
                expectedCount.ShouldBeGreaterThan(0);
                expectedCount.ShouldBeLessThan(initialCount);

                Start
                    .OnHomePage().Menu().Accounts().SubstantialList()
                    .SelectJurisdiction("Bosque County")
                    .Search(initialCount)
                    .SetRealPropertyTypeCantHaveTaxesBefore(realPropertyTypeCannotOweAnyTaxesBefore)
                    .Search(expectedCount)
                    ;
            }

            [Test][Retry(2)]
            public void Given_Bosque_County_and_RealPropertyTypeMostRecentTaxesMustBeAfter_2012__should_return_correct_results()
            {
                WithIsAdminPermission();
                const int realPropertyTypeMostRecentTaxesMustBeAfter = 2012;
                var query = GetDefaultQueryModelForJurisdiction(GetJurisdiction(_bosqueData));
                var initialCount = GetAccountResultCount(query);
                initialCount.ShouldBeGreaterThan(0);
                query.RealPropertyTypeMostRecentTaxesMustBeAfter = realPropertyTypeMostRecentTaxesMustBeAfter;
                var expectedCount = GetAccountResultCount(query);
                expectedCount.ShouldBeGreaterThan(0);
                expectedCount.ShouldBeLessThan(initialCount);

                Start
                    .OnHomePage().Menu().Accounts().SubstantialList()
                    .SelectJurisdiction("Bosque County")
                    .Search(initialCount)
                    .SetRealPropertyTypeMostRecentTaxesMustBeAfter(realPropertyTypeMostRecentTaxesMustBeAfter)
                    .Search(expectedCount)
                    ;
            }

            [Test][Retry(2)]
            public void Given_Bosque_County_and_PersonalPropertyTypeCantHaveTaxesBefore_2012__should_return_correct_results()
            {
                WithIsAdminPermission();
                const int personalPropertyTypeCannotOweAnyTaxesBefore = 2012;
                var query = GetDefaultQueryModelForJurisdiction(GetJurisdiction(_bosqueData));
                var initialCount = GetAccountResultCount(query);
                initialCount.ShouldBeGreaterThan(0);
                query.PersonalPropertyTypeCannotOweAnyTaxesBefore = personalPropertyTypeCannotOweAnyTaxesBefore;
                var expectedCount = GetAccountResultCount(query);
                expectedCount.ShouldBeGreaterThan(0);
                expectedCount.ShouldBeLessThan(initialCount);

                Start
                    .OnHomePage().Menu().Accounts().SubstantialList()
                    .SelectJurisdiction("Bosque County")
                    .Search(initialCount)
                    .SetPersonalPropertyTypeCantHaveTaxesBefore(personalPropertyTypeCannotOweAnyTaxesBefore)
                    .Search(expectedCount)
                    ;
            }

            [Test][Retry(2)]
            public void Given_Bosque_County_and_PersonalPropertyTypeMostRecentTaxesMustBeAfter_2012__should_return_correct_results()
            {
                WithIsAdminPermission();
                const int personalPropertyTypeMostRecentTaxesMustBeAfter = 2012;
                var query = GetDefaultQueryModelForJurisdiction(GetJurisdiction(_bosqueData));
                var initialCount = GetAccountResultCount(query);
                initialCount.ShouldBeGreaterThan(0);
                query.PersonalPropertyTypeMostRecentTaxesMustBeAfter = personalPropertyTypeMostRecentTaxesMustBeAfter;
                var expectedCount = GetAccountResultCount(query);
                expectedCount.ShouldBeGreaterThan(0);
                expectedCount.ShouldBeLessThan(initialCount);

                Start
                    .OnHomePage().Menu().Accounts().SubstantialList()
                    .SelectJurisdiction("Bosque County")
                    .Search(initialCount)
                    .SetPersonalPropertyTypeMostRecentTaxesMustBeAfter(personalPropertyTypeMostRecentTaxesMustBeAfter)
                    .Search(expectedCount)
                    ;
            }

            [Test][Retry(2)]
            public void Given_Anderson_County_and_OilPropertyTypeCantHaveTaxesBefore_2012__should_return_correct_results()
            {
                WithIsAdminPermission();
                const int oilPropertyTypeCannotOweAnyTaxesBefore = 2012;
                var query = GetDefaultQueryModelForJurisdiction(GetJurisdiction(_andersonData));
                var initialCount = GetAccountResultCount(query);
                initialCount.ShouldBeGreaterThan(0);
                query.OilPropertyTypeCannotOweAnyTaxesBefore = oilPropertyTypeCannotOweAnyTaxesBefore;
                var expectedCount = GetAccountResultCount(query);
                expectedCount.ShouldBeGreaterThan(0);
                expectedCount.ShouldBeLessThan(initialCount);

                Start
                    .OnHomePage().Menu().Accounts().SubstantialList()
                    .SelectJurisdiction("Anderson County")
                    .Search(initialCount)
                    .SetOilPropertyTypeCantHaveTaxesBefore(oilPropertyTypeCannotOweAnyTaxesBefore)
                    .Search(expectedCount)
                    ;
            }

            [Test][Retry(2)]
            public void Given_Anderson_County_and_OilPropertyTypeMostRecentTaxesMustBeAfter_2012__should_return_correct_results()
            {
                WithIsAdminPermission();
                const int oilPropertyTypeMostRecentTaxesMustBeAfter = 2012;
                var query = GetDefaultQueryModelForJurisdiction(GetJurisdiction(_andersonData));
                var initialCount = GetAccountResultCount(query);
                initialCount.ShouldBeGreaterThan(0);
                query.OilPropertyTypeMostRecentTaxesMustBeAfter = oilPropertyTypeMostRecentTaxesMustBeAfter;
                var expectedCount = GetAccountResultCount(query);
                expectedCount.ShouldBeGreaterThan(0);
                expectedCount.ShouldBeLessThan(initialCount);

                Start
                    .OnHomePage().Menu().Accounts().SubstantialList()
                    .SelectJurisdiction("Anderson County")
                    .Search(initialCount)
                    .SetOilPropertyTypeMostRecentTaxesMustBeAfter(oilPropertyTypeMostRecentTaxesMustBeAfter)
                    .Search(expectedCount)
                    ;
            }

            [Test][Retry(2)]
            public void Given_Anderson_County_and_OtherPropertyTypeCantHaveTaxesBefore_2012__should_return_correct_results()
            {
                WithIsAdminPermission();
                const int otherPropertyTypeCannotOweAnyTaxesBefore = 2012;
                var query = GetDefaultQueryModelForJurisdiction(GetJurisdiction(_andersonData));
                var initialCount = GetAccountResultCount(query);
                initialCount.ShouldBeGreaterThan(0);
                query.OtherPropertyTypeCannotOweAnyTaxesBefore = otherPropertyTypeCannotOweAnyTaxesBefore;
                var expectedCount = GetAccountResultCount(query);
                expectedCount.ShouldBeGreaterThan(0);
                expectedCount.ShouldBeLessThan(initialCount);

                Start
                    .OnHomePage().Menu().Accounts().SubstantialList()
                    .SelectJurisdiction("Anderson County")
                    .Search(initialCount)
                    .SetOtherPropertyTypeCantHaveTaxesBefore(otherPropertyTypeCannotOweAnyTaxesBefore)
                    .Search(expectedCount)
                    ;
            }

            [Test][Retry(2)]
            public void Given_Anderson_County_and_OtherPropertyTypeMostRecentTaxesMustBeAfter_2018__should_return_correct_results()
            {
                WithIsAdminPermission();
                const int otherPropertyTypeMostRecentTaxesMustBeAfter = 2018;
                var query = GetDefaultQueryModelForJurisdiction(GetJurisdiction(_andersonData));
                var initialCount = GetAccountResultCount(query);
                initialCount.ShouldBeGreaterThan(0);
                query.OtherPropertyTypeMostRecentTaxesMustBeAfter = otherPropertyTypeMostRecentTaxesMustBeAfter;
                var expectedCount = GetAccountResultCount(query);
                expectedCount.ShouldBeGreaterThan(0);
                expectedCount.ShouldBeLessThan(initialCount);

                Start
                    .OnHomePage().Menu().Accounts().SubstantialList()
                    .SelectJurisdiction("Anderson County")
                    .Search(initialCount)
                    .SetOtherPropertyTypeMostRecentTaxesMustBeAfter(otherPropertyTypeMostRecentTaxesMustBeAfter)
                    .Search(expectedCount)
                    ;
            }

            [Test][Retry(2)]
            public void Given_Anderson_County_and_UnknownPropertyTypeCantHaveTaxesBefore_2012__should_return_correct_results()
            {
                WithIsAdminPermission();
                const int unknownPropertyTypeCannotOweAnyTaxesBefore = 2012;
                var query = GetDefaultQueryModelForJurisdiction(GetJurisdiction(_andersonData));
                var initialCount = GetAccountResultCount(query);
                initialCount.ShouldBeGreaterThan(0);
                query.UnknownPropertyTypeCannotOweAnyTaxesBefore = unknownPropertyTypeCannotOweAnyTaxesBefore;
                var expectedCount = GetAccountResultCount(query);
                expectedCount.ShouldBeGreaterThan(0);
                expectedCount.ShouldBeLessThan(initialCount);

                Start
                    .OnHomePage().Menu().Accounts().SubstantialList()
                    .SelectJurisdiction("Anderson County")
                    .Search(initialCount)
                    .SetUnknownPropertyTypeCantHaveTaxesBefore(unknownPropertyTypeCannotOweAnyTaxesBefore)
                    .Search(expectedCount)
                    ;
            }

            [Test][Retry(2)]
            public void Given_Anderson_County_and_UnknownPropertyTypeMostRecentTaxesMustBeAfter_2012__should_return_correct_results()
            {
                WithIsAdminPermission();
                const int unknownPropertyTypeMostRecentTaxesMustBeAfter = 2012;
                var query = GetDefaultQueryModelForJurisdiction(GetJurisdiction(_andersonData));
                var initialCount = GetAccountResultCount(query);
                initialCount.ShouldBeGreaterThan(0);
                query.UnknownPropertyTypeMostRecentTaxesMustBeAfter = unknownPropertyTypeMostRecentTaxesMustBeAfter;
                var expectedCount = GetAccountResultCount(query);
                expectedCount.ShouldBeGreaterThan(0);
                expectedCount.ShouldBeLessThan(initialCount);

                Start
                    .OnHomePage().Menu().Accounts().SubstantialList()
                    .SelectJurisdiction("Anderson County")
                    .Search(initialCount)
                    .SetUnknownPropertyTypeMostRecentTaxesMustBeAfter(unknownPropertyTypeMostRecentTaxesMustBeAfter)
                    .Search(expectedCount)
                    ;
            }

            [Test][Retry(2)]
            public void Given_Anderson_County_and_MobileHomePropertyTypeCantHaveTaxesBefore_2012__should_return_correct_results()
            {
                WithIsAdminPermission();
                const int mobileHomePropertyTypeCannotOweAnyTaxesBefore = 2012;
                var query = GetDefaultQueryModelForJurisdiction(GetJurisdiction(_andersonData));
                var initialCount = GetAccountResultCount(query);
                initialCount.ShouldBeGreaterThan(0);
                query.MobileHomePropertyTypeCannotOweAnyTaxesBefore = mobileHomePropertyTypeCannotOweAnyTaxesBefore;
                var expectedCount = GetAccountResultCount(query);
                expectedCount.ShouldBeGreaterThan(0);
                expectedCount.ShouldBeLessThan(initialCount);

                Start
                    .OnHomePage().Menu().Accounts().SubstantialList()
                    .SelectJurisdiction("Anderson County")
                    .Search(initialCount)
                    .SetMobileHomePropertyTypeCantHaveTaxesBefore(mobileHomePropertyTypeCannotOweAnyTaxesBefore)
                    .Search(expectedCount)
                    ;
            }

            [Test][Retry(2)]
            public void Given_Anderson_County_and_MobileHomePropertyTypeMostRecentTaxesMustBeAfter_2012__should_return_correct_results()
            {
                WithIsAdminPermission();
                const int mobileHomePropertyTypeMostRecentTaxesMustBeAfter = 2012;
                var query = GetDefaultQueryModelForJurisdiction(GetJurisdiction(_andersonData));
                var initialCount = GetAccountResultCount(query);
                initialCount.ShouldBeGreaterThan(0);
                query.MobileHomePropertyTypeMostRecentTaxesMustBeAfter = mobileHomePropertyTypeMostRecentTaxesMustBeAfter;
                var expectedCount = GetAccountResultCount(query);
                expectedCount.ShouldBeGreaterThan(0);
                expectedCount.ShouldBeLessThan(initialCount);

                Start
                    .OnHomePage().Menu().Accounts().SubstantialList()
                    .SelectJurisdiction("Anderson County")
                    .Search(initialCount)
                    .SetMobileHomePropertyTypeMostRecentTaxesMustBeAfter(mobileHomePropertyTypeMostRecentTaxesMustBeAfter)
                    .Search(expectedCount)
                    ;
            }

            [Test][Retry(2)]
            public void Given_Bosque_County_and_Must_owe_in__current_tax_year___should_return_correct_results()
            {
                var mustOweIn = IoCUtility.GetInstance<ISystemService>().CurrentDateTime.GetCurrentTaxYear();
                var query = GetDefaultQueryModelForJurisdiction(GetJurisdiction(_bosqueData));
                var initialCount = GetAccountResultCount(query);
                initialCount.ShouldBeGreaterThan(0);
                query.MustOweIn = mustOweIn;
                var expectedCount = GetAccountResultCount(query);
                expectedCount.ShouldBeGreaterThan(0);
                expectedCount.ShouldBeLessThan(initialCount);

                Start
                    .OnHomePage().Menu().Accounts().SubstantialList()
                    .SelectJurisdiction("Bosque County")
                    .Search(initialCount)
                    .SetMustHaveTaxYear_to_CurrentYear()
                    .Search(expectedCount)
                    ;
            }
        }

        [TestFixture]
        public class When_given_search_results : BrowserTestBase
        {
            protected override void BeforeFirstTest()
            {
                base.BeforeFirstTest();
                PreserveRavenDb = true;
                EnterprisePropertyAccountData.Populate("BosqueDataload.data");
            }

            [Test][Retry(2)]
            public void Given_an_account_is_checked__Should_be_able_to_create_a_case_from_that_account()
            {
                Start
                    .OnHomePage().Menu().Accounts().SubstantialList()
                    .SelectJurisdiction("Bosque County")
                    .Search()
                    .CheckFirst()
                    .CreateCaseFromChecked_expect_success(SuitType.Suit);
            }
        }
    }
}