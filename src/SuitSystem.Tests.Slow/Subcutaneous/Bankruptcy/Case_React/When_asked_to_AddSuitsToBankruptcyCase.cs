using System;
using System.Collections.Generic;
using System.Linq;

using FluentAssert;

using NUnit.Framework;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Web.Actions.Bankruptcy;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Bankruptcy.Case_React
{
    [TestFixture]
    public class When_asked_to_AddSuitsToBankruptcyCase : SubcutaneousIntegrationTestBase
    {
        [Test][Retry(2)]
        public void Given_a_list_of_cases_should_add_the_cases_to_the_Bankruptcy_Case()
        {
            var (_, caseId1) = Suit.Plaintiffs.Common.CreateCaseAndPlaintiff();
            var (_, caseId2) = Suit.Plaintiffs.Common.CreateCaseAndPlaintiff();

            var createResult = Common.CreateBankruptcyCase("089102");
            var addRequest = new AddSuitsToBankruptcyCaseReact.Request
            {
                CaseIds = new List<string>
                {
                    caseId1, 
                    caseId2
                },
                BankruptcyCaseId = createResult.Id.ToString()
            };
            
            SubcutaneousBankruptcyCaseReactControllerWrapper.AddSuitsToBankruptcyCase(addRequest); // implicit

            var bankruptcyCase = Repository.GetAll<BankruptcyCase>().Single();
            bankruptcyCase.Cases.Count.ShouldBeEqualTo(2);
            var caseIds = bankruptcyCase.Cases.Select(x => x.Id.ToString()).ToList();
            caseIds.Contains(caseId1).ShouldBeTrue();
            caseIds.Contains(caseId2).ShouldBeTrue();
        }
    }
}