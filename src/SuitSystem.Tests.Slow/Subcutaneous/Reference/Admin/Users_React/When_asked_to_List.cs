using System.Linq;

using FluentAssert;

using NUnit.Framework;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Controllers;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Reference.Admin.Users_React
{
    [TestFixture]
    public class When_asked_to_List : SubcutaneousIntegrationTestBase
    {
        protected override void Before_Each_Test()
        {
            base.Before_Each_Test();
            Web.Tests.Subcutaneous.Wrappers.Subcutaneous.Repository.DeleteAll(Web.Tests.Subcutaneous.Wrappers.Subcutaneous.Repository.GetAll<User>().Where(x => x != CurrentUser));
        }

        [Test][Retry(2)]
        public void Given_items_exist__should_return_items()
        {
            CreateUserReact();

            var result = SubcutaneousUsersReactControllerWrapper.List();
            result.ShouldNotBeNull();
            result.Count.ShouldBeGreaterThan(0);
        }

        [Test][Retry(2)]
        public void Given_items_exist__should_be_able_to_use_a_returned_id_to_call_Get()
        {
            CreateUserReact(); // get several items in the list
            CreateUserReact();
            var model = CreateUserReact();

            var result = SubcutaneousUsersReactControllerWrapper.List();
            var first = result.First(x=>x.Id == model.Id);

            var getResult = SubcutaneousUsersReactControllerWrapper.Get(first.Id);
            getResult.ShouldNotBeNull();
        }

        private static UserReactModel CreateUserReact()
        {
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<UsersReactController>(c => c.Create(null));
            var model = new UserReactModel();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model); // implicit
            SubcutaneousControllerTools.DenyCurrentUserPermissionToCall<UsersReactController>(c => c.Create(null));
            return createResult;
        }
    }
}