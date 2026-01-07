using System;
using System.Collections.Generic;
using System.Linq;

using FluentAssert;

using NUnit.Framework;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Actions.Bankruptcy;
using SuitSystem.Core.Web.Actions.DropDownLists;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.Converters.DropDownLists;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Subcutaneous;

namespace SuitSystem.Tests.Slow.Subcutaneous.Bankruptcy.Case_Angular
{
    [TestFixture]
    public class When_asked_to_RemoveSuitFromBankruptcyCase : SubcutaneousIntegrationTestBase
    {
        [Test][Retry(2)]
        public void Given_the_case_should_remove_the_case_from_the_Bankruptcy_Case()
        {
            SuitCaseEditModel caseModel1 = null;
            SuitCaseEditModel caseModel2 = null;

            var county = TestObjects.AnyCounty;
            var court = TestObjects.AnyCourt;
            var legalAssistant = TestObjects.AnyLegalAssistant;

            Web.Tests.Subcutaneous.Wrappers.Subcutaneous
                .NewSuit()
                .Set(x => x.County.SelectedValue = GetCountiesDropDownList.GetItem(county))
                .Set(x => x.FileDate = new DateTime(2011, 11, 8))
                .Set(x => x.CauseNumber = "C1234")
                .Set(x => x.CourtNumber.SelectedValue = CourtNumbersDropDownList.GetItem(court))
                .Set(x => x.LegalAssistant.SelectedValue = GetActiveSuitLegalAssistantsDropDownList.GetItem(legalAssistant))
                .Save()
                .GetModel(x => caseModel1 = x);

            Web.Tests.Subcutaneous.Wrappers.Subcutaneous
                .NewSuit()
                .Set(x => x.County.SelectedValue = GetCountiesDropDownList.GetItem(county))
                .Set(x => x.FileDate = new DateTime(2011, 11, 8))
                .Set(x => x.CauseNumber = "C1234")
                .Set(x => x.CourtNumber.SelectedValue = CourtNumbersDropDownList.GetItem(court))
                .Set(x => x.LegalAssistant.SelectedValue = GetActiveSuitLegalAssistantsDropDownList.GetItem(legalAssistant))
                .Save()
                .GetModel(x => caseModel2 = x);

            var bankruptcyCourt = TestObjects.AnyBankruptcyCourt;
            var addRequest = new AddSuitsToBankruptcyCaseAngular.Request
            {
                CaseIds = new List<string>
                {
                    caseModel1.Id, 
                    caseModel2.Id
                }
            };
            var removeRequest = new RemoveSuitFromBankruptcyCaseAngular.Request
            {
                CaseId = caseModel1.Id
            };
            Web.Tests.Subcutaneous.Wrappers.Subcutaneous					
                .NewBankruptcy()
                .Set(x => x.CourtState.SelectedValue = GetStateDropDownListForCountryAngular.GetItem(bankruptcyCourt.State))
                .Set(x => x.CourtDistrict.SelectedValue = new DropDownListItemModel(bankruptcyCourt.District, bankruptcyCourt.District))
                .Set(x => x.CourtDivision.SelectedValue = new KeyValue(bankruptcyCourt.Division, bankruptcyCourt.Division))
                .Set(x =>
                {
                    var signingAttorney = TestObjects.AnyBankruptcySigningAttorney;
                    x.SigningAttorney.SelectedValue = GetActiveAndSelectedAttorneysDropDownList.GetItem(signingAttorney);
                })
                .Set(x => x.CaseNumber = "089102")
                .Save()
                .AddSuits(addRequest)
                .RemoveSuit(removeRequest);

            var bankruptcyCase = Repository.GetAll<BankruptcyCase>().Single();
            bankruptcyCase.Cases.Count.ShouldBeEqualTo(1);
            var caseIds = bankruptcyCase.Cases.Select(x => x.Id.ToString()).ToList();
            caseIds.Contains(caseModel1.Id).ShouldBeFalse();
            caseIds.Contains(caseModel2.Id).ShouldBeTrue();
        }
    }
}