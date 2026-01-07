using System;

using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers.Pages
{
    public class SubcutaneousCoPlaintiffEditPageWrapper
    {
        private readonly CommonCoPlaintiffModel _model;

        public SubcutaneousCoPlaintiffEditPageWrapper(CommonCoPlaintiffModel model)
        {
            _model = model;
        }

        public SubcutaneousCoPlaintiffEditPageWrapper Do(params Action<CommonCoPlaintiffModel>[] actions)
        {
            foreach (var action in actions)
            {
                action(_model);
            }

            return this;
        }

        public SubcutaneousCoPlaintiffListPageWrapper ReturnToCommonCoPlaintiffsList() => new SubcutaneousCoPlaintiffListPageWrapper();
    }
}