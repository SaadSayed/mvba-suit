using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Controllers.Actions;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers
{
	public class SubcutaneousSaleWorkingSetReactivateTractsWrapper : SubcutaneousWrapperBase
	{
		private readonly CheckBoxListFormData _list;
		private readonly SaleModel2 _saleModel;

		public SubcutaneousSaleWorkingSetReactivateTractsWrapper(SaleModel2 saleModel)
		{
			_saleModel = saleModel;
			_list = new CheckBoxListFormData
			{
				Id = _saleModel.Id.ToString()
			};
		}

		public SubcutaneousSaleWorkingSetEditWrapper ReactivateTracts()
        {
            SubcutaneousSaleControllerWrapper.ReactivateTracts(_list);
            return new SubcutaneousSaleWorkingSetEditWrapper(_saleModel);
        }

		public SubcutaneousSaleWorkingSetReactivateTractsWrapper SelectTract(string tractId)
		{
			_list.ItemIds.Add(tractId);
			return this;
		}
	}
}