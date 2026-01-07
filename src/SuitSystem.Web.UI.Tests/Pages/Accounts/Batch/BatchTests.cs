using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;

using FluentAssert;

using FluentBrowserAutomation;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Web.Actions;
using SuitSystem.Web.UI.Tests.UITestSetUp;
using SuitSystem.Web.UI.Tests.Wrappers;
using SuitSystem.Web.UI.Tests.Wrappers.Extensions;

namespace SuitSystem.Web.UI.Tests.Pages.Accounts.Batch
{
    [UsedImplicitly]
    public class BatchTests
    {
        [TestFixture]
        public class Batch_description : BrowserTestBase
        {
            [Test][Retry(2)]
            public void Should_be_able_to_change_the_description_of_a_batch()
            {
                Start
                    .OnHomePage()
                    .Menu()
                    .Batches()
                    .AddNewBatch()
                    .UiState(
                        x => BatchEditPageWrapper.Controls.EditBatchData(x).Click(),
                        x => BatchEditPageWrapper.Controls.Description(x).SetTo("Bob"),
                        x => BatchEditPageWrapper.Controls.SaveBatchData(x).Click(),
                        x => x.get_success_message_angular("Batch was successfully updated."),
                        x => BatchEditPageWrapper.Controls.EditBatchData(x).Click(),
                        x => BatchEditPageWrapper.Controls.Description(x).Text().ShouldBeEqualTo("Bob")
                    );
            }
        }

        [TestFixture]
        public class Batch_details : BrowserTestBase
        {
            protected override void BeforeFirstTest()
            {
                base.BeforeFirstTest();
                PreserveRavenDb = true;
                EnterprisePropertyAccountData.Populate("BosqueDataload.data");
            }

            [Test][Retry(2)]
            public void Should_be_able_to_navigate_to_batch_details_page_and_back_to_list_page()
            {
                var batchName = Guid.NewGuid().ToString().Substring(0, 29);

                Start
                    .OnHomePage()
                    .Menu()
                    .Batches()
                    .AddNewBatch(batchName)
                    .AddFromEnterpriseSearch()
                    .AddPropertyAccountToBatch("Bosque County", AddToBatchAngular.AccountWasAddedToYourBatchMessage, "John", count:31)
                    .ReturnToBatches()
                    .EditBatch(batchName)
                    .ReturnToBatches();
            }

            [Test][Retry(2)]
            public void Should_be_able_to_view_a_batch_with_more_than_30_Properties()
            {
                Start
                    .OnHomePage()
                    .Menu()
                    .Batches()
                    .AddNewBatch()
                    .AddFromEnterpriseSearch()
                    .AddPropertyAccountToBatch("Bosque County", AddToBatchAngular.AccountWasAddedToYourBatchMessage, "John", count:31);
            }

            [Test][Retry(2)]
            public void Should_include_the_account_number()
            {
                const string accountNumber = "R17556";
                Start
                    .OnHomePage()
                    .Menu()
                    .Batches()
                    .AddNewBatch()
                    .AddFromEnterpriseSearch()
                    .AddPropertyAccountToBatch("Bosque County", AddToBatchAngular.AccountWasAddedToYourBatchMessage, accountNumber:accountNumber)
                    .UiState(
                        x => new ManualResetEvent(false).WaitOne(TimeSpan.FromMilliseconds(2000)),
                        x => x.WaitUntil(y => BatchEditPageWrapper.Controls.AccountList(y).Exists().IsTrue, errorMessage:"waiting for list to show"),
                        x => BatchEditPageWrapper.Controls.AccountList(x).Rows().First().Text().Contains(accountNumber).ShouldBeTrue()
                    );
            }
        }

        [TestFixture]
        public class Batch_download_tests : BrowserTestBase
        {
            const string AccountNumber = "R17556";
            const string CountyName = "Bosque County";

            protected override void BeforeFirstTest()
            {
                base.BeforeFirstTest();
                PreserveRavenDb = true;
                EnterprisePropertyAccountData.Populate("BosqueDataload.data");
            }

            [Test][Retry(2)]
            public void Given_accounts_are_NOT_selected__Should_be_able_to_download__to_Excel()
            {
                Start
                    .OnHomePage()
                    .Menu()
                    .Batches()
                    .AddNewBatch()
                    .AddFromEnterpriseSearch()
                    .AddPropertyAccountToBatch(CountyName, AddToBatchAngular.AccountWasAddedToYourBatchMessage, accountNumber:AccountNumber)
                    .Show_download_menu()
                    .Download_toExcel()
                    ;
            }

