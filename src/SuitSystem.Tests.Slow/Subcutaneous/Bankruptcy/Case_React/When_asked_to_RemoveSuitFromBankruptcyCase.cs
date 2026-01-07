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
    public class When_asked_to_RemoveSuitFromBankruptcyCase : SubcutaneousIntegrationTestBase
    {
        [Test][Retry(2)]
        public void Given_the_case_should_remove_the_case_from_the_Bankruptcy_Case()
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

            var removeRequest = new RemoveMultipleSuitsFromBankruptcyCaseReact.Request
            {
                BankruptcyCaseId = createResult.Id.ToString(),
                CaseIds = new[]{caseId1}
            };
            SubcutaneousBankruptcyCaseReactControllerWrapper.RemoveMultipleSuitsFromBankruptcyCase(removeRequest); // implicit

            var bankruptcyCase = Repository.GetAll<BankruptcyCase>().Single();
            bankruptcyCase.Cases.Count.ShouldBeEqualTo(1);
            var caseIds = bankruptcyCase.Cases.Select(x => x.Id.ToString()).ToList();
            caseIds.Contains(caseId1).ShouldBeFalse();
            caseIds.Contains(caseId2).ShouldBeTrue();
        }
    }
}