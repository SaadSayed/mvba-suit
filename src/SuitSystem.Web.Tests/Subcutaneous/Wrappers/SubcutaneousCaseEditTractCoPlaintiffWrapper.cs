using System;
using System.Linq;

using FluentAssert;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Tests.Core;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers
{
	public class SubcutaneousCaseNewTractCoPlaintiffWrapper : SubcutaneousCaseWrapperBase
	{
		private readonly TractCoPlaintiffModel2 _tractCoPlaintiffModel;

		public SubcutaneousCaseNewTractCoPlaintiffWrapper(TractCoPlaintiffModel2 tractCoPlaintiffModel, string caseIdentifier)
			: base(caseIdentifier)
		{
			_tractCoPlaintiffModel = tractCoPlaintiffModel;
			SetRequiredFields();
		}

		public SubcutaneousCaseEditTractCoPlaintiffWrapper Save()
		{
            _tractCoPlaintiffModel.Id.ShouldBeEqualTo(0, "call .Update() instead of .Save() for existing");
            var result = SubcutaneousTractCoPlaintiffControllerWrapper.Save(_tractCoPlaintiffModel);
			_tractCoPlaintiffModel.Id = result.Id;

			return new SubcutaneousCaseEditTractCoPlaintiffWrapper(_tractCoPlaintiffModel, CaseIdentifier);
		}


		public SubcutaneousCaseNewTractCoPlaintiffWrapper Set(Action<TractCoPlaintiffModel2> action)
		{
			action(_tractCoPlaintiffModel);
			return this;
		}

		private void SetRequiredFields()
		{
			if (string.IsNullOrEmpty(_tractCoPlaintiffModel.AccountNumber))
			{
				_tractCoPlaintiffModel.AccountNumber = NewTestObject.TractCoPlaintiff().AccountNumber;
			}
			if (_tractCoPlaintiffModel.CommonCoPlaintiff.SelectedValue?.Id == 0)
			{
				var commonCoPlaintiff =TestObjects.AnyCommonCoPlaintiff;
				_tractCoPlaintiffModel.CommonCoPlaintiff.SelectedValue = new KeyValue(commonCoPlaintiff.Id, commonCoPlaintiff.Name);
			}
		}

		public SubcutaneousCaseNewTractCoPlaintiffWrapper SelectACommonCoPlaintiff()
		{
			var commonCoPlaintiff =TestObjects.AnyCommonCoPlaintiff;
			_tractCoPlaintiffModel.CommonCoPlaintiff.SelectedValue = new KeyValue(commonCoPlaintiff.Id, commonCoPlaintiff.Name);
			return this;
		}
        
		public SubcutaneousCaseNewTractCoPlaintiffWrapper GetModel(CommonCoPlaintiffAmountType coPlaintiffAmountType, int year, Action<TractCoPlaintiffAmountModel2> action)
		{
			var tractCoPlaintiffAmount = _tractCoPlaintiffModel.TractCoPlaintiffAmounts.FirstOrDefault(x => x.Year == year && x.AmountTypeId == coPlaintiffAmountType.Id);
			action(tractCoPlaintiffAmount);
			return this;
		}

	}
	public class SubcutaneousCaseEditTractCoPlaintiffWrapper : SubcutaneousCaseWrapperBase
	{
		private TractCoPlaintiffModel2 _tractCoPlaintiffModel;

		public SubcutaneousCaseEditTractCoPlaintiffWrapper(TractCoPlaintiffModel2 tractCoPlaintiffModel, string caseIdentifier)
			: base(caseIdentifier)
		{
			_tractCoPlaintiffModel = tractCoPlaintiffModel;
			SetRequiredFields();
		}

		public SubcutaneousCaseEditTractCoPlaintiffWrapper Update()
		{
            _tractCoPlaintiffModel = SubcutaneousTractCoPlaintiffControllerWrapper.Update(_tractCoPlaintiffModel);
			return this;
		}

		public SubcutaneousCaseEditTractCoPlaintiffWrapper Set(Action<TractCoPlaintiffModel2> action)
		{
			action(_tractCoPlaintiffModel);
			return this;
		}

		private void SetRequiredFields()
		{
			if (string.IsNullOrEmpty(_tractCoPlaintiffModel.AccountNumber))
			{
				_tractCoPlaintiffModel.AccountNumber = NewTestObject.TractCoPlaintiff().AccountNumber;
			}
			if ((_tractCoPlaintiffModel.CommonCoPlaintiff.SelectedValue?.Id ?? 0) == 0)
			{
				var commonCoPlaintiff =TestObjects.AnyCommonCoPlaintiff;
				_tractCoPlaintiffModel.CommonCoPlaintiff.SelectedValue = new KeyValue(commonCoPlaintiff.Id, commonCoPlaintiff.Name);
			}
		}

		public SubcutaneousCaseEditTractCoPlaintiffWrapper SetCommonCoPlaintiff()
		{
			var commonCoPlaintiff =TestObjects.AnyCommonCoPlaintiff;
			_tractCoPlaintiffModel.CommonCoPlaintiff.SelectedValue = new KeyValue(commonCoPlaintiff.Id, commonCoPlaintiff.Name);
			return this;
		}

		public SubcutaneousCaseEditTractCoPlaintiffWrapper NewCoPlaintiffAmount(CommonCoPlaintiffAmountType coPlaintiffAmountType, int year, DateTime delinquencyDate, decimal baseAmount)
		{
			_tractCoPlaintiffModel.AddTractCoPlaintiffAmounts.Add(new TractCoPlaintiffAmountModel2
			{
				AmountTypeId = coPlaintiffAmountType.Id,
				DelinquencyDate = delinquencyDate,
				Year = year,
				BaseAmount = baseAmount
			});
			return new SubcutaneousCaseEditTractCoPlaintiffWrapper(_tractCoPlaintiffModel, CaseIdentifier);
		}

		public SubcutaneousCaseEditTractCoPlaintiffWrapper GetModel(CommonCoPlaintiffAmountType coPlaintiffAmountType, int year, Action<TractCoPlaintiffAmountModel2> action)
		{
			var tractCoPlaintiffAmount = _tractCoPlaintiffModel.TractCoPlaintiffAmounts.FirstOrDefault(x => x.Year == year && x.AmountTypeId == coPlaintiffAmountType.Id);
			action(tractCoPlaintiffAmount);
			return this;
		}

		public SubcutaneousCaseEditTractCoPlaintiffWrapper DeleteForYear(int year)
		{
			var request = new TractCoPlaintiffAmountRequestModel
			{
				Year = year,
				TractCoPlaintiffId = _tractCoPlaintiffModel.Id
			};

			var result = SubcutaneousTractCoPlaintiffControllerWrapper.DeleteForYear(request);
			WriteToConsole("result of deleting Co Plaintiff amounts for Year " + year + ": " + result.Text);

			return this;
		}

		public SubcutaneousCaseEditTractCoPlaintiffWrapper Delete(TractCoPlaintiffAmountModel2 tractCoPlaintiffAmountModel)
		{
			var result = SubcutaneousTractCoPlaintiffControllerWrapper.DeleteAmount(new TractCoPlaintiffAmountRequestModel{Id =tractCoPlaintiffAmountModel.Id});
			WriteToConsole("result of deleting Property Co Plaintiff Amount: " + result.Text);

			return this;
		}

		public SubcutaneousCaseEditTractCoPlaintiffWrapper UpdateAmounts(TractCoPlaintiffAmountModel2 tractCoPlaintiffAmountModel, decimal baseAmount)
		{
			tractCoPlaintiffAmountModel.BaseAmount = baseAmount;
            SubcutaneousTractCoPlaintiffControllerWrapper.UpdateAmounts(_tractCoPlaintiffModel);
            var tractCoPlaintiffAmount = _tractCoPlaintiffModel.TractCoPlaintiffAmounts.First(x => x.DelinquencyDate == tractCoPlaintiffAmountModel.DelinquencyDate && x.AmountTypeId == tractCoPlaintiffAmountModel.AmountTypeId);
			tractCoPlaintiffAmount.BaseAmount.ShouldBeEqualTo(baseAmount);
			return this;
		}
	}
}