using System;

using FluentAssert;

using NUnit.Framework;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Web.Tests.Controllers.SaleControllerTests
{

    [TestFixture]
    public class When_asked_to_List : SubcutaneousIntegrationTestBase
    {
        [Test][Retry(2)]
        public void When_the_page_first_loads__should_return_all_sales()
        {
            var model = SubcutaneousSaleControllerWrapper.Index();
            var saleListModel = SubcutaneousSaleControllerWrapper.List(model);
            saleListModel.List.Count.ShouldBeEqualTo(2);
        }

        protected override void Before_Each_Test()
        {
            Repository.Save(new Sale
            {
                County =TestObjects.NewCounty,
                SaleDate = new DateTime(2013, 1, 1),
                SaleType = SaleType.CatalogOnly
            });
            Repository.Save(new Sale
            {
                County =TestObjects.NewCounty,
                SaleDate = new DateTime(2014, 2, 1),
                SaleType = SaleType.CatalogOnly
            });
        }
    }
}