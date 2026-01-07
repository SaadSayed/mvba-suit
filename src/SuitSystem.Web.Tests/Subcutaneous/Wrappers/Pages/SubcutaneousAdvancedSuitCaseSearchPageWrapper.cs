using System;
using System.Linq;

using FluentAssert;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers.Pages
{
    public class SubcutaneousAdvancedSuitCaseSearchPageWrapper
    {
        private readonly SuitCaseSearchModel _model = SubcutaneousSearchControllerWrapper.AdvancedHome();

        public SubcutaneousAdvancedSuitCaseSearchPageWrapper CheckIntervention()
        {
            _model.SuitTypes.First(x => x.Value == SuitType.Intervention.Description).Selected = true;
            return this;
        }

        public SubcutaneousAdvancedSuitCaseSearchPageWrapper SetFilingDateFrom(DateTime dateTime)
        {
            _model.FilingDateRangeFrom = dateTime;
            return this;
        }

        public SubcutaneousAdvancedSuitCaseSearchPageWrapper SetFilingDateTo(DateTime dateTime)
        {
            _model.FilingDateRangeTo = dateTime;
            return this;
        }

        public SubcutaneousAdvancedSuitCaseSearchResultPageWrapper Search()
        {
            var searchResult = SubcutaneousSearchControllerWrapper.SearchCases(_model);
            searchResult.Alert.IsSuccess().ShouldBeTrue("Expected success but was " + searchResult.Alert.Type + " -- " + searchResult.Alert.Text);
            return new SubcutaneousAdvancedSuitCaseSearchResultPageWrapper(searchResult);
        }
    }
}