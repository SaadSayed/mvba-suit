using System;

using FluentAssert;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Controllers.Actions;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers
{
	public class SubcutaneousSaleWorkingSetTractEditWrapper
	{
		private readonly SaleModel2 _saleModel;
		private readonly SaleTractModel2 _saleTractModel;

		public SubcutaneousSaleWorkingSetTractEditWrapper(SaleTractModel2 saleTractModel, SaleModel2 saleModel)
		{
			_saleTractModel = saleTractModel;
			_saleModel = saleModel;
		}

		public SubcutaneousSaleWorkingSetEditWrapper ReactivateTract()
        {
            SubcutaneousSaleControllerWrapper.ReactivateTract(_saleTractModel.Id.ToString());
            return new SubcutaneousSaleWorkingSetEditWrapper(_saleModel);
        }

		public SubcutaneousSaleWorkingSetEditWrapper RemoveTractFromSale()
		{
			var model = new DeleteModelWithIntId
			{
				Id = _saleTractModel.Id,
				Reason = GetReasonToRemoveTractFromSalesRadioButtonList.GetItem(ReasonToRemoveTractFromSale.Delete).Key
			};
			SubcutaneousSaleControllerWrapper.RemoveTract(model);
			return new SubcutaneousSaleWorkingSetEditWrapper(_saleModel);
		}

		public SubcutaneousSaleWorkingSetEditWrapper ReturnToSale()
		{
			return new SubcutaneousSaleWorkingSetEditWrapper(_saleModel);
		}

		public SubcutaneousSaleWorkingSetTractEditWrapper Update()
		{
            _saleTractModel.Id.ShouldBeGreaterThan(0, "call .Save() instead of .Update() for new");
            SubcutaneousSaleControllerWrapper.UpdateSaleTract(_saleTractModel);
			return this;
		}

		public SubcutaneousSaleWorkingSetTractEditWrapper Set(Action<SaleTractModel2> action)
		{
			action(_saleTractModel);
			return this;
		}
	}
}