            [Test][Retry(2)]
            public void Given_accounts_are_NOT_selected__Should_be_able_to_download__to_Word()
            {
                Start
                    .OnHomePage()
                    .Menu()
                    .Batches()
                    .AddNewBatch()
                    .AddFromEnterpriseSearch()
                    .AddPropertyAccountToBatch(CountyName, AddToBatchAngular.AccountWasAddedToYourBatchMessage, accountNumber:AccountNumber)
                    .Show_download_menu()
                    .Download_toWord()
                    ;
            }

            [Test][Retry(2)]
            public void Given_accounts_are_NOT_selected__Should_NOT_be_able_to_download__delinquent_tax_statement()
            {
                Start
                    .OnHomePage()
                    .Menu()
                    .Batches()
                    .AddNewBatch()
                    .AddFromEnterpriseSearch()
                    .AddPropertyAccountToBatch(CountyName, AddToBatchAngular.AccountWasAddedToYourBatchMessage, accountNumber:AccountNumber)
                    .Show_download_menu()
                    .UiState(
                        x => BatchEditPageWrapper.Controls.DownloadDelinquentTaxStatement(x).IsVisible().ShouldBeFalse()
                    )
                    ;
            }

            [Test][Retry(2)]
            public void Given_accounts_are_NOT_selected__Should_NOT_be_able_to_download__worksheet()
            {
                Start
                    .OnHomePage()
                    .Menu()
                    .Batches()
                    .AddNewBatch()
                    .AddFromEnterpriseSearch()
                    .AddPropertyAccountToBatch(CountyName, AddToBatchAngular.AccountWasAddedToYourBatchMessage, accountNumber:AccountNumber)
                    .Show_download_menu()
                    .UiState(
                        x => BatchEditPageWrapper.Controls.DownloadWorksheet(x).IsVisible().ShouldBeFalse()
                    )
                    ;
            }

            [Test][Retry(2)]
            public void Given_all_accounts_are_selected__Should_be_able_to_download__delinquent_tax_statement()
            {
                Start
                    .OnHomePage()
                    .Menu()
                    .Batches()
                    .AddNewBatch()
                    .AddFromEnterpriseSearch()
                    .AddPropertyAccountToBatch(CountyName, AddToBatchAngular.AccountWasAddedToYourBatchMessage, accountNumber:AccountNumber)
                    .UiState(
                        x => BatchEditPageWrapper.Controls.SelectAll(x).CheckIt()
                    )
                    .Show_download_menu()
                    .Download_DelinquentTaxStatement()
                    ;
            }

            [Test][Retry(2)]
            public void Given_all_accounts_are_selected__Should_be_able_to_download__to_Excel()
            {
                Start
                    .OnHomePage()
                    .Menu()
                    .Batches()
                    .AddNewBatch()
                    .AddFromEnterpriseSearch()
                    .AddPropertyAccountToBatch(CountyName, AddToBatchAngular.AccountWasAddedToYourBatchMessage, accountNumber:AccountNumber)
                    .UiState(
                        x => BatchEditPageWrapper.Controls.SelectAll(x).CheckIt()
                    )
                    .Show_download_menu()
                    .Download_toExcel()
                    ;
            }

            [Test][Retry(2)]
            public void Given_all_accounts_are_selected__Should_be_able_to_download__to_Word()
            {
                Start
                    .OnHomePage()
                    .Menu()
                    .Batches()
                    .AddNewBatch()
                    .AddFromEnterpriseSearch()
                    .AddPropertyAccountToBatch(CountyName, AddToBatchAngular.AccountWasAddedToYourBatchMessage, accountNumber:AccountNumber)
                    .UiState(
                        x => BatchEditPageWrapper.Controls.SelectAll(x).CheckIt()
                    )
                    .Show_download_menu()
                    .Download_toWord()
                    ;
            }

            [Test][Retry(2)]
            public void Given_all_accounts_are_selected__Should_be_able_to_download__worksheet()
            {
                Start
                    .OnHomePage()
                    .Menu()
                    .Batches()
                    .AddNewBatch()
                    .AddFromEnterpriseSearch()
                    .AddPropertyAccountToBatch(CountyName, AddToBatchAngular.AccountWasAddedToYourBatchMessage, accountNumber:AccountNumber)
                    .UiState(
                        x => BatchEditPageWrapper.Controls.SelectAll(x).CheckIt()
                    )
                    .Show_download_menu()
                    .Download_Worksheet()
                    ;
            }

