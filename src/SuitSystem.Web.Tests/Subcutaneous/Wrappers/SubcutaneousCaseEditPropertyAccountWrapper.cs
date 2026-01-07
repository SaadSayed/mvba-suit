using System;
using System.Diagnostics;
using System.Linq;

using FluentAssert;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Controllers.Actions.Suit;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers
{
	public class SubcutaneousCaseEditPropertyAccountWrapper : SubcutaneousCaseWrapperBase
	{
		private readonly BankruptcyPropertyAccountAngularModel _propertyAccountModel;
		private SuitCaseTractModel3 _tractModel;

		public SubcutaneousCaseEditPropertyAccountWrapper(BankruptcyPropertyAccountAngularModel propertyAccountModel, string caseIdentifier)
			: base(caseIdentifier)
		{
			_propertyAccountModel = propertyAccountModel;
		}

		public SubcutaneousCaseEditPropertyAccountWrapper Delete(string expectedMessage = null, bool expectSuccess = true, int expectedStatusCode = 200)
		{
            var alert = SubcutaneousTractPropertyAccountControllerWrapper.Delete(new ModelWithIntId{Id =_propertyAccountModel.Id.ToInt32()}, expectedMessage, expectSuccess, expectedStatusCode);

			WriteToConsole("result of deleting Property Account: " + alert.Text);

            Subcutaneous.ProcessMessages();

			return this;
		}

        public SubcutaneousCaseEditPropertyAccountWrapper Deactivate()
		{
			var alert = SubcutaneousTractPropertyAccountControllerWrapper.Deactivate(new ModelWithIntId{Id = _propertyAccountModel.Id.ToInt32() });
			WriteToConsole("result of deactivating Tract: " + alert.Text);
			alert.IsSuccess().ShouldBeTrue();

			Subcutaneous.ProcessMessages();
            return this;
		}

        public SubcutaneousCaseEditPropertyAccountWrapper Reactivate()
		{
            var alert = SubcutaneousTractPropertyAccountControllerWrapper.Reactivate(new ModelWithIntId{Id =_propertyAccountModel.Id.ToInt32() });

			WriteToConsole("result of reactivating Tract: " + alert.Text);
			alert.IsSuccess().ShouldBeTrue();

            Subcutaneous.ProcessMessages();
            return this;
		}

		public SubcutaneousCaseEditPropertyAccountWrapper NewPropertyTaxRecord(int subjurisdictionId, int taxYear, decimal baseTax, DateTime? delinquencyDate)
		{
			var taxRecord = new TaxRecordAngularModel
			{
				SubjurisdictionId = subjurisdictionId,
				TaxYear = taxYear,
				BaseTax = baseTax,
				DelinquencyDate = delinquencyDate
			};
			_propertyAccountModel.AddTaxRecords.Add(taxRecord);
			return this;
		}

		public SubcutaneousCaseEditTractWrapper ReturnToTract()
		{
			_tractModel = SubcutaneousTractControllerWrapper.Edit(_propertyAccountModel.TractId.ToString());
			return new SubcutaneousCaseEditTractWrapper(_tractModel, CaseIdentifier);
		}

		public SubcutaneousCaseEditTractWrapper GotoTract()
		{
			_tractModel = SubcutaneousTractControllerWrapper.Edit(_propertyAccountModel.TractId.ToString());
			return new SubcutaneousCaseEditTractWrapper(_tractModel, CaseIdentifier);
		}

		public SubcutaneousCaseEditPropertyAccountWrapper Update()
		{
            _propertyAccountModel.Id.ShouldNotBeEqualTo(null, "call .Save() instead of .Update() for new");
            SubcutaneousTractPropertyAccountControllerWrapper.Update(_propertyAccountModel);

			Subcutaneous.ProcessMessages();
            _propertyAccountModel.AddTaxRecords.Clear();

            return this;
		}

		public SubcutaneousCaseEditPropertyAccountWrapper CalculateTotalDue(TaxRecordAngularModel taxRecordModel, decimal baseTax)
		{
			taxRecordModel.BaseTax = baseTax;
			var currentDate = Subcutaneous.SystemService.CurrentDateTime;
			var request = new TaxRecordRequestModel
			{
				TaxRecordId = taxRecordModel.Id,
				Key = taxRecordModel.Key,
				BaseTax = baseTax,
				TaxCalculationMonth = currentDate.Month,
				TaxCalculationYear = currentDate.Year
			};
			var totalDue = SubcutaneousTractPropertyAccountControllerWrapper.CalculateTotalDue(request);
			totalDue.Total.BaseTax.ShouldBeEqualTo(baseTax);
			totalDue.Total.TotalDue.ShouldBeGreaterThan(baseTax);
			WriteToConsole("result of updating Property Tax Record: " + totalDue.Alert.Text);

			return this;
		}

		public SubcutaneousCaseEditPropertyAccountWrapper DeleteTaxRecord(TaxRecordAngularModel taxRecordModel)
		{
			var alert = SubcutaneousTractPropertyAccountControllerWrapper.DeleteTaxRecord(new TaxRecordRequestModel{TaxRecordId = taxRecordModel.Id});
			WriteToConsole("result of deleting Property Tax Record: " + alert.Text);
			alert.IsSuccess().ShouldBeTrue();

			return this;
		}

		public SubcutaneousCaseEditPropertyAccountWrapper DeleteForTaxYear(int taxYear)
		{
			var requestModel = new TaxRecordRequestModel
			{
				TaxYear = taxYear,
				PropertyAccountId = _propertyAccountModel.Id.ToInt32()
            };
			var alert = SubcutaneousTractPropertyAccountControllerWrapper.DeleteForTaxYear(requestModel);
			WriteToConsole("result of deleting Property Tax Records for Year " + taxYear + ": " + alert.Text);
			alert.IsSuccess().ShouldBeTrue();

			return this;
		}

		public SubcutaneousCaseEditPropertyAccountWrapper GetTaxRecordModel(Subjurisdiction subjurisdiction, int taxYear, Action<TaxRecordAngularModel> action)
		{
			var propertyAccountModel = Subcutaneous.Repository.TryGet<TractPropertyAccount>(_propertyAccountModel.Id.ToInt32());
            Debug.Assert(propertyAccountModel != null, nameof(propertyAccountModel) + " != null");
            var taxRecord = propertyAccountModel.TractTaxRecords.FirstOrDefault(x => x.TaxYear == taxYear && x.Subjurisdiction == subjurisdiction);
			if (!(taxRecord is null))
			{
				var taxRecordModel = new TaxRecordAngularModel
				{
					Id = taxRecord.Id,
					Key = taxRecord.Key,
					TaxCalculationMonth = GetMonthsDropDownList.TryGetSelectedMonth(_propertyAccountModel.TaxCalculationMonth)?.MonthNumber??0,
					TaxCalculationYear = _propertyAccountModel.TaxCalculationYear
				};
				action(taxRecordModel);
			}
			return this;
		}

		public SubcutaneousCaseEditPropertyAccountWrapper Set(Action<BankruptcyPropertyAccountAngularModel> action)
		{
			action(_propertyAccountModel);
			return this;
		}
	}
}