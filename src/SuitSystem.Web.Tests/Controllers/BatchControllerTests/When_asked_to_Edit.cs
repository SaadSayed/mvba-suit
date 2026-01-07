using System.Linq;

using FluentAssert;

using NUnit.Framework;

using SuitSystem.Core.Web.Actions;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Web.Tests.Controllers.BatchControllerTests
{
    [TestFixture]
    public class When_asked_to_Edit : SubcutaneousIntegrationTestBase
    {
        [Test][Retry(2)]
        public void Given_item_with_required_fields__should_populate_the_model()
        {
            var model= new CreateBatchAngular.Request();
            Common.SetRequiredFields(model);

            var saveResult = SubcutaneousBatchesControllerWrapper.Create(model);
            saveResult.Alert.IsSuccess().ShouldBeTrue(() => saveResult.Alert.Text);

            var identifier = saveResult.Items.First().Id;
            identifier.ShouldNotBeNull();
            var saved = SubcutaneousBatchesControllerWrapper.Edit(identifier);
            saved.Name.ShouldNotBeNull();
            saved.Name.ShouldBeEqualTo(model.Name);
        }
    }
}