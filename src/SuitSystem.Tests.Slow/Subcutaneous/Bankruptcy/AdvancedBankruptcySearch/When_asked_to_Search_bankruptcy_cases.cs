using System.Linq;

using FluentAssert;

using NUnit.Framework;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Web.Extensions;
using SuitSystem.Web.Tests.Controllers.SearchControllerTests;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Pages;

namespace SuitSystem.Tests.Slow.Subcutaneous.Bankruptcy.AdvancedBankruptcySearch
{
    [TestFixture]
    public class When_asked_to_Search_bankruptcy_cases : SubcutaneousIntegrationTestBase
    {
        protected override void Before_First_Test()
        {
            base.Before_First_Test();
            AdvancedSearchData.PopulateBankruptcies();
        }

        [Test][Retry(2)]
        public void Given_same_date_in__FilingDateFrom__and__FilingDateTo__Should_return_bankruptcy_cases_filed_on_that_date()
        {
            Start
                .OnHomePage().Menu().Bankruptcy().AdvancedBankruptcySearch()
                .SelectBothClaimants()
                .State(x =>
                {
                    x.FilingDateFrom = "5/29/2014".GetDate();
                    x.FilingDateTo = "5/29/2014".GetDate();
                })
                .Search()
                .State(
                    x =>
                    {
                        x.ReturnResultsMessage.ShouldContain("Search returned 1 results");
                        var rows = x.List;
                        rows.Any(y => y.CaseNumber == "17-60162").ShouldBeTrue();
                    });
        }

        [Test][Retry(2)]
        public void Given_both_claimants_selected__Should_return_matching_bankruptcy_cases()
        {
            Start
                .OnHomePage().Menu().Bankruptcy().AdvancedBankruptcySearch()
                .SelectBothClaimants()
                .Search()
                .State(
                    x => x.ReturnResultsMessage.ShouldContain("Search returned 2 results")
                );
        }

        [Test][Retry(2)]
        public void Given_a_status_is_Selected__Should_return_matching_bankruptcy_cases()
        {
            Start
                .OnHomePage().Menu().Bankruptcy().AdvancedBankruptcySearch()
                .SelectStatus(BankruptcyStatusType.Pending)
                .Search()
                .State(
                    x =>
                    {
                        x.ReturnResultsMessage.ShouldContain("Search returned 1 results");
                        var rows = x.List;
                        rows.Any(y => y.CaseNumber =="17-60162").ShouldBeTrue();
                    });
        }

        [Test][Retry(2)]
        public void Given_only_FilingDateTo__Should_return_bankruptcy_cases_filed_on_or_before_that_date()
        {
            Start
                .OnHomePage().Menu().Bankruptcy().AdvancedBankruptcySearch()
                .SelectBothClaimants()
                .State(x =>
                {
                    x.FilingDateTo = "05/29/2014".GetDate();
                })
                .Search()
                .State(
                    x =>
                    {
                        x.ReturnResultsMessage.ShouldContain("Search returned 1 results");
                        var rows = x.List;
                        rows.Any(y => y.CaseNumber == "17-60162").ShouldBeTrue();
                    });
        }

        [Test][Retry(2)]
        public void Given_only_StatusDateTo__Should_return_bankruptcy_cases_with_status_on_or_before_that_date()
        {
            Start
                .OnHomePage().Menu().Bankruptcy().AdvancedBankruptcySearch()
                .SelectBothClaimants()
                .State(x =>
                {
                    x.StatusDateTo = "5/1/2014".GetDate();
                })
                .Search()
                .State(
                    x =>
                    {
                        x.ReturnResultsMessage.ShouldContain("Search returned 1 results");
                        var rows = x.List;
                        rows.Any(y => y.CaseNumber == "17-60162").ShouldBeTrue();
                    });
        }

        [Test][Retry(2)]
        public void Given_only_end_activity_date__Should_return_bankruptcy_cases_with_activity_on_or_before_that_date()
        {
            Start
                .OnHomePage().Menu().Bankruptcy().AdvancedBankruptcySearch()
                .SelectBothClaimants()
                .State(x =>
                {
                    x.ActivityDateTo = "05/30/2014".GetDate();
                })
                .Search()
                .State(
                    x =>
                    {
                        x.ReturnResultsMessage.ShouldContain("Search returned 1 results");
                        var rows = x.List;
                        rows.Any(y => y.CaseNumber == "17-60162").ShouldBeTrue();
                    });
        }

