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
	public class SubcutaneousBankruptcyCaseGenerateObjectionsAndMotionsDocumentsDetailWrapper : SubcutaneousBankruptcyCaseWrapperBase
	{
		private readonly BankruptcyDocumentGenerationAngularModel _model;

		public SubcutaneousBankruptcyCaseGenerateObjectionsAndMotionsDocumentsDetailWrapper(BankruptcyDocumentGenerationAngularModel newBankruptcyCaseDocumentsModel, SubcutaneousBankruptcyCaseWrapper caseWrapper)
			: base(caseWrapper)
		{
			_model = newBankruptcyCaseDocumentsModel;
		}

		public SubcutaneousBankruptcyCaseGenerateObjectionsAndMotionsDocumentsDetailWrapper Generate(bool verifySuccess = true)
		{
			var result = SubcutaneousBankruptcyDocumentGenerationControllerWrapper.Generate(_model);
            if (verifySuccess)
            {
                var nonSuccessListItems = result.DocumentTypeResults
                    .Where(x => !x.Alert.IsSuccess())
                    .Select(x => x.Alert.Text)
                    .Join("|");
                nonSuccessListItems.ShouldBeEqualTo("");
            }

            return this;
		}

		public SubcutaneousBankruptcyCaseGenerateObjectionsAndMotionsDocumentsDetailWrapper SelectClaimant(BankruptcyClaimantAngularModel claimantModel)
		{
			_model.Claimants.Add(new KeyValue(claimantModel.Id, claimantModel.JurisdictionName, true));
			return this;
		}

		public SubcutaneousBankruptcyCaseGenerateObjectionsAndMotionsDocumentsDetailWrapper SelectClaimantTracts(BankruptcyClaimantAngularModel claimantModel, DocumentType documentType)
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

		public SubcutaneousBankruptcyCaseGenerateObjectionsAndMotionsDocumentsDetailWrapper Set(Action<BankruptcyDocumentGenerationAngularModel> action)
		{
			action(_model);
			return this;
		}
	}
}