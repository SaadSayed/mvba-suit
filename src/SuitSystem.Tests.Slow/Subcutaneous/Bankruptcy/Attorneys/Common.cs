using System;

using SuitSystem.Core.Web.Actions.Bankruptcy;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Bankruptcy.Attorneys
{
    public class Common
    {
        public static CommonBankruptcyAttorneyModel CreateCommonBankruptcyAttorney()
        {
            var model = new CommonBankruptcyAttorneyModel();
            Reference.Bankruptcy.CommonBankruptcyAttorneys.Common.SetRequiredFields(model);
            return SubcutaneousCommonBankruptcyAttorneysControllerWrapper.Create(model);

        }

        public static void SetRequiredFields(CreateBankruptcyAttorneyReact.Request model)
        {
            model.Name = Guid.NewGuid().ToString();

            var bankruptcyCase = Case_Angular.Common.CreateBankruptcyCase();
            model.BankruptcyCaseId = bankruptcyCase.Id.ToString();
        }
    }
}
