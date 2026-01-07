using System;

using NUnit.Framework;

using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers
{
    public class SubcutaneousSuitCaseEditPageWrapper : SubcutaneousCaseWrapperBase
	{
		private readonly SuitCaseEditModel _caseEditModel;

		public SubcutaneousSuitCaseEditPageWrapper(SuitCaseEditModel caseEditModel, string caseIdentifier)
        : base(caseIdentifier)
		{
            _caseEditModel = caseEditModel;

			SetRequiredFields();
		}

		public SubcutaneousSuitCaseEditPageWrapper GetModel(Action<SuitCaseEditModel> action)
		{
			action(_caseEditModel);
			return this;
		}

		public SubcutaneousCaseEditTractWrapper ReactivateTract(string tractId)
		{
			SubcutaneousTractControllerWrapper.Reactivate(tractId);
			var model = SubcutaneousTractControllerWrapper.Edit(tractId);

			return new SubcutaneousCaseEditTractWrapper(model, _caseEditModel.Id);
		}

		public SubcutaneousSuitCaseEditPageWrapper Update(string expectedMessage = null, bool expectSuccess = true)
		{
            Assert.That(_caseEditModel.Id, Is.Not.EqualTo("0"), "call .Save() for new cases");
            Assert.That(_caseEditModel.Id, Is.Not.Empty, "call .Save() for new cases");
            SubcutaneousCaseControllerWrapper.Update(_caseEditModel, expectedMessage, expectSuccess); // implicit

			return new SubcutaneousSuitCaseEditPageWrapper(_caseEditModel, CaseIdentifier);
		}

		public SubcutaneousSuitCaseEditPageWrapper Set(Action<SuitCaseEditModel> action)
		{
			action(_caseEditModel);
			return this;
		}

		public SubcutaneousSuitCaseEditPageWrapper SetDetails(Action<SuitCaseEditModel> action)
		{
			action(_caseEditModel);
			return this;
		}

		private void SetRequiredFields()
		{
			if (_caseEditModel.LegalAssistant.SelectedValue is null)
            {
                var anyLegalAssistant = TestObjects.AnyLegalAssistant;
                _caseEditModel.LegalAssistant.SelectedValue = GetActiveSuitLegalAssistantsDropDownList.GetItem(anyLegalAssistant);
            }
			if (_caseEditModel.SigningAttorney is null)
            {
                var anyAttorney = TestObjects.AnyAttorney;
                _caseEditModel.SigningAttorney = anyAttorney.Key;
            }
			if (_caseEditModel.County.SelectedValue is null)
            {
                var anyCounty = TestObjects.AnyCounty;
                _caseEditModel.County.SelectedValue = new KeyValue(anyCounty.Id, anyCounty.Key);
			}
		}

        public SubcutaneousSuitCaseDetailPageWrapper ReturnToCaseDetail()
        {
            return new SubcutaneousSuitCaseDetailPageWrapper(_caseEditModel.Id);
        }


    }
}