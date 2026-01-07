using System;
using System.Diagnostics;
using System.Linq;

using FluentAssert;

using JetBrains.Annotations;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Web.Actions.Bankruptcy;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers
{

    public class SubcutaneousBankruptcyCaseNewPropertyAccountWrapper : SubcutaneousBankruptcyCaseWrapperBase
    {
        private BankruptcyPropertyAccountAngularModel _propertyAccountModel;

        public SubcutaneousBankruptcyCaseNewPropertyAccountWrapper(BankruptcyPropertyAccountAngularModel propertyAccountModel, SubcutaneousBankruptcyCaseWrapper caseWrapper)
            : base(caseWrapper)
        {
            _propertyAccountModel = propertyAccountModel;
        }

        public SubcutaneousBankruptcyCaseNewPropertyAccountWrapper Set(Action<BankruptcyPropertyAccountAngularModel> action)
        {
            action(_propertyAccountModel);
            return this;
        }

        [NotNull]
        public SubcutaneousBankruptcyCaseEditPropertyAccountWrapper Save(string expectedMessage = null, bool expectSuccess = true)
        {
            _propertyAccountModel.Id.ShouldBeEqualTo(null, "call .Update() instead of .Save() for existing");
            var savedModel = SubcutaneousBankruptcyPropertyAccountControllerWrapper.Save(_propertyAccountModel, expectedMessage, expectSuccess);

            Subcutaneous.ProcessMessages();
            if (!expectSuccess)
            {
                // ReSharper disable once AssignNullToNotNullAttribute
                return null; // intentional, will throw if used
            }
            _propertyAccountModel = savedModel;

            return new SubcutaneousBankruptcyCaseEditPropertyAccountWrapper(_propertyAccountModel, BankruptcyCaseWrapper);
        }

        public SubcutaneousBankruptcyCaseEditPropertyAccountWrapper SaveWithActionFilter(bool setEnterpriseId = true)
        {
            var result = Save();

            if (setEnterpriseId)
            {
                var bankruptcyPropertyAccounts = IoCUtility.GetInstance<IRepository>().GetAll<BankruptcyPropertyAccount>().ToList();
                var repository = IoCUtility.GetInstance<IRepository>();
                foreach (var bankruptcyPropertyAccount in bankruptcyPropertyAccounts.Where(x => x.Id.ToString() == _propertyAccountModel.Id))
                {
                    bankruptcyPropertyAccount.EnterprisePropertyAccountId = $"{bankruptcyPropertyAccount.Jurisdiction.JurisdictionCode}_{bankruptcyPropertyAccount.AccountNumber}";
                    repository.Save(bankruptcyPropertyAccount);
                }
            }

            Subcutaneous.ProcessMessages();

            return result;
        }
    }

    public class SubcutaneousBankruptcyCaseEditPropertyAccountWrapper : SubcutaneousBankruptcyCaseWrapperBase
	{
		private BankruptcyPropertyAccountAngularModel _propertyAccountModel;

		public SubcutaneousBankruptcyCaseEditPropertyAccountWrapper(BankruptcyPropertyAccountAngularModel propertyAccountModel, SubcutaneousBankruptcyCaseWrapper caseWrapper)
			: base(caseWrapper)
		{
			_propertyAccountModel = propertyAccountModel;
		}

		public SubcutaneousBankruptcyCaseEditPropertyAccountWrapper Delete()
		{
            var alert = SubcutaneousBankruptcyPropertyAccountControllerWrapper.Delete(_propertyAccountModel.Id);

			WriteToConsole("result of deleting Property Account: " + alert.Text);

			return this;
		}

        public SubcutaneousBankruptcyCaseEditPropertyAccountWrapper Deactivate()
		{
            var alert = SubcutaneousBankruptcyPropertyAccountControllerWrapper.Deactivate(new DeactivateBankruptcyPropertyAccountAngular.Request
            {
                Id = _propertyAccountModel.Id
            });

			WriteToConsole("result of deactivating Tract: " + alert.Text);
			alert.IsSuccess().ShouldBeTrue();

			return this;
		}

        public SubcutaneousBankruptcyCaseEditPropertyAccountWrapper Reactivate()
		{
            var alert = SubcutaneousBankruptcyPropertyAccountControllerWrapper.Reactivate(new ReactivateBankruptcyPropertyAccountAngular.Request
            {
                Id = _propertyAccountModel.Id
            });

			WriteToConsole("result of reactivating Tract: " + alert.Text);
			alert.IsSuccess().ShouldBeTrue();

			return this;
		}

		public SubcutaneousBankruptcyCaseEditPropertyAccountWrapper NewPropertyTaxRecord(int subjurisdictionId, int taxYear, decimal baseTax, DateTime? delinquencyDate, bool isEstimate = false)
		{
			var taxRecord = new TaxRecordAngularModel
			{
				SubjurisdictionId = subjurisdictionId,
				TaxYear = taxYear,
				BaseTax = baseTax,
				DelinquencyDate = delinquencyDate,
				IsEstimate = isEstimate
			};
			_propertyAccountModel.AddTaxRecords.Add(taxRecord);
			return this;
		}

		public SubcutaneousBankruptcyEditCaseTractWrapper ReturnToBankruptcyTract()
		{
			var tractModel = SubcutaneousBankruptcyTractControllerWrapper.Edit(_propertyAccountModel.TractId.ToString());
			return new SubcutaneousBankruptcyEditCaseTractWrapper(tractModel, BankruptcyCaseWrapper);
		}

        public SubcutaneousBankruptcyCaseEditPropertyAccountWrapper GetModel(Action<BankruptcyPropertyAccountAngularModel> action)
        {
            action(_propertyAccountModel);
            return this;
        }

		public SubcutaneousBankruptcyCaseEditPropertyAccountWrapper GetModel(Subjurisdiction subjurisdiction, int taxYear, Action<TaxRecordAngularModel> action)
		{
			var propertyAccountModel = Subcutaneous.Repository.TryGet<BankruptcyPropertyAccount>(_propertyAccountModel.Id.ToInt32());
            Debug.Assert(propertyAccountModel != null, nameof(propertyAccountModel) + " != null");
            var bankruptcyTaxRecord = propertyAccountModel.BankruptcyTaxRecords.FirstOrDefault(x => x.TaxYear == taxYear && x.Subjurisdiction == subjurisdiction);
			if (!(bankruptcyTaxRecord is null))
			{
				var taxRecordModel = new TaxRecordAngularModel
				{
					Id = bankruptcyTaxRecord.Id,
					Key = bankruptcyTaxRecord.Key,
					TaxCalculationMonth = GetMonthsDropDownList.TryGetSelectedMonth(_propertyAccountModel.TaxCalculationMonth)?.MonthNumber??0,
					TaxCalculationYear = _propertyAccountModel.TaxCalculationYear
				};
				action(taxRecordModel);
			}
			return this;
		}

		public SubcutaneousBankruptcyCaseEditPropertyAccountWrapper UpdateBaseTax(int subjurisdictionId, int taxYear, decimal newBaseTax)
		{
			var taxRecordModel = _propertyAccountModel.TaxRecords.FirstOrDefault(x => x.TaxYear == taxYear && x.SubjurisdictionId == subjurisdictionId && !x.IsSubTotal && !x.IsTotal);
            Debug.Assert(taxRecordModel != null, nameof(taxRecordModel) + " != null");
            taxRecordModel.BaseTax = newBaseTax;

            _propertyAccountModel = SubcutaneousBankruptcyPropertyAccountControllerWrapper.Update(_propertyAccountModel);

			Subcutaneous.ProcessMessages();

			return this;
		}

        public SubcutaneousBankruptcyCaseEditPropertyAccountWrapper Update()
        {
            _propertyAccountModel = SubcutaneousBankruptcyPropertyAccountControllerWrapper.Update(_propertyAccountModel);

            return this;
        }

		public SubcutaneousBankruptcyCaseEditPropertyAccountWrapper UpdateWithActionFilter(bool setEnterpriseId = true)
		{
			Update();

			if (setEnterpriseId)
			{
				var bankruptcyPropertyAccounts = IoCUtility.GetInstance<IRepository>().GetAll<BankruptcyPropertyAccount>().ToList();
				var repository = IoCUtility.GetInstance<IRepository>();
				foreach (var bankruptcyPropertyAccount in bankruptcyPropertyAccounts.Where(x => x.Id.ToString() == _propertyAccountModel.Id))
				{
					bankruptcyPropertyAccount.EnterprisePropertyAccountId = $"{bankruptcyPropertyAccount.Jurisdiction.JurisdictionCode}_{bankruptcyPropertyAccount.AccountNumber}";
					repository.Save(bankruptcyPropertyAccount);
				}
			}

			Subcutaneous.ProcessMessages();

			return this;
		}

		public SubcutaneousBankruptcyCaseEditPropertyAccountWrapper SaveEstimatedTaxes(int taxYear, string expectedMessage = null, bool expectSuccess = true, int expectedStatusCode = 200)
		{
			var request = new CreateBankruptcyPropertyAccountEstimatedTaxesAngular.Request
            {
				PropertyAccountId = _propertyAccountModel.Id,
				TaxYear = taxYear.ToString()
			};
			var alert = SubcutaneousBankruptcyPropertyAccountControllerWrapper.SaveEstimatedTaxes(request, expectedMessage, expectSuccess, expectedStatusCode);
			WriteToConsole("result of saving estimated Property Tax Records: " + alert.Text);

			return this;
		}

		public SubcutaneousBankruptcyCaseEditPropertyAccountWrapper DeleteTaxRecord(TaxRecordAngularModel taxRecordModel)
		{
			var requestModel = new DeleteBankruptcyPropertyAccountTaxRecordAngular.Request
            {
				TaxRecordId = taxRecordModel.Id.ToString()
			};

			var alert = SubcutaneousBankruptcyPropertyAccountControllerWrapper.DeleteTaxRecord(requestModel);
			WriteToConsole("result of deleting Property Tax Record: " + alert.Text);

			return this;
		}

		public SubcutaneousBankruptcyCaseEditPropertyAccountWrapper DeleteForTaxYear(int taxYear)
		{
			var requestModel = new DeleteBankruptcyPropertyAccountTaxRecordsForTaxYearAngular.Request
            {
				TaxYear = taxYear.ToString(),
				PropertyAccountId = _propertyAccountModel.Id
			};
			var alert = SubcutaneousBankruptcyPropertyAccountControllerWrapper.DeleteForTaxYear(requestModel);
			WriteToConsole("result of deleting Property Tax Records for Year " + taxYear + ": " + alert.Text);
			alert.IsSuccess().ShouldBeTrue();

			return this;
        }

        public SubcutaneousBankruptcyCaseEditPropertyAccountWrapper Set(Action<BankruptcyPropertyAccountAngularModel> action)
        {
            action(_propertyAccountModel);
            return this;
        }
    }
}