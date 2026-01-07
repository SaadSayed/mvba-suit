using System;

using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers.Pages
{
    public class SubcutaneousAdvancedSuitCaseSearchResultPageWrapper
    {
        private readonly SuitCaseSearchResultsModel _searchResult;

        public SubcutaneousAdvancedSuitCaseSearchResultPageWrapper(SuitCaseSearchResultsModel searchResult)
        {
            _searchResult = searchResult;
        }

        public SubcutaneousAdvancedSuitCaseSearchResultPageWrapper Do(params Action<SuitCaseSearchResultsModel>[] actions)
        {
            foreach (var action in actions)
            {
                action(_searchResult);
            }

            return this;
        }

    }
}