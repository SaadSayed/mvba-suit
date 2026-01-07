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
    public class When_asked_to_AddAmountType : SubcutaneousIntegrationTestBase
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
            input.Description = "Bob";

            var addResult = SubcutaneousCoPlaintiffAmountTypesControllerWrapper.AddAmountType(input);
            addResult.Description.ShouldBeEqualTo(input.Description);
        }

        [Test][Retry(2)]
        public void Given_a_CoPlaintiffId__should_populate_that_field_on_the_result()
        {
            var input = new CoPlaintiffAmountTypeModel();
            Common.FillRequiredFields(input);

            var addResult = SubcutaneousCoPlaintiffAmountTypesControllerWrapper.AddAmountType(input);
            addResult.CoPlaintiffId.ShouldBeEqualTo(input.CoPlaintiffId);
        }

        [Test][Retry(2)]
        public void Given_Inactive__should_populate_that_field_on_the_result()
        {
            var input = new CoPlaintiffAmountTypeModel();
            Common.FillRequiredFields(input);
            input.Inactive = true;

            var addResult = SubcutaneousCoPlaintiffAmountTypesControllerWrapper.AddAmountType(input);
            addResult.Inactive.ShouldBeEqualTo(input.Inactive);
        }

        [Test][Retry(2)]
        public void Given_Fee__should_populate_that_field_on_the_result()
        {
            var input = new CoPlaintiffAmountTypeModel();
            Common.FillRequiredFields(input);
            input.Fee = 121.5m.ToString();

            var addResult = SubcutaneousCoPlaintiffAmountTypesControllerWrapper.AddAmountType(input);
            addResult.Fee.ShouldBeEqualTo(input.Fee);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_Id_on_the_result()
        {
            var input = new CoPlaintiffAmountTypeModel();
            Common.FillRequiredFields(input);

            var addResult = SubcutaneousCoPlaintiffAmountTypesControllerWrapper.AddAmountType(input);
            addResult.Id.ShouldNotBeNull();
            addResult.Id.ShouldNotBeEmpty();
        }
    }
}
