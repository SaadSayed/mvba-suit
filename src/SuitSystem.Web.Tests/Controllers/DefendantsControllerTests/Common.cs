using System;

using FluentAssert;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Web.Tests.Controllers.DefendantsControllerTests
{
    public static class Common
    {
        public static Defendant CreateDefendant(Case @case, string name = "Mary")
        {
            var defendant = new Defendant
            {
                Name = name,
                DefendantType = SuitDefendantType.Individual
            };
            @case.Defendants.Add(defendant);
            defendant.Case = @case;
            Subcutaneous.Wrappers.Subcutaneous.Repository.Save(defendant);

            defendant.Id.ShouldBeGreaterThan(0);
            return defendant;
        }

        public static Tract CreateTract(Case @case, string accountNumber = "ABC123")
        {
            var tract = new Tract
            {
                AccountNumber = accountNumber
            };
            @case.Tracts.Add(tract);
            tract.Case = @case;
            Subcutaneous.Wrappers.Subcutaneous.Repository.Save(tract);

            tract.Id.ShouldBeGreaterThan(0);
            return tract;
        }

        public static Case CreateCase()
        {
            var caseEditModel = new SuitCaseEditModel
            {
                LegalAssistant =
                {
                    SelectedValue = new DropDownListItemModel(Subcutaneous.TestObjects.AnyLegalAssistant.Key, "")
                },
                SuitType =
                {
                    SelectedKey = SuitType.Suit.Key
                }
            };

            var result = SubcutaneousCaseControllerWrapper.Save(caseEditModel);
            var @case = Subcutaneous.Wrappers.Subcutaneous.Repository.Get<Case>(result.Id.ToInt32());

            @case.Id.ShouldBeGreaterThan(0);
            return @case;
        }
    }
}