            [Test][Retry(2)]
            public void Given_one_account_is_selected__Should_be_able_to_download__delinquent_tax_statement()
            {
                Start
                    .OnHomePage()
                    .Menu()
                    .Batches()
                    .AddNewBatch()
                    .AddFromEnterpriseSearch()
                    .AddPropertyAccountToBatch(CountyName, AddToBatchAngular.AccountWasAddedToYourBatchMessage, "Jones", count:3)
                    .UiState(x =>
                    {
                        x.WaitUntil(y => BatchEditPageWrapper.Controls.AccountList(y).Rows().Any());
                        x.CheckBoxesWithName("property_accounts").First().CheckIt();
                    })
                    .Show_download_menu()
                    .Download_DelinquentTaxStatement()
                    ;
            }

            [Test][Retry(2)]
            public void Given_one_account_is_selected__Should_be_able_to_download__to_Excel()
            {
                Start
                    .OnHomePage()
                    .Menu()
                    .Batches()
                    .AddNewBatch()
                    .AddFromEnterpriseSearch()
                    .AddPropertyAccountToBatch(CountyName, AddToBatchAngular.AccountWasAddedToYourBatchMessage, "Jones", count:3)
                    .UiState(x =>
                    {
                        x.WaitUntil(y => BatchEditPageWrapper.Controls.AccountList(y).Rows().Any());
                        x.CheckBoxesWithName("property_accounts").First().CheckIt();
                    })
                    .Show_download_menu()
                    .Download_toExcel()
                    ;
            }

            [Test][Retry(2)]
            public void Given_one_account_is_selected__Should_be_able_to_download__to_Word()
            {
                Start
                    .OnHomePage()
                    .Menu()
                    .Batches()
                    .AddNewBatch()
                    .AddFromEnterpriseSearch()
                    .AddPropertyAccountToBatch(CountyName, AddToBatchAngular.AccountWasAddedToYourBatchMessage, "Jones", count:3)
                    .UiState(x =>
                    {
                        x.WaitUntil(y => BatchEditPageWrapper.Controls.AccountList(y).Rows().Any());
                        x.CheckBoxesWithName("property_accounts").First().CheckIt();
                    })
                    .Show_download_menu()
                    .Download_toWord()
                    ;
            }

