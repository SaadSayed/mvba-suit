using FluentAssert;

using MediatR;

using NUnit.Framework;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Reference.Admin.Entities_React
{
    [TestFixture]
    public class When_asked_to_Get_with_required_permission : SubcutaneousIntegrationTestBase
    {
        protected override void Before_Each_Test()
        {
            base.Before_Each_Test();
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.EntitiesReactController>(c => c.Create(null));
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_Id()
        {
            var model = new EntityReactModel();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousEntitiesReactControllerWrapper.Create(model);
            var getResult = SubcutaneousEntitiesReactControllerWrapper.Get(createResult.Id);
            getResult.Id.ShouldBeEqualTo(createResult.Id);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_ContractLongName()
        {
            var model = new EntityReactModel();
            Common.SetRequiredFields(model);
            
            var getResult = SubcutaneousEntitiesReactControllerWrapper.Get(SubcutaneousEntitiesReactControllerWrapper.Create(model).Id);
            getResult.ContractLongName.ShouldBeEqualTo(model.ContractLongName);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_ContractStatus()
        {
            var model = new EntityReactModel();
            Common.SetRequiredFields(model);

            var getResult = SubcutaneousEntitiesReactControllerWrapper.Get(SubcutaneousEntitiesReactControllerWrapper.Create(model).Id);
            var expected = new KeyAndDescriptionReactModel(ContractStatus.GetFor(model.ContractStatus.Key));
            getResult.ContractStatus.Key.ShouldBeEqualTo(expected.Key);
            getResult.ContractStatus.Description.ShouldBeEqualTo(expected.Description);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_EntityCode()
        {
            var model = new EntityReactModel();
            Common.SetRequiredFields(model);

            var getResult = SubcutaneousEntitiesReactControllerWrapper.Get(SubcutaneousEntitiesReactControllerWrapper.Create(model).Id);
            getResult.EntityCode.ShouldBeEqualTo(model.EntityCode);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_Inactive()
        {
            var model = new EntityReactModel();
            Common.SetRequiredFields(model);

            var getResult = SubcutaneousEntitiesReactControllerWrapper.Get(SubcutaneousEntitiesReactControllerWrapper.Create(model).Id);
            getResult.Inactive.ShouldBeFalse();
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_Jurisdiction()
        {
            var model = new EntityReactModel();
            Common.SetRequiredFields(model);

            var getResult = SubcutaneousEntitiesReactControllerWrapper.Get(SubcutaneousEntitiesReactControllerWrapper.Create(model).Id);
            var expected = new KeyAndDescriptionReactModel(IoCUtility.GetInstance<IMediator>().GetJurisdiction(model.Jurisdiction.Key));
            getResult.Jurisdiction.Key.ShouldBeEqualTo(expected.Key);
            getResult.Jurisdiction.Description.ShouldBeEqualTo(expected.Description);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_Key()
        {
            var model = new EntityReactModel();
            Common.SetRequiredFields(model);

            var getResult = SubcutaneousEntitiesReactControllerWrapper.Get(SubcutaneousEntitiesReactControllerWrapper.Create(model).Id);
            getResult.Key.ShouldNotBeNullOrEmpty();
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_ProcessingSequence()
        {
            var model = new EntityReactModel();
            Common.SetRequiredFields(model);
            model.ProcessingSequence = 121.ToString();

            var getResult = SubcutaneousEntitiesReactControllerWrapper.Get(SubcutaneousEntitiesReactControllerWrapper.Create(model).Id);
            getResult.ProcessingSequence.ShouldBeEqualTo(model.ProcessingSequence);
        }
    }
}