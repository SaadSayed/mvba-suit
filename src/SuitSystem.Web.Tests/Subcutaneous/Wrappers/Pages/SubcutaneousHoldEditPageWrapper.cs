using System;

using JetBrains.Annotations;

using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers.Pages
{
    public class SubcutaneousHoldEditPageWrapper
    {
        private readonly HoldModel _model;

        public SubcutaneousHoldEditPageWrapper(HoldModel model)
        {
            _model = model;
        }



        public SubcutaneousHoldEditPageWrapper Do(params Action<HoldModel>[] actions)
        {
            foreach (var action in actions)
            {
                action(_model);
            }

            return this;
        }

        [CanBeNull]
        public SubcutaneousHoldEditPageWrapper Save(string expectedMessage = null, bool expectSuccess = true)
        {
            var result = SubcutaneousHoldsControllerWrapper.Update(_model, expectedMessage, expectSuccess);
            if (!expectSuccess)
            {
                return null;
            }
            var model = SubcutaneousHoldsControllerWrapper.Get(result.Id);
            return new SubcutaneousHoldEditPageWrapper(model);
        }

    }
}