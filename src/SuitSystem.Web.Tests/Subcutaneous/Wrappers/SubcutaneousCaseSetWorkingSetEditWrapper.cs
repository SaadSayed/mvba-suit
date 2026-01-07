using System;
using System.Collections.Generic;
using System.Linq;

using FluentAssert;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers
{
	public class SubcutaneousCaseSetWorkingSetEditWrapper : SubcutaneousWrapperBase
	{
		private readonly CaseSetWorkingSetModel _caseSetWorkingSetModel;
		private IList<string> _selectedCases = new List<string>();
		private DisplayOrderModel _displayOrderModel;

		public SubcutaneousCaseSetWorkingSetEditWrapper(CaseSetWorkingSetModel caseSetWorkingSetModel)
		{
			_caseSetWorkingSetModel = caseSetWorkingSetModel;
		}

		public SubcutaneousWorkingSetListWrapper Delete()
        {
            SubcutaneousWorkingSetsControllerWrapper.Remove(new ModelWithIntId{Id = _caseSetWorkingSetModel.WorkingSetId});
            return new SubcutaneousWorkingSetListWrapper();
        }

		public SubcutaneousWorkingSetGenerateDocumentsWrapper GotoGenerateDocuments(string expectedMessage = null, bool expectSuccess = true, int expectedStatusCode = 200)
		{
			var model = new ValidateDocumentGenerationAngular.Request
			{
				EntityId = _caseSetWorkingSetModel.WorkingSetId.ToString(),
				EntityType = DocumentSelectionType.CaseSet.Key,
				SelectedItemIds = _selectedCases.Select(x=>x.ToString()).ToList()
			};

			SubcutaneousDocumentSelectionControllerWrapper.ValidateSelectionTypeCategories(model, expectedMessage, expectSuccess, expectedStatusCode);

			var documentCategoriesModel = SubcutaneousDocumentSelectionControllerWrapper.GetSelectionTypeCategories(DocumentSelectionType.CaseSet.Key);
			return new SubcutaneousWorkingSetGenerateDocumentsWrapper(_caseSetWorkingSetModel.WorkingSetId, _selectedCases, documentCategoriesModel);
		}

		public SubcutaneousWorkingSetGenerateDocumentsWrapper GotoGenerateDocumentsButIgnoreInformationalMessage()
		{
			var model = new ValidateDocumentGenerationAngular.Request
			{
				EntityId = _caseSetWorkingSetModel.WorkingSetId.ToString(),
				EntityType = DocumentSelectionType.CaseSet.Key,
				SelectedItemIds = _selectedCases.Select(x=>x.ToString()).ToList()
			};

			var validation = SubcutaneousDocumentSelectionControllerWrapper.ValidateSelectionTypeCategories(model, expectedStatusCode: 422);
			try
			{
				validation.IsWarning().ShouldBeTrue();
			}
			catch
			{
				throw new ArgumentException("expected message type Success but was Failure with message: Failure: " + validation.Text);
			}

			var documentCategoriesModel = SubcutaneousDocumentSelectionControllerWrapper.GetSelectionTypeCategories(DocumentSelectionType.CaseSet.Key);
			return new SubcutaneousWorkingSetGenerateDocumentsWrapper(_caseSetWorkingSetModel.WorkingSetId, _selectedCases, documentCategoriesModel);
		}

		public SubcutaneousCaseSetWorkingSetEditWrapper RemoveFromWorkingSet()
		{
			var checkBoxListFormData = new CheckBoxListFormData
				{
					Id = _caseSetWorkingSetModel.WorkingSetId.ToString(),
					ItemIds = _selectedCases.Select(x=>x.ToString()).ToList()
				};
			SubcutaneousWorkingSetsControllerWrapper.RemoveCases(checkBoxListFormData);
			return this;
		}

		public SubcutaneousCaseSetWorkingSetEditWrapper Select(string caseId)
		{
			_selectedCases.Add(caseId);
			return this;
		}

		public SubcutaneousCaseSetWorkingSetEditWrapper SelectAll()
		{
			var caseSet = Subcutaneous.Mediator.GetCaseSet(_caseSetWorkingSetModel.Id);
			var selectedCases = new UserSelectedCasesModel
				{
					Cases = caseSet.GetOrderedCases().Select(x=> x.Id.ToString()).ToList()
				};
			_selectedCases = selectedCases.Cases;
			return this;
		}

		public SubcutaneousCaseSetWorkingSetEditWrapper GetDisplayOrderModel(Action<DisplayOrderModel> action)
		{
			action(_displayOrderModel);
			return this;
		}

		public SubcutaneousCaseSetWorkingSetEditWrapper NormalizeWorkingSetCaseDisplayOrderNumbers(int workingSetId)
		{
			var caseSet = Subcutaneous.Repository.GetAll<CaseSet>().Single();

			_displayOrderModel = new DisplayOrderModel
			{
				Id = workingSetId
			};
			// set case set working set order
			caseSet.Cases.OrderByDescending(x => x.Id).ForEach(x => _displayOrderModel.SortOrder.Add(x.Case.Id));
			SubcutaneousWorkingSetsControllerWrapper.SortCases(_displayOrderModel);
			return this;
		}
	}
}