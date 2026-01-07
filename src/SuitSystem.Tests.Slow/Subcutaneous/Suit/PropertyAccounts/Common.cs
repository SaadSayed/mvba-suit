using System;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Suit.PropertyAccounts
{
    public static class Common
    {
        public static void SetRequiredFields(BankruptcyPropertyAccountAngularModel model)
        {
            model.AccountNumber = Guid.NewGuid().ToString();
            var jurisdiction = Web.Tests.Subcutaneous.TestObjects.AnyJurisdiction;
            model.Jurisdiction = new DropDownListModel
            {
                SelectedValue = new KeyValue(jurisdiction.Key, "")
            };
            var propertyTypes = SubcutaneousListsControllerWrapper.GetPropertyTypes();
            model.PropertyType = new SemanticDropDownListModel
            {
                SelectedValue = new DropDownListItemModel(propertyTypes.Values[new Random().Next(propertyTypes.Values.Count)].Identifier, "")
            };
        }

        public static Tuple<Tract, string> CreateCaseAndTract()
        {
            var @case = CreateCase();

            var tract = new Tract
            {
                AccountNumber = Guid.NewGuid().ToString()
            };

            @case.Tracts.Add(tract);
            tract.Case = @case;
            Web.Tests.Subcutaneous.Wrappers.Subcutaneous.Repository.Save(tract);
            return new Tuple<Tract, string>(tract, @case.Id.ToString());
        }

        public static Case CreateCase()
        {
            var @case = new Case();
            Web.Tests.Subcutaneous.Wrappers.Subcutaneous.Repository.Save(@case);
            return @case;
        }
    }
}