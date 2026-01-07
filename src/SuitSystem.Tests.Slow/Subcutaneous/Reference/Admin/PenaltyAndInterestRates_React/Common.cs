using System;

using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Reference.Admin.PenaltyAndInterestRates_React
{
    public static class Common
    {
        public static void SetRequiredFields(PenaltyAndInterestRateReactModel model)
        {
            model.Name = Guid.NewGuid().ToString();
            model.EffectiveTaxYear = Accounts.WorkOrders.Common.GetRandomYear();
            var options = SubcutaneousListsControllerWrapper.GetInterestCalcTypes();
            model.InterestCalcType = new KeyAndDescriptionReactModel(options[new Random().Next(options.Count)]);
            model.PenaltyMaxRate = 0.01.ToString();
            model.PenaltyMonthlyRate = 0.02.ToString();
            model.PenaltyRateOffset = 0.03.ToString();
            model.NewInterestMonthlyRate = 0.04.ToString();
            model.OldInterestMonthlyRate = 0.05.ToString();
        }
    }
}