        [Test][Retry(2)]
        public void Given_an_asset_type__Should_return_bankruptcy_cases_with_specific_asset_type()
        {
            Start
                .OnHomePage().Menu().Bankruptcy().AdvancedBankruptcySearch()
                .SelectAssetType(AssetType.Asset)
                .Search()
                .State(
                    x =>
                    {
                        x.ReturnResultsMessage.ShouldContain("Search returned 1 results");
                        var rows = x.List;
                        rows.Any(y => y.CaseNumber == "19-80163").ShouldBeTrue();
                    });
        }

        [Test][Retry(2)]
        public void Should_return_bankruptcy_cases_with_specific_bankruptcy_claim()
        {
            Start
                .OnHomePage().Menu().Bankruptcy().AdvancedBankruptcySearch()
                .SelectDocumentType(DocumentType.NoticeOfAppearance)
                .Search()
                .State(
                    x =>
                    {
                        x.ReturnResultsMessage.ShouldContain("Search returned 1 results");
                        var rows = x.List;
                        rows.Any(y => y.CaseNumber == "19-80163").ShouldBeTrue();
                    });
        }

        [Test][Retry(2)]
        public void Should_return_bankruptcy_cases_with_specific_objection_type()
        {
            Start
                .OnHomePage().Menu().Bankruptcy().AdvancedBankruptcySearch()
                .SelectDocumentType(DocumentType.ObjectionToPlanChapter11)
                .Search()
                .State(
                    x =>
                    {
                        x.ReturnResultsMessage.ShouldContain("Search returned 1 results");
                        var rows = x.List;
                        rows.Any(y => y.CaseNumber == "17-60162").ShouldBeTrue();
                    });
        }


        [Test][Retry(2)]
        public void Should_return_cases_with_no_accounts_when_the_exclude_option_is_selected()
        {
            Start
                .OnHomePage().Menu().Bankruptcy().AdvancedBankruptcySearch()
                .ExcludeAccounts()
                .Search()
                .State(
                    x => x.ReturnResultsMessage.ShouldContain("Search returned 0 results")
                );
        }

        [Test][Retry(2)]
        public void Should_return_bankruptcy_cases_for_all_claimants()
        {
            Start
                .OnHomePage().Menu().Bankruptcy().AdvancedBankruptcySearch()
                .SelectBothClaimants()
                .SelectClaimants("Bell Co Tax Appr Dist")
                .Search()
                .State(
                    x =>
                    {
                        x.ReturnResultsMessage.ShouldContain("Search returned 2 results");
                        var rows = x.List;
                        rows.Any(y => y.CaseNumber == "17-60162").ShouldBeTrue();
                        rows.Any(y => y.CaseNumber == "19-80163").ShouldBeTrue();
                    });
        }

        [Test][Retry(2)]
        public void Should_return_bankruptcy_cases_for_selected_claimants()
        {
            Start
                .OnHomePage().Menu().Bankruptcy().AdvancedBankruptcySearch()
                .SelectClaimant()
                .SelectClaimants("Bell Co Tax Appr Dist")
                .Search()
                .State(
                    x =>
                    {
                        x.ReturnResultsMessage.ShouldContain("Search returned 1 results");
                        var rows = x.List;
                        rows.Any(y => y.CaseNumber == "19-80163").ShouldBeTrue();
                    });
        }

        [Test][Retry(2)]
        public void Should_return_bankruptcy_cases_for_selected_potential_claimants()
        {
            Start
                .OnHomePage().Menu().Bankruptcy().AdvancedBankruptcySearch()
                .SelectPotentialClaimant()
                .SelectClaimants("Comal County")
                .Search()
                .State(
                    x =>
                    {
                        x.ReturnResultsMessage.ShouldContain("Search returned 1 results");
                        var rows = x.List;
                        rows.Any(y => y.CaseNumber == "17-60162").ShouldBeTrue();
                    });
        }

    }
}