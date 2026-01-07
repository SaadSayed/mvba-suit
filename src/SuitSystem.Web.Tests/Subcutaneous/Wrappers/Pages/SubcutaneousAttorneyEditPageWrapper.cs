using System;
using System.Collections;

using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers.Pages
{
    public class SubcutaneousAttorneyEditPageWrapper
    {
        private readonly AttorneyAngularModel _model;

        public SubcutaneousAttorneyEditPageWrapper(AttorneyAngularModel model)
        {
            _model = model;
        }

        public SubcutaneousAttorneyEditPageWrapper State(params Action<AttorneyAngularModel>[] actions)
        {
            foreach (var action in actions)
            {
                action(_model);
            }

            return this;
        }

        public SubcutaneousAttorneyEditPageWrapper Save(string errorMessage = null)
        {
            SubcutaneousAttorneysControllerWrapper.Update(_model, errorMessage);
            var model = SubcutaneousAttorneysControllerWrapper.Edit(_model.Id);
            return new SubcutaneousAttorneyEditPageWrapper(model);
        }

        public SubcutaneousAttorneyEditPageWrapper SetEFileTexasAttorneyId(string name)
        {
            if (string.IsNullOrEmpty(name))
            {
                _model.EFileTexasGuid.SelectedValue = null;
            }
            else
            {
                var match = _model.EFileTexasGuid.Values.FirstOrDefault<KeyValue>(x => x.Value.Contains(name));
                _model.EFileTexasGuid.SelectedValue = match;
            }

            return this;
        }

        public SubcutaneousAttorneyListPageWrapper ReturnToAttorneyList() => new SubcutaneousAttorneyListPageWrapper();
    }
}