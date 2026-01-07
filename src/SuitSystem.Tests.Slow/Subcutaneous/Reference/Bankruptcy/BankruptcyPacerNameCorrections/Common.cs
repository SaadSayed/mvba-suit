using System;

using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Tests.Slow.Subcutaneous.Reference.Bankruptcy.BankruptcyPacerNameCorrections
{
    public static class Common
    {
        public static void SetRequiredFields(BankruptcyPacerNameCorrectionModel model)
        {
            model.PacerName = Guid.NewGuid().ToString();
            model.CorrectedName = Guid.NewGuid().ToString();
        }
    }
}