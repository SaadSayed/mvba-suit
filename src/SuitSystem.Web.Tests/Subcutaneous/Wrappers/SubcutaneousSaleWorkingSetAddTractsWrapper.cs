using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Controllers.Actions;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers
{
	public class SubcutaneousSaleWorkingSetAddTractsWrapper : SubcutaneousWrapperBase
	{
		private readonly CheckBoxListFormData _list;
		private readonly SaleModel2 _saleModel;

		public SubcutaneousSaleWorkingSetAddTractsWrapper(SaleModel2 saleModel)
		{
			_saleModel = saleModel;
			_list = new CheckBoxListFormData
			{
				Id = _saleModel.Id.ToString()
			};
		}

		public SubcutaneousSaleWorkingSetEditWrapper AddTractsToSale()
        {
            SubcutaneousSaleControllerWrapper.AddTracts(_list);

            return new SubcutaneousSaleWorkingSetEditWrapper(_saleModel);
        }

		public SubcutaneousSaleWorkingSetAddTractsWrapper SelectTract(string tractId)
		{
			_list.ItemIds.Add(tractId);
			return this;
		}
	}

	public class SubcutaneousSaleWorkingSetCasesWrapper : SubcutaneousWrapperBase
	{
		private readonly CheckBoxListFormData _list;
		private readonly SaleModel2 _saleModel;

		public SubcutaneousSaleWorkingSetCasesWrapper(SaleModel2 saleModel)
		{
			_saleModel = saleModel;
			_list = new CheckBoxListFormData
			{
				Id = _saleModel.Id.ToString()
			};
		}

// ReSharper disable UnusedParameter.Global
		public SubcutaneousSaleWorkingSetCasesWrapper RemoveCaseFromSale(SuitCaseEditModel @case)
// ReSharper restore UnusedParameter.Global
        {
            SubcutaneousSaleControllerWrapper.RemoveCases(_list);
            return this;
        }

		public SubcutaneousSaleWorkingSetCasesWrapper SelectCase(SuitCaseEditModel caseModel)
		{
			_list.ItemIds.Add(caseModel.Id);
			return this;
		}
	}
}