using System;
using System.Collections.Generic;
using System.Linq;

using FluentAssert;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Controllers.Actions;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers
{
	public class SubcutaneousSaleWorkingSetEditWrapper : SubcutaneousWrapperBase
	{
		private readonly SaleModel2 _saleModel;
		private DisplayOrderModel _displayOrderModel;

		public SubcutaneousSaleWorkingSetEditWrapper(SaleModel2 saleModel)
		{
			_saleModel = saleModel;
		}

		public SubcutaneousWorkingSetListWrapper Delete(string expectedMessage = null, bool expectSuccess = true, int expectedStatusCode = 200)
		{
			var model = new DeleteModelWithIntId
			{
				Id = _saleModel.Id,
				Reason = GetReasonToRemoveTractFromSalesRadioButtonList.GetItem(ReasonToRemoveTractFromSale.Delete).Key
			};

			SubcutaneousSaleControllerWrapper.Delete(model.Id.ToString(), expectedMessage, expectSuccess, expectedStatusCode);
			return new SubcutaneousWorkingSetListWrapper();
		}

		public SubcutaneousSaleWorkingSetAddTractsWrapper GoToAddTracts()
		{
			return new SubcutaneousSaleWorkingSetAddTractsWrapper(_saleModel);
		}

		public SubcutaneousSaleWorkingSetReactivateTractsWrapper GoToReactivateTracts()
		{
			return new SubcutaneousSaleWorkingSetReactivateTractsWrapper(_saleModel);
		}

		public SubcutaneousSaleWorkingSetRemoveTractsWrapper GoToRemoveTracts()
		{
			return new SubcutaneousSaleWorkingSetRemoveTractsWrapper(_saleModel);
		}

		public SubcutaneousSaleWorkingSetCasesWrapper GoToSortCases()
		{
			return new SubcutaneousSaleWorkingSetCasesWrapper(_saleModel);
		}

		public SubcutaneousSaleWorkingSetTractEditWrapper GotoEditTract(string tractId)
		{
			var saleTractId = Subcutaneous.Repository.GetAll<SaleTract>().First(x => x.Tract.Id == tractId.ToInt32() && x.Sale.Id == _saleModel.Id).Id;
			var saleTractModel = SubcutaneousSaleControllerWrapper.EditSaleTract(saleTractId.ToString());
			return new SubcutaneousSaleWorkingSetTractEditWrapper(saleTractModel, _saleModel);
		}
		
		public SubcutaneousWorkingSetGenerateSaleDocumentsWrapper GotoGenerateDocuments()
		{
            var documentCategoriesModel = SubcutaneousDocumentSelectionControllerWrapper.GetSelectionTypeCategories(DocumentSelectionType.Sale.Key);

			return new SubcutaneousWorkingSetGenerateSaleDocumentsWrapper(_saleModel.Id, documentCategoriesModel);
		}

		public SubcutaneousSaleWorkingSetEditWrapper RemoveFromMyWorkingSets()
		{
			SubcutaneousWorkingSetsControllerWrapper.Remove(new ModelWithIntId{Id = _saleModel.WorkingSet.Id});
			_saleModel.WorkingSet = null;
			return this;
		}

		public SubcutaneousSaleWorkingSetEditWrapper AddSalesToMyWorkingSets()
		{
			var model = new CheckBoxListFormData
			{
				ItemIds = new List<string>{ _saleModel.Id.ToString()}
			};
			var alert = SubcutaneousSaleControllerWrapper.AddSalesToMyWorkingSets(model);
			if (alert.IsSuccess())
			{
				_saleModel.WorkingSet.IsInMyWorkingSet = true;
			}
			return this;
		}

		public SubcutaneousSaleWorkingSetEditWrapper Update()
		{
            _saleModel.Id.ShouldBeGreaterThan(0, "call .Save() instead of .Update() for new");
            SubcutaneousSaleControllerWrapper.Update(_saleModel);
			return this;
		}

		public SubcutaneousSaleWorkingSetEditWrapper Set(Action<SaleModel2> action)
		{
			action(_saleModel);
			return this;
		}

		public SubcutaneousSaleWorkingSetEditWrapper GetDisplayOrderModel(Action<DisplayOrderModel> action)
		{
			action(_displayOrderModel);
			return this;
		}

		public SubcutaneousSaleWorkingSetEditWrapper NormalizeWorkingSetCaseDisplayOrderNumbers(int workingSetId)
		{
			var sale = Subcutaneous.Mediator.GetAllSales().Single();

			_displayOrderModel = new DisplayOrderModel
			{
				Id = workingSetId
			};
			// set sale working set order
			sale.Cases.OrderByDescending(x => x.Id).ForEach(x => _displayOrderModel.SortOrder.Add(x.Case.Id));
			SubcutaneousWorkingSetsControllerWrapper.SortCases(_displayOrderModel);
			return this;
		}
	}
}