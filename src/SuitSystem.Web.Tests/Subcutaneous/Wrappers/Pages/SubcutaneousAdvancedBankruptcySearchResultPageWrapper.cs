using System;

using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers.Pages
{
    public class SubcutaneousAdvancedBankruptcySearchResultPageWrapper
    {
        private readonly BankruptcyCaseSearchResultsAngularModel _angularModel;

        public SubcutaneousAdvancedBankruptcySearchResultPageWrapper(BankruptcyCaseSearchResultsAngularModel angularModel)
        {
            _angularModel = angularModel;
        }

        public SubcutaneousAdvancedBankruptcySearchResultPageWrapper State(params Action<BankruptcyCaseSearchResultsAngularModel>[] actions)
        {
            foreach (var action in actions)
            {
                action(_angularModel);
            }

            return this;
        }
    }
}