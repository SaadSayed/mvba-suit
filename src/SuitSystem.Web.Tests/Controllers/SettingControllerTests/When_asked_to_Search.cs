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

namespace SuitSystem.Web.Tests.Controllers.SettingControllerTests
{

    [TestFixture]
    public class When_asked_to_Search : SubcutaneousIntegrationTestBase
    {
        [Test][Retry(2)]
        public void Given_no_county_is_selected__should_return_results_for_all_counties()
        {
            var model = new SettingIndexModel
            {
                Filter = new SettingFilterModel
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
            var settingListModel = SubcutaneousSettingControllerWrapper.List(model);
            settingListModel.List.Count.ShouldBeEqualTo(2);
        }

        protected override void Before_Each_Test()
        {
            Repository.Save(new Setting
            {
                County =TestObjects.AnyCounty,
                SettingDate = new DateTime(2013, 1, 5),
                SettingType = SettingType.Mvba
            });
            Repository.Save(new Setting
            {
                County =TestObjects.AnyCounty,
                SettingDate = new DateTime(2013, 1, 6),
                SettingType = SettingType.Mvba
            });
        }
    }
}