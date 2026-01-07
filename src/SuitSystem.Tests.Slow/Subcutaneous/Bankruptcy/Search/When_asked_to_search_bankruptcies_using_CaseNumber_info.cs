using System.Diagnostics;
using System.Linq;

using FluentAssert;

using NUnit.Framework;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Web.Actions;
using SuitSystem.Core.Web.Actions.Bankruptcy;
using SuitSystem.Tests.Core.Fakes;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Bankruptcy.Search
{
    [TestFixture]
    public class When_asked_to_search_bankruptcies_using_CaseNumber_info : SubcutaneousIntegrationTestBase
    {
        [Test][Retry(2)]
        public void Given_a_known_case_number__should_find_the_case()
        {
            var bankruptcyCase = Case_Angular.Common.CreateBankruptcyCase();
            var model = SubcutaneousBankruptcyTractControllerWrapper.New(bankruptcyCase.Id.ToString());
            Tract_Angular.Common.SetRequiredFields(model, bankruptcyCase);

            SubcutaneousBankruptcyTractControllerWrapper.Save(model); // implicit

            var searchModel = new SearchBankruptciesReact.Request
            {
                Query = bankruptcyCase.CaseNumber,
                PageSize = GetMenuModel.PageSize,
                PageNumber = 1
            }; 
            var searchResult = SubcutaneousBankruptcySearchReactControllerWrapper.Search(searchModel);
            Debug.Assert(!(searchResult.Pagination is null), "searchResult.Pagination != null");
            searchResult.Pagination.TotalItems.ShouldBeEqualTo(1);
            searchResult.Pagination.ItemsPerPage.ShouldBeEqualTo(100);
            searchResult.Pagination.CurrentPage.ShouldBeEqualTo(1);
            searchResult.Pagination.TotalPages.ShouldBeEqualTo(1);
            searchResult.Items.ShouldNotBeNull();
            var first = searchResult.Items.First();
            first.CaseNumber.ShouldBeEqualTo(bankruptcyCase.CaseNumber);

            searchResult.AsyncNotifications.ShouldNotBeNull();
        }

        [Test][Retry(2)]
        public void Given_a_known_case_number_and_the_case_was_deleted_from_sql_server_but_not_from_ravendb__should_not_return_the_case()
        {
            var bankruptcyCase = Case_Angular.Common.CreateBankruptcyCase();
            
            ((RepositoryFake)RepositoryShim.GetRepository()).DeleteFromStorageOnly(bankruptcyCase);
            Web.Tests.Subcutaneous.Wrappers.Subcutaneous.Repository.Exists<BankruptcyCase>(bankruptcyCase.Id).ShouldBeFalse();
            IoCUtility.GetInstance<IRavenDbRepository>().Exists<RavenBankruptcyCase>(bankruptcyCase.Id.ToString()).ShouldBeTrue();

            var searchModel = new SearchBankruptciesReact.Request
            {
                Query = bankruptcyCase.CaseNumber,
                PageSize = GetMenuModel.PageSize,
                PageNumber = 1
            }; 
            var searchResult = SubcutaneousBankruptcySearchReactControllerWrapper.Search(searchModel);
            Debug.Assert(!(searchResult.Pagination is null), "searchResult.Pagination != null");
            searchResult.Pagination.TotalItems.ShouldBeEqualTo(0);
            searchResult.Items.Count.ShouldBeEqualTo(0);

            IoCUtility.GetInstance<IRavenDbRepository>().Exists<RavenBankruptcyCase>(bankruptcyCase.Id.ToString()).ShouldBeFalse();
        }
    }
}