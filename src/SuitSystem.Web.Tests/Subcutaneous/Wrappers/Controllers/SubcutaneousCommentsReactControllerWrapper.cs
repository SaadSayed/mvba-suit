using System.Collections.Generic;

using SuitSystem.Core.Web.Actions.Reference;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Controllers;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers
{
    public static class SubcutaneousCommentsReactControllerWrapper
    {

        public static IList<DomainEntityCommentReactModel> List(string id, string expectedMessage = null, bool expectSuccess = true)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<CommentsReactController, ReactResponseListModel<DomainEntityCommentReactModel>>(c => c.List(id));
            result.VerifySuccess(expectedMessage, expectSuccess);
            return result.Items;
        }

        public static DomainEntityCommentReactModel Create(CreateDomainEntityComment.Request request, string expectedMessage = null, bool expectSuccess = true)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<CommentsReactController, ReactResponseModel<DomainEntityCommentReactModel>>(c => c.Create(request));
            result.VerifySuccess(expectedMessage, expectSuccess);
            return result.Item;
        }

        public static DomainEntityCommentReactModel Get(string id, string expectedMessage = null, bool expectSuccess = true)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<CommentsReactController, ReactResponseModel<DomainEntityCommentReactModel>>(c => c.Get(id));
            result.VerifySuccess(expectedMessage, expectSuccess);
            return result.Item;
        }

        public static DomainEntityCommentReactModel Update(UpdateDomainEntityComment.Request request, string expectedMessage = null, bool expectSuccess = true)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<CommentsReactController, ReactResponseModel<DomainEntityCommentReactModel>>(c => c.Update(request));
            result.VerifySuccess(expectedMessage, expectSuccess);
            return result.Item;
        }
        
        public static DomainEntityCommentReactModel Delete(string id, string expectedMessage = null, bool expectSuccess = true)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<CommentsReactController, ReactResponseModel<DomainEntityCommentReactModel>>(c => c.Delete(id));
            result.VerifySuccess(expectedMessage, expectSuccess);
            return result.Item;
        }

    }
}