            [Test][Retry(2)]
            public void Given_one_account_is_selected__Should_be_able_to_download__worksheet()
            {
                Start
                    .OnHomePage()
                    .Menu()
                    .Batches()
                    .AddNewBatch()
                    .AddFromEnterpriseSearch()
                    .AddPropertyAccountToBatch(CountyName, AddToBatchAngular.AccountWasAddedToYourBatchMessage, "Jones", count:3)
                    .UiState(x =>
                    {
                        x.WaitUntil(y => BatchEditPageWrapper.Controls.AccountList(y).Rows().Any());
                        x.CheckBoxesWithName("property_accounts").First().CheckIt();
                    })
                    .Show_download_menu()
                    .Download_Worksheet()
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
        public class Batch_name : BrowserTestBase
        {
            [Test][Retry(2)]
            public void Should_be_able_to_change_the_name_of_a_batch()
            {
                Start
                    .OnHomePage()
                    .Menu()
                    .Batches()
                    .AddNewBatch()
                    .UiState(
                        x => BatchEditPageWrapper.Controls.EditBatchData(x).Click(),
                        x => BatchEditPageWrapper.Controls.Name(x).SetTo("Bob"),
                        x => BatchEditPageWrapper.Controls.SaveBatchData(x).Click(),
                        x => x.get_success_message_angular("Batch was successfully updated.")
                    );
            }
        }

        [TestFixture]
        public class Create_suit_from_batch : BrowserTestBase
        {
            protected override void BeforeFirstTest()
            {
                base.BeforeFirstTest();
                PreserveRavenDb = true;
                EnterprisePropertyAccountData.Populate("BosqueDataload.data");
            }

            [Test][Retry(2)]
            public void CreateSuitFromBatch()
            {
                Start
                    .OnHomePage()
                    .Menu()
                    .Batches()
                    .AddNewBatch()
                    .AddFromEnterpriseSearch()
                    .AddPropertyAccountToBatch("Bosque County", AddToBatchAngular.AccountWasAddedToYourBatchMessage, "John")
                    .CreateCase(SuitType.Suit)
                    .UiState(
                        x => x.get_save_success_message_angular<Core.Domain.Case>()
                    )
                    .ReturnToCaseDetail()
                    .NavigateToCaseHistory()
                    .ListEvents(1,
                        new List<string>
                        {
                            SuitCaseEventType.CaseCreated.Description
                        },
                        () => { });
            }
        }

        [TestFixture]
        public class Reorder_property_accounts : BrowserTestBase
        {
            protected override void BeforeFirstTest()
            {
                base.BeforeFirstTest();
                PreserveRavenDb = true;
                EnterprisePropertyAccountData.Populate("BosqueDataload.data");
            }

            [Test][Retry(2)]
            public void When_property_accounts_are_added__the_accounts_order_should_persist()
            {
                string[] itemIdsInOrder;
                string[] expected = null;
                Start
                    .OnHomePage()
                    .Menu()
                    .Batches()
                    .AddNewBatch()
                    .AddFromEnterpriseSearch()
                    .AddPropertyAccountToBatch("Bosque County", AddToBatchAngular.AccountsWereAddedToYourBatchMessage, "John", count:3)
                    .UiState(x =>
                    {
                        x.WaitUntil(y =>
                        {
                            var listItems = BatchEditPageWrapper.Controls.AccountList(x).Rows().ToList();
                            return listItems.Count == 3;
                        });
                        x.WaitUntil(y => y.CheckBoxesWithName("property_accounts").Any());
                        itemIdsInOrder = x.CheckBoxesWithName("property_accounts").Select(item => item.Id).ToArray();
                        x.WaitUntil(y =>
                            {
                                x.WaitUntil(z =>
                                {
                                    var itemsAfter = BatchEditPageWrapper.Controls.AccountList(x).Rows().ToList();
                                    return itemsAfter.Count == 3;
                                });
                                var checkBoxesWithName = y.CheckBoxesWithName("property_accounts");
                                expected = checkBoxesWithName.Select(item => item.Element.GetAttribute("data-id")).ToArray();
                                if (!expected.Any())
                                {
                                    return false;
                                }

                                var lastAfter = expected.First();
                                return lastAfter != itemIdsInOrder.First();
                            },
                            errorMessage:"wait for batch property accounts to change");
                    })
                    .AddFromEnterpriseSearch()
                    .AddPropertyAccountToBatch("Bosque County", AddToBatchAngular.AccountWasAddedToYourBatchMessage, "Allen")
                    .UiState(x =>
                    {
                        x.WaitForSpinnerToHide();
                        x.WaitUntil(y =>
                        {
                            var listItems = BatchEditPageWrapper.Controls.AccountList(x).Rows().ToList();
                            return listItems.Count == 4;
                        });
                        var idsInOrder = x.CheckBoxesWithName("property_accounts").Select(item => item?.Element?.GetAttribute("data-id")).ToArray();
                        idsInOrder.Take(idsInOrder.Length - 1).ShouldContainAllInOrder(expected);
                    });
            }

            [Test][Retry(2)]
            public void When_property_accounts_are_reordered__the_changes_should_persist()
            {
                var accountNumber = "";

                Start
                    .OnHomePage()
                    .Menu()
                    .Batches()
                    .AddNewBatch()
                    .AddFromEnterpriseSearch()
                    .AddPropertyAccountToBatch("Bosque County", AddToBatchAngular.AccountsWereAddedToYourBatchMessage, "John", count:3)
                    .UiState(
                        x => x.WaitUntil(y => BatchEditPageWrapper.Controls.AccountList(y).Exists().IsTrue, errorMessage:"waiting for list to show"),
                        x => x.WaitUntil(y => BatchEditPageWrapper.Controls.AccountList(y).Rows().Any(), errorMessage:"waiting for list to populate"),
                        x => x.WaitUntil(y => y.DivWithId("searchPropertyAccounts").IsVisible().IsFalse),
                        x => accountNumber = x.SpansWithClassName("accountNumber").First().Text(),
                        x => x.Page().ScrollToBottom(),
                        x => x.WaitForPendingRequests(),
                        x => x.SpansWithClassName("move-down").First().Click(),
                        x => x.get_success_message_angular("Property accounts were successfully re-ordered."),
                        x => x.WaitUntil(y => ((string)y.SpansWithClassName("accountNumber").Skip(1).First().Text()).Contains(accountNumber))
                    );
            }
        }

        [TestFixture]
        public class Retain_search_terms : BrowserTestBase
        {
            protected override void BeforeFirstTest()
            {
                base.BeforeFirstTest();
                PreserveRavenDb = true;
                EnterprisePropertyAccountData.Populate("BosqueDataload.data");
            }

            [Test][Retry(2)]
            public void Given_a_county_is_selected_and_Cancel_is_clicked_and_Search_is_reentered__should_retain_the_selected_county()
            {
                Start
                    .OnHomePage().Menu().Batches()
                    .AddNewBatch()
                    .AddFromEnterpriseSearch()
                    .UiState(
                        x => x.InputWithLabel("Jurisdiction:").SetTo("Williamson County")
                    )
                    .CancelReturnsToBatch()
                    .AddFromEnterpriseSearch()
                    .UiState(
                        x => x.InputWithLabel("Jurisdiction:").SelectedOptionShouldBeEqualTo("Williamson County")
                    );
            }
        }

        [TestFixture]
        public class When_a_property_account_is_added_to_a_Batch_from_Enterprise_search : BrowserTestBase
        {
            protected override void BeforeFirstTest()
            {
                base.BeforeFirstTest();
                PreserveRavenDb = true;
                EnterprisePropertyAccountData.Populate("BosqueDataload.data");
            }

            [Test][Retry(2)]
            public void Should_retain_the_selected_jurisdiction()
            {
                const string accountNumber = "R17556";
                const string countyName = "Bosque County";
                Start
                    .OnHomePage()
                    .Menu()
                    .Batches()
                    .AddNewBatch()
                    .AddFromEnterpriseSearch()
                    .AddPropertyAccountToBatch(countyName, AddToBatchAngular.AccountWasAddedToYourBatchMessage, accountNumber:accountNumber)
                    .UiState(
                        x => new ManualResetEvent(false).WaitOne(TimeSpan.FromSeconds(1)),
                        x => x.WaitUntil(y => BatchEditPageWrapper.Controls.AccountList(y).Exists().IsTrue, errorMessage:"waiting for list to show"),
                        x => BatchEditPageWrapper.Controls.AccountList(x).Rows().First().Text().Contains(accountNumber).ShouldBeTrue()
                    )
                    .AddFromEnterpriseSearch()
                    .UiState(
                        x => x.DropDownListWithLabel("Jurisdiction:").SelectedOptionShouldBeEqualTo(countyName)
                    );
            }
        }

        [TestFixture]
        public class When_asked_to_add_accounts_in_a_batch_to_another_batch : BrowserTestBase
        {
            protected override void BeforeEachTest()
            {
                base.BeforeEachTest();
                EnterprisePropertyAccountData.Populate("BosqueDataload.data");
            }

            [Test][Retry(2)]
            public void Given_there_are_no_other_batches__should_remind_user_to_create_one_first()
            {
                const string countyName = "Bosque County";

                Start
                    .OnHomePage()
                    .Menu()
                    .Batches()
                    .AddNewBatch()
                    .AddFromEnterpriseSearch()
                    .AddPropertyAccountToBatch(countyName, AddToBatchAngular.AccountWasAddedToYourBatchMessage, "John", count:2)
                    .UiState(
                        x => new ManualResetEvent(false).WaitOne(TimeSpan.FromMilliseconds(1000)),
                        x => x.WaitUntil(y => BatchEditPageWrapper.Controls.AccountList(y).Exists().IsTrue, errorMessage:"waiting for list to show")
                    )
                    .SelectAll()
                    .UiState(
                        x => x.NavigationControlWithId("btnAddToBatch").ShouldNotBeVisible()
                    );
            }
        }

        [TestFixture]
        public class When_the_last_property_account_is_deleted_from_the_batch : BrowserTestBase
        {
            protected override void BeforeFirstTest()
            {
                base.BeforeFirstTest();
                PreserveRavenDb = true;
                EnterprisePropertyAccountData.Populate("BosqueDataload.data");
            }

            [Test][Retry(2)]
            public void Should_retain_the_batch()
            {
                const string accountNumber = "R17556";
                const string countyName = "Bosque County";
                Start
                    .OnHomePage()
                    .Menu()
                    .Batches()
                    .AddNewBatch()
                    .AddFromEnterpriseSearch()
                    .AddPropertyAccountToBatch(countyName, AddToBatchAngular.AccountWasAddedToYourBatchMessage, accountNumber:accountNumber)
                    .UiState(
                        x => new ManualResetEvent(false).WaitOne(TimeSpan.FromMilliseconds(1000)),
                        x => x.WaitUntil(y => BatchEditPageWrapper.Controls.AccountList(y).Exists().IsTrue, errorMessage:"waiting for list to show"),
                        x => BatchEditPageWrapper.Controls.AccountList(x).Rows().First().Text().Contains(accountNumber).ShouldBeTrue()
                    )
                    .SelectAll()
                    .DeleteSelectedPropertyAccounts();
            }
        }
    }
}