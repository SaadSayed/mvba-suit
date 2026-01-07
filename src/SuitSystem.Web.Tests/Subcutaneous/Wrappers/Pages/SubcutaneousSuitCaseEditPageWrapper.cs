using System;

using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers.Pages
{
    public class SubcutaneousSuitCaseEditPageWrapper
    {
        private readonly SuitCaseEditModel _model;

        public SubcutaneousSuitCaseEditPageWrapper(SuitCaseEditModel model)
        {
            _model = model;
        }

        public void State(params Action<SuitCaseEditModel>[] funcArray)
        {
            foreach (var action in funcArray)
            {
                action(_model);
            }
        }
    }
}