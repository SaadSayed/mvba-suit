using System;
using System.Collections.Generic;

using JetBrains.Annotations;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers.Pages
{
    public class SubcutaneousAdvancedBankruptcySearchPageWrapper
    {
        private readonly BankruptcyCaseSearchModel _model = SubcutaneousBankruptcySearchControllerWrapper.AdvancedHome();

        public SubcutaneousAdvancedBankruptcySearchPageWrapper SelectBothClaimants()
        {
            _model.ClaimantType.SelectedKey = ClaimantType.Both.Key;
            return this;
        }

        public SubcutaneousAdvancedBankruptcySearchPageWrapper SelectClaimant()
        {
            _model.ClaimantType.SelectedKey = ClaimantType.Claimant.Key;
            return this;
        }

        public SubcutaneousAdvancedBankruptcySearchPageWrapper SelectPotentialClaimant()
        {
            _model.ClaimantType.SelectedKey = ClaimantType.PotentialClaimant.Key;
            return this;
        }

        public SubcutaneousAdvancedBankruptcySearchPageWrapper State(params Action<BankruptcyCaseSearchModel>[] actions)
        {
            foreach (var action in actions)
            {
                action(_model);
            }

            return this;
        }

        public SubcutaneousAdvancedBankruptcySearchPageWrapper SelectStatus(BankruptcyStatusType bankruptcyStatusType)
        {
            _model.BankruptcyStatusTypes.SelectedValues = new List<KeyValue>
            {
                new KeyValue(bankruptcyStatusType.Key, null)
            };
            return this;
        }

        public SubcutaneousAdvancedBankruptcySearchPageWrapper SelectAssetType(AssetType assetType)
        {
            _model.AssetTypes = new List<KeyValue>
            {
                new KeyValue(assetType.Key, null, selected:true)
            };
            return this;
        }

        public SubcutaneousAdvancedBankruptcySearchPageWrapper SelectDocumentType(DocumentType documentType)
        {
            _model.ActivityTypes.SelectedValues = new List<KeyValue>
            {
                new KeyValue(documentType.Key, null, selected:true)
            };
            return this;
        }

        public SubcutaneousAdvancedBankruptcySearchPageWrapper ExcludeAccounts()
        {
            _model.ExcludeCasesWithNoAccounts = true;
            return this;
        }

        public SubcutaneousAdvancedBankruptcySearchPageWrapper SelectClaimants(string jurisdictionName)
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction(contractSortName:jurisdictionName);

            _model.Claimants.SelectedValues.Add(new KeyValue(jurisdiction.Key, null));
            return this;
        }

        [NotNull]
        public SubcutaneousAdvancedBankruptcySearchResultPageWrapper Search([CanBeNull] string errorMessage = null)
        {
            var result = SubcutaneousBankruptcySearchControllerWrapper.AdvancedSearch(_model, errorMessage, expectSuccess: errorMessage is null);
            if (!(errorMessage is null))
            {
                // ReSharper disable once AssignNullToNotNullAttribute
                return null; // intentional, will throw if used
            }

            return new SubcutaneousAdvancedBankruptcySearchResultPageWrapper(result);
        }
    }
}