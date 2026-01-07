using System;

using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers.Pages
{
    public class SubcutaneousSubstantialListOwnerSearchResultPageWrapper
    {
        private readonly PropertyOwnerSearchResponseModel _model;

        public SubcutaneousSubstantialListOwnerSearchResultPageWrapper(PropertyOwnerSearchResponseModel model)
        {
            _model = model;
        }

        public SubcutaneousSubstantialListOwnerSearchResultPageWrapper State(params Action<PropertyOwnerSearchResponseModel>[] actions)
        {
            foreach(var action in actions)
            {
                action(_model);
            }

            return this;
        }
    }
}