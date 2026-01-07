using System;
using System.Collections.Generic;
using System.Linq;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Actions.Bankruptcy;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Core.Web.Models.JSON.DocumentGenerationModel;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers
{
	public class SubcutaneousBankruptcyCaseGenerateClaimsDocumentsDetailWrapper : SubcutaneousBankruptcyCaseWrapperBase
	{
		private readonly BankruptcyDocumentGenerationAngularModel _model;

		public SubcutaneousBankruptcyCaseGenerateClaimsDocumentsDetailWrapper(BankruptcyDocumentGenerationAngularModel bankruptcyDocumentGenerationModel, SubcutaneousBankruptcyCaseWrapper caseWrapper)
			: base(caseWrapper)
		{
			_model = bankruptcyDocumentGenerationModel;
		}

		public SubcutaneousBankruptcyCaseGenerateClaimsDocumentsDetailWrapper Generate(bool verifySuccess = true)
		{
			var result = SubcutaneousBankruptcyDocumentGenerationControllerWrapper.Generate(_model, expectSuccess:verifySuccess);
			if (verifySuccess)
			{
				result.DocumentTypeResults.First().Alert.AlertTypeShouldBeSuccess();
			}
			return this;
		}

		public SubcutaneousBankruptcyCaseGenerateClaimsDocumentsDetailWrapper SelectClaimant(BankruptcyClaimantAngularModel claimantModel)
		{
			_model.Claimants.Add(new KeyValue(claimantModel.Id, claimantModel.JurisdictionName, true));
			return this;
		}

		public SubcutaneousBankruptcyCaseGenerateClaimsDocumentsDetailWrapper SelectClaimantTracts(BankruptcyClaimantAngularModel claimantModel, DocumentType documentType)
		{
			var request = new GetClaimantTractsAngular.Request
            {
				Claimants =new List<string>
				{
					claimantModel.Id.ToString()
				}
			};
			_model.ClaimTypes.Add(documentType.Key);
            var claimantTractModel = SubcutaneousBankruptcyDocumentGenerationControllerWrapper.GetTracts(request);

			claimantTractModel.Tracts.ForEach(x => _model.ClaimantTracts.Add(new KeyValue(x.Id, x.Label, x.Selected)));
			return this;
		}

		public SubcutaneousBankruptcyCaseGenerateClaimsDocumentsDetailWrapper Set(Action<BankruptcyDocumentGenerationAngularModel> action)
		{
			action(_model);
			return this;
		}
	}
}