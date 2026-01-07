using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Controllers.Actions;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers
{
	public class SubcutaneousSaleWorkingSetRemoveTractsWrapper : SubcutaneousWrapperBase
	{
		private readonly CheckBoxListFormData _list;
		private readonly SaleModel2 _saleModel;

		public SubcutaneousSaleWorkingSetRemoveTractsWrapper(SaleModel2 saleModel)
		{
			_saleModel = saleModel;
			_list = new CheckBoxListFormData
			{
				Id = _saleModel.Id.ToString()
			};
		}

		public SubcutaneousSaleWorkingSetEditWrapper RemoveTractsFromSale(ReasonToRemoveTractFromSale reason)
		{
            _list.Reason = reason.Key;
            SubcutaneousSaleControllerWrapper.RemoveTracts(_list);
			return new SubcutaneousSaleWorkingSetEditWrapper(_saleModel);
		}

		public SubcutaneousSaleWorkingSetRemoveTractsWrapper SelectTract(string tractId)
		{
			_list.ItemIds.Add(tractId);
			return this;
		}
	}
}