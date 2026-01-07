using System;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Web.Actions.Reference;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Reference.Mailouts.LetterTemplates
{
    public static class Common
    {
        public static CreateLetterTemplate.Request NewLetterTemplate()
        {
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.LetterTemplatesController>(c => c.Create(null));
            var defaults = new LetterTemplateModel();

            var model = new CreateLetterTemplate.Request
            {
                Name = "Letter Template - "+Guid.NewGuid(),
                RenkimLetterCode = "B",
                TaxYearBegin = "1941",
                TaxYearEnd = "2021",
                ActiveSuits = defaults.ActiveSuits.Key,
                CannotHaveTaxesBefore = "1942",
                CannotHaveTaxesAfter = "2022",
                Judgments = defaults.Judgments.Key,
                MostRecentTaxesAfter = "2023",
                RealTaxBefore = "1943",
                RealTaxAfter = "2020",
                PersonalTaxBefore = "1944",
                PersonalTaxAfter = "2019",
                OilTaxBefore = "1945",
                OilTaxAfter = "2018",
                MobileHomeTaxBefore = "1946",
                MobileHomeTaxAfter = "2017",
                OtherTaxBefore = "1947",
                OtherTaxAfter = "2016",
                UnknownTaxBefore = "1948",
                UnknownTaxAfter = "2015",
                HalfPayInclude = defaults.HalfPayInclude.Key,
                QuarterPayInclude = defaults.QuarterPayInclude.Key,
                HalfPayType = defaults.HalfPayType.Key,
                QuarterPayType = defaults.QuarterPayType.Key,
                TaxYearFilterType = defaults.TaxYearFilterType.Key,
                NonDelinquentTaxRecords = true,
                NotSubjectToAttorneyFees = true,
                MaxAccounts = "25",
                PropertyTypes = new[]
                {
                    PropertyAccountType.Real.Key,
                    PropertyAccountType.Oil.Key
                }
            };

            var over65 = TestObjects.GetOrCreateHold("Over65");
            model.Holds = new[]
            {
                over65.Key
            };

            return model;
        }
    }
}