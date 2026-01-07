using FluentAssert;

using NUnit.Framework;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Reference.Suit.CommonCoPlaintiffAmountTypes
{
    [TestFixture]
    public class When_asked_to_UpdateAmountType : SubcutaneousIntegrationTestBase
    {
        protected override void Before_Each_Test()
        {
            base.Before_Each_Test();
            var repository = IoCUtility.GetInstance<IRepository>();
            var items = repository.GetAll<CommonCoPlaintiffAmountType>();
            repository.DeleteAll(items);
        }

        [Test][Retry(2)]
        public void Given_a_Description__should_populate_that_field_on_the_result()
        {
            var input = new CoPlaintiffAmountTypeModel();
            Common.FillRequiredFields(input);

            var addResult = SubcutaneousCoPlaintiffAmountTypesControllerWrapper.AddAmountType(input);
            addResult.Description = "Bob";
            var updateResult = SubcutaneousCoPlaintiffAmountTypesControllerWrapper.UpdateAmountType(addResult);
            updateResult.Description.ShouldBeEqualTo(addResult.Description);
        }

        [Test][Retry(2)]
        public void Given_a_CoPlaintiffId__should_populate_that_field_on_the_result()
        {
            var input = new CoPlaintiffAmountTypeModel();
            Common.FillRequiredFields(input);

            var addResult = SubcutaneousCoPlaintiffAmountTypesControllerWrapper.AddAmountType(input);
            var updateResult = SubcutaneousCoPlaintiffAmountTypesControllerWrapper.UpdateAmountType(addResult);
            updateResult.CoPlaintiffId.ShouldBeEqualTo(input.CoPlaintiffId);
        }

        [Test][Retry(2)]
        public void Given_Inactive__should_populate_that_field_on_the_result()
        {
            var input = new CoPlaintiffAmountTypeModel();
            Common.FillRequiredFields(input);

            var addResult = SubcutaneousCoPlaintiffAmountTypesControllerWrapper.AddAmountType(input);
            addResult.Inactive = true;
            var updateResult = SubcutaneousCoPlaintiffAmountTypesControllerWrapper.UpdateAmountType(addResult);
            updateResult.Inactive.ShouldBeEqualTo(addResult.Inactive);
        }

        [Test][Retry(2)]
        public void Given_Fee__should_populate_that_field_on_the_result()
        {
            var input = new CoPlaintiffAmountTypeModel();
            Common.FillRequiredFields(input);

            var addResult = SubcutaneousCoPlaintiffAmountTypesControllerWrapper.AddAmountType(input);
            addResult.Fee = 121.5m.ToString();
            var updateResult = SubcutaneousCoPlaintiffAmountTypesControllerWrapper.UpdateAmountType(addResult);
            updateResult.Fee.ShouldBeEqualTo(addResult.Fee);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_Id_on_the_result()
        {
            var input = new CoPlaintiffAmountTypeModel();
            Common.FillRequiredFields(input);

            var addResult = SubcutaneousCoPlaintiffAmountTypesControllerWrapper.AddAmountType(input);
            var updateResult = SubcutaneousCoPlaintiffAmountTypesControllerWrapper.UpdateAmountType(addResult);
            updateResult.Id.ShouldNotBeNull();
            updateResult.Id.ShouldNotBeEmpty();
        }
    }
}