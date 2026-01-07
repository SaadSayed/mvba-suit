using System.Linq;

using FluentAssert;

using NUnit.Framework;

using SuitSystem.Core.Common.Dataload;
using SuitSystem.Core.Domain;
using SuitSystem.Tests.Core.Extensions;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Reference.Suit.Jurisdictions_React
{
    [TestFixture]
    public class When_asked_to_UpdateBTotalsPriorities_with_required_permission : SubcutaneousIntegrationTestBase
    {
        protected override void Before_Each_Test()
        {
            base.Before_Each_Test();
            var jurisdictions = Web.Tests.Subcutaneous.Wrappers.Subcutaneous.Repository.GetAll<Jurisdiction>();
            Web.Tests.Subcutaneous.Wrappers.Subcutaneous.Repository.DeleteAll(jurisdictions);
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.JurisdictionsReactController>(c => c.UpdateBTotalsPriorities(null));
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_the_list()
        {
            var getResult = SubcutaneousJurisdictionsReactControllerWrapper.Get(TestObjects.AnyJurisdiction.Key);
            var items = getResult.BTotalsBucketPriorities.OrderBy(x => x.DisplayOrderNumber).Select(x => x.Bucket.Key).ToList();

            var updateResult = SubcutaneousJurisdictionsReactControllerWrapper.UpdateBTotalsPriorities(getResult.Key, items);
            updateResult.Count.ShouldBeEqualTo(items.Count);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_have_DisplayOrderNumbers_matching_request_order()
        {
            var getResult = SubcutaneousJurisdictionsReactControllerWrapper.Get(TestObjects.AnyJurisdiction.Key);
            var newKeysInOrder = getResult.BTotalsBucketPriorities.Shuffle().Select(x => x.Bucket.Key).Where(x=>x != BTotalsBucketType.Default.Key).ToList();
            // BTotalsBucketType.Default will always end up last in the code so drop it for comparison

            var updateResult = SubcutaneousJurisdictionsReactControllerWrapper.UpdateBTotalsPriorities(getResult.Key, newKeysInOrder);
            updateResult.Count.ShouldBeEqualTo(newKeysInOrder.Count + 1);
            var keysInOrder = updateResult.OrderBy(x => x.DisplayOrderNumber).Select(x => x.Bucket.Key).Where(x => x != BTotalsBucketType.Default.Key).ToList();
            keysInOrder.ShouldContainAllInOrder(newKeysInOrder);
        }

    }
}