using System;
using System.Collections.Generic;
using System.Linq;

using FluentAssert;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Actions.Bankruptcy;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Core.Web.Models.JSON.DocumentGenerationModel;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers
{
	public class SubcutaneousBankruptcyCaseGenerateClientLettersDocumentsDetailWrapper : SubcutaneousBankruptcyCaseWrapperBase
	{
		private readonly BankruptcyDocumentGenerationAngularModel _model;

		public SubcutaneousBankruptcyCaseGenerateClientLettersDocumentsDetailWrapper(BankruptcyDocumentGenerationAngularModel newBankruptcyCaseDocumentsModel, SubcutaneousBankruptcyCaseWrapper caseWrapper)
			: base(caseWrapper)
		{
			_model = newBankruptcyCaseDocumentsModel;
		}

		public SubcutaneousBankruptcyCaseGenerateClientLettersDocumentsDetailWrapper Generate(string expectedMessage=null, bool verifySuccess = true)
		{
			var result = SubcutaneousBankruptcyDocumentGenerationControllerWrapper.Generate(_model);
            if (verifySuccess)
            {
                var nonSuccessListItems = result.DocumentTypeResults
                    .Where(x => !x.Alert.IsSuccess())
                    .Select(x => x.Alert.Text)
                    .Join("|");
                nonSuccessListItems.ShouldBeEqualTo("");
                result.DocumentTypeResults.First().Alert.AlertTypeShouldBeSuccess();
            }
            else
            {
                result.DocumentTypeResults.First().VerifySuccess(expectedMessage, false);
            }

            return this;
		}

		public SubcutaneousBankruptcyCaseGenerateClientLettersDocumentsDetailWrapper SelectClaimant(BankruptcyClaimantAngularModel claimantModel)
		{
			_model.Claimants.Add(new KeyValue(claimantModel.Id, claimantModel.JurisdictionName, true));
			return this;
		}

		public SubcutaneousBankruptcyCaseGenerateClientLettersDocumentsDetailWrapper Set(Action<BankruptcyDocumentGenerationAngularModel> action)
		{
			action(_model);
			return this;
		}

		public SubcutaneousBankruptcyCaseGenerateClientLettersDocumentsDetailWrapper SelectClaimantTracts(BankruptcyClaimantAngularModel claimantModel, DocumentType documentType)
		{
			var request = new GetClaimantTractsAngular.Request
            {
				Claimants = new List<string>
				{
					claimantModel.Id.ToString()
				}
			};

			var claimantTractModel = SubcutaneousBankruptcyDocumentGenerationControllerWrapper.GetTracts(request);
			claimantTractModel.Tracts.ForEach(x => _model.ClaimantTracts.Add(new KeyValue(x.Id, x.Label, x.Selected)));
			return this;
		}
	}
}