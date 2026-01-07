using System;
using System.Linq;

using FluentAssert;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Models;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.EnterpriseData;
using SuitSystem.Core.Web.Actions.Bankruptcy;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Controllers.Actions.Bankruptcy;
using SuitSystem.Web.Tests.Service.SubstantialAccountService;
using SuitSystem.Web.Tests.Subcutaneous;

namespace SuitSystem.Tests.Slow.Subcutaneous.Bankruptcy.PropertyAccounts_React
{
    public static class Common
    {
        [CanBeNull]
        private static EnterprisePropertyAccount _account = null;

        public static void SetRequiredFields(BankruptcyPropertyAccountAngularModel model, BankruptcyTract bankruptcyTract)
        {
            model.AccountNumber = Guid.NewGuid().ToString();
            var jurisdiction = TestObjects.AnyJurisdiction;
            model.Jurisdiction = new DropDownListModel
            {
                SelectedValue = GetJurisdictionsForTaxCollectionThatAreActiveDropDownList.GetItem(jurisdiction)
            };
            model.TractId = bankruptcyTract.Id;
            model.PropertyType = new SemanticDropDownListModel
            {
                SelectedValue = new DropDownListItemModel
                {
                    Key = PropertyAccountType.Real.Key
                }
            };
        }

        public static void SetRequiredFields(BankruptcyPropertyAccountAngularModel model, BankruptcyTractAngularModel bankruptcyTract)
        {
            model.AccountNumber = Guid.NewGuid().ToString();
            var jurisdiction = TestObjects.AnyJurisdiction;
            model.Jurisdiction.SelectedValue = GetJurisdictionsForTaxCollectionThatAreActiveDropDownList.GetItem(jurisdiction);
            model.TractId = bankruptcyTract.Id.ToInt32();
            model.PropertyType.SelectedValue = new DropDownListItemModel
            {
                Key = PropertyAccountType.Real.Key
            };
        }

        public static void SetRequiredFields(CreateBankruptcyPropertyAccountReact.Request model, BankruptcyTractReactModel bankruptcyTract)
        {
            model.AccountNumber = Guid.NewGuid().ToString();
            var jurisdiction = TestObjects.AnyJurisdiction;
            model.JurisdictionKey = jurisdiction.Key;
            model.TractId = bankruptcyTract.Id;
            model.PropertyTypeKey = PropertyAccountType.Real.Key;
        }

        public static BankruptcyTract CreateCaseAndTract()
        {
            var @case = Case_Angular.Common.CreateBankruptcyCase();

            var bankruptcyTract = Tract_Angular.Common.CreateBankruptcyTract(@case);
            return bankruptcyTract;
        }

        public static BankruptcyPropertyAccount CreateBankruptcyPropertyAccount(BankruptcyTract tract, string accountNumber = "aaa")
        {
            var bankruptcyPropertyAccount = new BankruptcyPropertyAccount
            {
                AccountNumber = accountNumber
            };
            tract.BankruptcyPropertyAccounts.Add(bankruptcyPropertyAccount);
            bankruptcyPropertyAccount.BankruptcyTract = tract;
            Web.Tests.Subcutaneous.Wrappers.Subcutaneous.Repository.Save(bankruptcyPropertyAccount);
            return bankruptcyPropertyAccount;
        }

        public static TaxRecordAngularModel CreateTaxRecord()
        {
            return new TaxRecordAngularModel
            {
                BaseTax = 10,
                SubjurisdictionId = TestObjects.AnySubjurisdiction.Id,
                TaxYear = 2022
            };
        }

        public static void SetRequiredFields(CreateBankruptcyPropertyAccountReact.Request model, BankruptcyTract bankruptcyTract = null)
        {
            if (bankruptcyTract is null)
            {
                bankruptcyTract = CreateCaseAndTract();
            }
            model.AccountNumber = Guid.NewGuid().ToString();
            var jurisdiction = TestObjects.AnyJurisdiction;
            model.JurisdictionKey = jurisdiction.Key;
            model.TractId = bankruptcyTract.Id.ToString();
            // model.PropertyTypeKey = PropertyAccountType.Real.Key;
        }

        [NotNull]
        public static EnterprisePropertyAccount GetRandomEnterprisePropertyAccount()
        {
            if (!(_account is null))
            {
                // make sure it exists since this method is used across test classes and the base may remove it from ravendb during cleanup
                _account = IoCUtility.GetInstance<IMediator>().TryGetEnterprisePropertyAccount(_account.EnterprisePropertyAccountId);
            }
            if (_account is null)
            {
                var accounts = DataSetUp.GetAccounts();
                var withValidClientSitus = accounts.Where(x => !string.IsNullOrEmpty(x.ClientSitusAddress?.Street)).ToList();
                var withTaxRecords = withValidClientSitus.Where(x => x.TaxRecords.Any()).ToList();
                _account = withTaxRecords[new Random().Next(withTaxRecords.Count)];
                // ReSharper disable once PossibleNullReferenceException
                _account.EnterprisePropertyAccountId.ShouldNotBeNullOrEmpty();
                var ravenDbSaveService = IoCUtility.GetInstance<IRavenDbSaveService>();
                ravenDbSaveService.Save(_account);
            }

            return _account;
        }
    }
}