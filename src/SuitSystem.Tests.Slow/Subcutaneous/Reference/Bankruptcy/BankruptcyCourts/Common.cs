using System;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Tests.Slow.Subcutaneous.Reference.Bankruptcy.BankruptcyCourts
{
    public static class Common
    {
        public static void SetRequiredFields(BankruptcyCourtModel model)
        {
            model.City = Guid.NewGuid().ToString();
            model.State = new KeyAndDescriptionReactModel(State.Texas);
        }
    }
}