using System;

using FluentAssert;

using MediatR;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Actions.Bankruptcy;
using SuitSystem.Core.Web.Actions.Bankruptcy.Mediator;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Controllers.Actions.Bankruptcy;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers
{
	public class SubcutaneousBankruptcyCaseWrapper : SubcutaneousWrapperBase
	{
		private readonly BankruptcyCaseEditAngularModel _caseModel;
		private BankruptcyCaseViewModel _caseDetailsModel;

		public SubcutaneousBankruptcyCaseWrapper(BankruptcyCaseEditAngularModel caseModel)
		{
			_caseModel = caseModel;
			SetRequiredFields();
		}

		public SubcutaneousBankruptcyCaseWrapper AddSuits(AddSuitsToBankruptcyCaseAngular.Request request)
		{
			request.Id = _caseDetailsModel.Id;
			SubcutaneousBankruptcyCaseControllerWrapper.AddSuitsToBankruptcyCase(request, AddSuitsToBankruptcyCaseAngular.AddedSuitsToTheBankruptcyMessage, true);
			return this;
		}

		public SubcutaneousBankruptcyEditCaseTractWrapper EditTract(BankruptcyTractAngularModel tractModel)
		{
			return new SubcutaneousBankruptcyEditCaseTractWrapper(tractModel, this);
		}

		public SubcutaneousBankruptcyCaseWrapper GetDetails()
		{
			var controller = Subcutaneous.BankruptcyCaseController;
			controller.Details(_caseDetailsModel.Id);
			return this;
		}

		public SubcutaneousBankruptcyCaseGenerateDocumentsWrapper GotoGenerateDocuments()
		{
            var documentCategoriesModel = SubcutaneousDocumentSelectionControllerWrapper.GetSelectionTypeCategories(DocumentSelectionType.BankruptcyCase.Key);

			return new SubcutaneousBankruptcyCaseGenerateDocumentsWrapper(this, _caseModel.Id, documentCategoriesModel);
		}

		public SubcutaneousBankruptcyCaseClaimantNewWrapper NewPotentialClaimant()
		{
			return NewPotentialClaimant(TestObjects.AnyJurisdiction);
		}

		public SubcutaneousBankruptcyCaseClaimantNewWrapper NewPotentialClaimant(Jurisdiction jurisdiction)
		{
			_caseModel.Id.ShouldNotBeNull("Save the Case before adding a Claimant");
			_caseModel.Id.ShouldNotBeEqualTo("", "Save the Case before adding a Claimant");

            var mediator = IoCUtility.GetInstance<IMediator>();
            var model = mediator.Send(new SetupNewBankruptcyCaseClaimant.Request(_caseModel.Id)).Result;
            var jurisdictionKeyValue = GetJurisdictionsForTaxCollectionThatAreActiveDropDownList.GetItem(jurisdiction, false);
            jurisdictionKeyValue.Selected = true;
            model.Jurisdictions.Add(jurisdictionKeyValue);
			model.JurisdictionName = jurisdiction.PlaintiffLongName;
			model.ClientNoticeStatus.SelectedValue = GetClientNoticeStatusTypesDropDownList.GetItem(ClientNoticeStatusType.GetDefault());
			return new SubcutaneousBankruptcyCaseClaimantNewWrapper(model, this);
		}

		public SubcutaneousBankruptcyCaseNewTractWrapper NewTract()
		{
			_caseModel.Id.ShouldNotBeNull("Save the Bankruptcy Case before adding a Tract");
			_caseModel.Id.ShouldNotBeEqualTo("", "Save the Bankruptcy Case before adding a Tract");
            var tractModel = SubcutaneousBankruptcyTractControllerWrapper.New(_caseModel.Id);

			return new SubcutaneousBankruptcyCaseNewTractWrapper(tractModel, this);
		}

		public SubcutaneousBankruptcyEditCaseTractWrapper ReactivateTract(string tractId)
		{
			SubcutaneousBankruptcyTractControllerWrapper.Reactivate(tractId);
			var model = SubcutaneousBankruptcyTractControllerWrapper.Edit(tractId);

			return new SubcutaneousBankruptcyEditCaseTractWrapper(model, this);
		}

		public SubcutaneousBankruptcyCaseWrapper RemoveSuit(RemoveSuitFromBankruptcyCaseAngular.Request request)
		{
			request.Id = _caseDetailsModel.Id;
			var alert = SubcutaneousBankruptcyCaseControllerWrapper.RemoveSuitFromBankruptcyCase(request);

			WriteToConsole("result of saving Case: " + alert.Text);
			return this;
		}

		public SubcutaneousBankruptcyCaseWrapper Save()
		{
            _caseModel.Id.ShouldBeNull("call .Update() instead of .Save() for existing");
            var savedModel = SubcutaneousBankruptcyCaseControllerWrapper.Save(_caseModel);
			_caseModel.Id = savedModel.Id;
            _caseModel.Status.SelectedValue = new DropDownListItemModel(BankruptcyStatusType.GetFor(savedModel.Status).Key, null);
			_caseDetailsModel = savedModel;

			return this;
		}

		public SubcutaneousBankruptcyCaseWrapper Update()
        {
            SubcutaneousBankruptcyCaseControllerWrapper.Update(_caseModel);
            return this;
        }

		public SubcutaneousBankruptcyCaseWrapper Set(Action<BankruptcyCaseEditAngularModel> action)
		{
			action(_caseModel);
			return this;
		}

		private void SetRequiredFields()
		{
			if (_caseModel.CaseNumber.Length == 0)
			{
				_caseModel.CaseNumber = "11-11111";
			}
			if ((_caseModel.SigningAttorney.SelectedValue?.Id ?? 0) == 0)
			{
				var attorney =TestObjects.AnyAttorney;
				_caseModel.SigningAttorney.SelectedValue = new KeyValue(attorney.Id, attorney.Name);
			}
		}
	}
}