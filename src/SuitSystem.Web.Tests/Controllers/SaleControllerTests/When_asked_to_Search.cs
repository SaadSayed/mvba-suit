using System;

using FluentAssert;

using NUnit.Framework;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Web.Tests.Controllers.SaleControllerTests
{

    [TestFixture]
    public class When_asked_to_Search : SubcutaneousIntegrationTestBase
    {
        [Test][Retry(2)]
        public void Given_no_county_is_selected__should_return_results_for_all_counties()
        {
            var model = new SaleIndexModel
            {
                Filter = new SaleFilterModel
                {
                    County = new DropDownListModel(),
                    Year = new DropDownListModel
                    {
                        SelectedValue = new KeyValue(2013, "2013")
                    },
                    Month = new DropDownListModel
                    {
                        SelectedValue = GetMonthsDropDownList.GetItem(1)
                    }
                }
            };
            var saleListModel = SubcutaneousSaleControllerWrapper.List(model);
            saleListModel.List.Count.ShouldBeEqualTo(2);
        }

        protected override void Before_Each_Test()
        {
            Repository.Save(new Sale
            {
                County =TestObjects.AnyCounty,
                SaleDate = new DateTime(2013, 1, 1),
                SaleType = SaleType.CatalogOnly
            });
            Repository.Save(new Sale
            {
                County =TestObjects.AnyCounty,
                SaleDate = new DateTime(2013, 1, 2),
                SaleType = SaleType.CatalogOnly
            });
        }
    }
}