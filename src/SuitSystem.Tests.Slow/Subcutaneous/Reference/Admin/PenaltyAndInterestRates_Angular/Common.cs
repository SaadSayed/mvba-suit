using System;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Web.Actions.Reference.Mediator;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Tests.Slow.Subcutaneous.Reference.Admin.PenaltyAndInterestRates_Angular
{
    public static class Common
    {
        public static void SetRequiredFields(PenaltyAndInterestRateAngularModel model)
        {
            model.Name = Guid.NewGuid().ToString();
            model.EffectiveTaxYear = 2022;
            model.InterestCalcType = new SemanticDropDownListModel
            {
                SelectedValue = GetInterestCalcTypesDropDownList.GetItem(InterestCalcType.Simple)
            };
            model.PenaltyMaxRate = 0.01.ToString();
            model.PenaltyMonthlyRate = 0.02.ToString();
            model.PenaltyRateOffset = 0.03.ToString();
            model.NewInterestMonthlyRate = 0.04.ToString();
            model.OldInterestMonthlyRate = 0.05.ToString();
        }
    }
}