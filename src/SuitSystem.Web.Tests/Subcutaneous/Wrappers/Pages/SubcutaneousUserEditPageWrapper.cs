using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers.Pages
{
    public class SubcutaneousUserEditPageWrapper
    {
        private readonly UserAngularModel _model;

        public SubcutaneousUserEditPageWrapper(UserAngularModel model)
        {
            _model = model;
        }

        public SubcutaneousUserEditPageWrapper Save()
        {
            SubcutaneousUsersControllerWrapper.Update(_model);
            return this;
        }

        public SubcutaneousUserEditPageWrapper ChangeEFileTexasEmail(string email)
        {
            _model.EFileTexasEmail = email;
            return this;
        }

        public SubcutaneousUserEditPageWrapper ChangeEFileTexasPassword(string password)
        {
            _model.EFileTexasPassword = password;
            return this;
        }
    }
}