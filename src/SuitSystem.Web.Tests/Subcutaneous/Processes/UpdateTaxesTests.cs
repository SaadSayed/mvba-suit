using System;
using System.Collections.Generic;
using System.Linq;

using FluentAssert;

using JetBrains.Annotations;

using MediatR;

using NUnit.Framework;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Common.Messaging.SuitSystem.Messages;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Models;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.EnterpriseData;
using SuitSystem.Core.Web.Extensions;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers;

using Address = SuitSystem.Core.Common.Messaging.SuitSystem.Messages.Address;

namespace SuitSystem.Web.Tests.Subcutaneous.Processes
{
	[UsedImplicitly]
	public class UpdateTaxesTests
	{
		[TestFixture]
		public class UpdateTaxes : SubcutaneousIntegrationTestWithRepositoryAndFileSystemResetBeforeEachTest
		{
			[Test][Retry(2)]
			public void Given_that_the_property_account_was_hand_entered_in_suit_and_does_not_exist_in_Enterprise()
			{
				var jurisdiction = TestObjects.AnyJurisdiction;
				jurisdiction.JurisdictionCode = "L411";
				jurisdiction.BaseTaxType = BaseTaxType.Total;

				const int taxYear = 2011;
				const int baseTax = 243;
				const string accountNumber = "123123";
				var anySubjurisdiction = TestObjects.AnySubjurisdiction;
				anySubjurisdiction.Jurisdiction = jurisdiction;
				var caseWrapper = Wrappers.Subcutaneous
					.NewSuit()
					.Save()
                    .ReturnToCase()
					.NewPlaintiff()
					.Save()
					.ReturnToCase()
					.NewTract()
					.Save()
					.NewPropertyAccount()
					.Set(x => x.AccountNumber = accountNumber)
					.Save(false)
					.NewPropertyTaxRecord(anySubjurisdiction.Id, taxYear, baseTax, DateTimeExtensions.GetDelinquencyDate(taxYear))
					.Update()
					.ReturnToCase();

				var tractPropertyAccounts = Wrappers.Subcutaneous.Repository.GetAll<TractPropertyAccount>();
				var propertyAccount = tractPropertyAccounts.First();
				var propertyAccount2 = tractPropertyAccounts.Last();

				caseWrapper
					.UpdateTaxes()
					.CheckAllTaxRecords()
					.Save();

				propertyAccount.EnterprisePropertyAccountId.ShouldBeNull();
				propertyAccount2.EnterprisePropertyAccountId.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_that_the_property_accounts_were_hand_entered_in_suit_and_do_not_exist_in_Enterprise()
			{
				var jurisdiction = TestObjects.AnyJurisdiction;
				jurisdiction.JurisdictionCode = "L411";
				jurisdiction.BaseTaxType = BaseTaxType.Mois;

				const int taxYear = 2011;
				const int baseTax = 243;

				const string accountNumber1 = "123123";
				const string accountNumber2 = "789789";
				var anySubjurisdiction = TestObjects.AnySubjurisdiction;
				anySubjurisdiction.Jurisdiction = jurisdiction;
				var caseWrapper = Wrappers.Subcutaneous
					.NewSuit()
					.Save()
                    .ReturnToCase()
                    .NewPlaintiff()
					.Save()
					.ReturnToCase()
					.NewTract()
					.Save()
					.NewPropertyAccount()
					.Set(x => x.AccountNumber = accountNumber1)
					.Save(false)
					.NewPropertyTaxRecord(anySubjurisdiction.Id, taxYear, baseTax, DateTimeExtensions.GetDelinquencyDate(taxYear))
					.Update()
					.ReturnToCase()
					.NewTract()
					.Save()
					.NewPropertyAccount()
					.Set(x => x.AccountNumber = accountNumber2)
					.Save(false)
					.NewPropertyTaxRecord(anySubjurisdiction.Id, taxYear, baseTax, DateTimeExtensions.GetDelinquencyDate(taxYear))
					.Update()
					.ReturnToCase();

				var tractPropertyAccounts = Wrappers.Subcutaneous.Repository.GetAll<TractPropertyAccount>();
				var propertyAccount = tractPropertyAccounts.First();
				var propertyAccount2 = tractPropertyAccounts.Last();

				caseWrapper
					.UpdateTaxes()
					.CheckAllTaxRecords()
					.Save();

				propertyAccount.EnterprisePropertyAccountId.ShouldBeNull();
				propertyAccount2.EnterprisePropertyAccountId.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_there_are_changes_to_delinquency_date_in_tax_records_in_Enterprise_and_Jurisdiction_tax_type_is_MOIS_and_account_is_not_linked_and_matching_with_non_random_enterprise_property_account_id()
			{
				var jurisdiction = TestObjects.AnyJurisdiction;
				jurisdiction.JurisdictionCode = "L1";
				jurisdiction.BaseTaxType = BaseTaxType.Mois;
				const int taxYear = 2011;
				const int baseTax = 243;
				const decimal enterpriseBaseTax = baseTax;
				const decimal enterpriseInterestSinkingTax = baseTax;
				const decimal enterpriseMaintenanceOperationsTax = 0;
				var enterpriseDelinquencyDate = new DateTime(2012, 6, 1);
				const int enterpriseTaxYear = taxYear;
				InjectPropertyAccountIntoRavenDb(enterpriseMaintenanceOperationsTax,
					enterpriseTaxYear,
					enterpriseBaseTax,
					enterpriseInterestSinkingTax,
					jurisdiction.Key,
					enterpriseDelinquencyDate);
				var anySubjurisdiction = TestObjects.AnySubjurisdiction;
				anySubjurisdiction.Jurisdiction = jurisdiction;

				var caseWrapper = Wrappers.Subcutaneous
					.NewSuit()
					.Save()
                    .ReturnToCase()
                    .NewPlaintiff()
					.Save()
					.ReturnToCase()
					.NewTract()
					.Save()
					.NewPropertyAccount()
					.Set(x => x.AccountNumber = "123123")
					.Save(false)
					.NewPropertyTaxRecord(anySubjurisdiction.Id, taxYear, baseTax, DateTimeExtensions.GetDelinquencyDate(taxYear))
					.Update()
					.ReturnToCase();

				var propertyAccount = Wrappers.Subcutaneous.Repository.GetAll<TractPropertyAccount>().Single();

				caseWrapper
					.UpdateTaxes()
					.CheckAllTaxRecords()
					.Save();

				var tractTaxRecord = propertyAccount.TractTaxRecords.First();
				tractTaxRecord.BaseTax.ShouldBeEqualTo(enterpriseInterestSinkingTax + enterpriseMaintenanceOperationsTax);
				tractTaxRecord.DelinquencyDate.ShouldBeEqualTo(new DateTime(2012, 2, 1));
			}
			[Test][Retry(2)]
			public void Given_there_are_changes_to_delinquency_date_in_tax_records_in_Enterprise_and_Jurisdiction_tax_type_is_MOIS_and_account_is_not_linked_and_matching_with_random_enterprise_property_account_id()
			{
				var jurisdiction = TestObjects.AnyJurisdiction;
				jurisdiction.JurisdictionCode = "L1";
				jurisdiction.BaseTaxType = BaseTaxType.Mois;
				const int taxYear = 2011;
				const int baseTax = 243;
				const decimal enterpriseBaseTax = baseTax;
				const decimal enterpriseInterestSinkingTax = baseTax;
				const decimal enterpriseMaintenanceOperationsTax = 0;
				var enterpriseDelinquencyDate = new DateTime(2012, 6, 1);
				const int enterpriseTaxYear = taxYear;
				InjectPropertyAccountIntoRavenDb(enterpriseMaintenanceOperationsTax,
					enterpriseTaxYear,
					enterpriseBaseTax,
					enterpriseInterestSinkingTax,
					jurisdiction.Key,
					enterpriseDelinquencyDate,
                    useRandomEnterprisePropertyAccountId:true);
				var anySubjurisdiction = TestObjects.AnySubjurisdiction;
				anySubjurisdiction.Jurisdiction = jurisdiction;

				var caseWrapper = Wrappers.Subcutaneous
					.NewSuit()
					.Save()
                    .ReturnToCase()
                    .NewPlaintiff()
					.Save()
					.ReturnToCase()
					.NewTract()
					.Save()
					.NewPropertyAccount()
					.Set(x => x.AccountNumber = "123123")
					.Save(false, useRandomEnterprisePropertyAccountId: true)
					.NewPropertyTaxRecord(anySubjurisdiction.Id, taxYear, baseTax, DateTimeExtensions.GetDelinquencyDate(taxYear))
					.Update()
					.ReturnToCase();

				var propertyAccount = Wrappers.Subcutaneous.Repository.GetAll<TractPropertyAccount>().Single();

				caseWrapper
					.UpdateTaxes()
					.CheckAllTaxRecords()
					.Save();

				var tractTaxRecord = propertyAccount.TractTaxRecords.First();
				tractTaxRecord.BaseTax.ShouldBeEqualTo(enterpriseInterestSinkingTax + enterpriseMaintenanceOperationsTax);
				tractTaxRecord.DelinquencyDate.ShouldBeEqualTo(new DateTime(2012, 2, 1));
			}
			[Test][Retry(2)]
			public void Given_there_are_changes_to_delinquency_date_in_tax_records_in_Enterprise_and_Jurisdiction_tax_type_is_MOIS_and_account_is_linked_and_matching_with_non_random_enterprise_property_account_id()
			{
				var jurisdiction = TestObjects.AnyJurisdiction;
				jurisdiction.JurisdictionCode = "L1";
				jurisdiction.BaseTaxType = BaseTaxType.Mois;
				const int taxYear = 2011;
				const int baseTax = 243;
				const decimal enterpriseBaseTax = baseTax;
				const decimal enterpriseInterestSinkingTax = baseTax;
				const decimal enterpriseMaintenanceOperationsTax = 0;
				var enterpriseDelinquencyDate = new DateTime(2012, 6, 1);
				const int enterpriseTaxYear = taxYear;
				var enterprisePropertyAccount = InjectPropertyAccountIntoRavenDb(enterpriseMaintenanceOperationsTax,
					enterpriseTaxYear,
					enterpriseBaseTax,
					enterpriseInterestSinkingTax,
					jurisdiction.Key,
					enterpriseDelinquencyDate);
				var anySubjurisdiction = TestObjects.AnySubjurisdiction;
				anySubjurisdiction.Jurisdiction = jurisdiction;

				var caseWrapper = Wrappers.Subcutaneous
					.NewSuit()
					.Save()
                    .ReturnToCase()
                    .NewPlaintiff()
					.Save()
					.ReturnToCase()
					.NewTract()
					.Save()
					.NewPropertyAccount()
					.Set(x => x.AccountNumber = "123123")
					.Save(false)
					.NewPropertyTaxRecord(anySubjurisdiction.Id, taxYear, baseTax, DateTimeExtensions.GetDelinquencyDate(taxYear))
					.Update()
					.ReturnToCase();

				var propertyAccount = Wrappers.Subcutaneous.Repository.GetAll<TractPropertyAccount>().Single();
                propertyAccount.EnterprisePropertyAccountId = enterprisePropertyAccount.EnterprisePropertyAccountId;

                caseWrapper
					.UpdateTaxes()
					.CheckAllTaxRecords()
					.Save();

				var tractTaxRecord = propertyAccount.TractTaxRecords.First();
				tractTaxRecord.BaseTax.ShouldBeEqualTo(enterpriseInterestSinkingTax + enterpriseMaintenanceOperationsTax);
				tractTaxRecord.DelinquencyDate.ShouldBeEqualTo(enterpriseDelinquencyDate);
			}
			[Test][Retry(2)]
			public void Given_there_are_changes_to_delinquency_date_in_tax_records_in_Enterprise_and_Jurisdiction_tax_type_is_MOIS_and_account_is_linked_and_matching_with_random_enterprise_property_account_id()
			{
				var jurisdiction = TestObjects.AnyJurisdiction;
				jurisdiction.JurisdictionCode = "L1";
				jurisdiction.BaseTaxType = BaseTaxType.Mois;
				const int taxYear = 2011;
				const int baseTax = 243;
				const decimal enterpriseBaseTax = baseTax;
				const decimal enterpriseInterestSinkingTax = baseTax;
				const decimal enterpriseMaintenanceOperationsTax = 0;
				var enterpriseDelinquencyDate = new DateTime(2012, 6, 1);
				const int enterpriseTaxYear = taxYear;
				var enterprisePropertyAccount = InjectPropertyAccountIntoRavenDb(enterpriseMaintenanceOperationsTax,
					enterpriseTaxYear,
					enterpriseBaseTax,
					enterpriseInterestSinkingTax,
					jurisdiction.Key,
					enterpriseDelinquencyDate,
                    useRandomEnterprisePropertyAccountId:true);
				var anySubjurisdiction = TestObjects.AnySubjurisdiction;
				anySubjurisdiction.Jurisdiction = jurisdiction;

				var caseWrapper = Wrappers.Subcutaneous
					.NewSuit()
					.Save()
                    .ReturnToCase()
                    .NewPlaintiff()
					.Save()
					.ReturnToCase()
					.NewTract()
					.Save()
					.NewPropertyAccount()
					.Set(x => x.AccountNumber = "123123")
					.Save(false, useRandomEnterprisePropertyAccountId: true)
					.NewPropertyTaxRecord(anySubjurisdiction.Id, taxYear, baseTax, DateTimeExtensions.GetDelinquencyDate(taxYear))
					.Update()
					.ReturnToCase();

				var propertyAccount = Wrappers.Subcutaneous.Repository.GetAll<TractPropertyAccount>().Single();
                propertyAccount.EnterprisePropertyAccountId = enterprisePropertyAccount.EnterprisePropertyAccountId;

                caseWrapper
					.UpdateTaxes()
					.CheckAllTaxRecords()
					.Save();

				var tractTaxRecord = propertyAccount.TractTaxRecords.First();
				tractTaxRecord.BaseTax.ShouldBeEqualTo(enterpriseInterestSinkingTax + enterpriseMaintenanceOperationsTax);
				tractTaxRecord.DelinquencyDate.ShouldBeEqualTo(enterpriseDelinquencyDate);
			}

			[Test][Retry(2)]
			public void Given_there_are_changes_to_delinquency_date_in_tax_records_in_Enterprise_and_Jurisdiction_tax_type_is_Total_and_account_is_not_linked_and_matching_with_non_random_enterprise_property_account_id()
			{
				var jurisdiction = TestObjects.AnyJurisdiction;
				jurisdiction.JurisdictionCode = "L1";
				jurisdiction.BaseTaxType = BaseTaxType.Total;
				const int taxYear = 2011;
				const int baseTax = 243;

				const decimal enterpriseBaseTax = baseTax;
				const decimal enterpriseInterestSinkingTax = baseTax;
				const decimal enterpriseMaintenanceOperationsTax = 0;
				var enterpriseDelinquencyDate = new DateTime(2012, 6, 1);
				const int enterpriseTaxYear = taxYear;
				InjectPropertyAccountIntoRavenDb(enterpriseMaintenanceOperationsTax,
					enterpriseTaxYear,
					enterpriseBaseTax,
					enterpriseInterestSinkingTax,
					jurisdiction.Key,
					enterpriseDelinquencyDate);
				var anySubjurisdiction = TestObjects.AnySubjurisdiction;
				anySubjurisdiction.Jurisdiction = jurisdiction;
				var caseWrapper = Wrappers.Subcutaneous
					.NewSuit()
					.Save()
                    .ReturnToCase()
                    .NewPlaintiff()
					.Save()
					.ReturnToCase()
					.NewTract()
					.Save()
					.NewPropertyAccount()
					.Set(x => x.AccountNumber = "123123")
					.Save(false)
					.NewPropertyTaxRecord(anySubjurisdiction.Id, taxYear, baseTax, DateTimeExtensions.GetDelinquencyDate(taxYear))
					.Update()
					.ReturnToCase();

				var propertyAccount = Wrappers.Subcutaneous.Repository.GetAll<TractPropertyAccount>().First();

				caseWrapper
					.UpdateTaxes()
					.CheckAllTaxRecords()
					.Save();

				var tractTaxRecord = propertyAccount.TractTaxRecords.First();
				tractTaxRecord.DelinquencyDate.ShouldBeEqualTo(new DateTime(2012, 2, 1));
				tractTaxRecord.BaseTax.ShouldBeEqualTo(baseTax);
			}
			[Test][Retry(2)]
			public void Given_there_are_changes_to_delinquency_date_in_tax_records_in_Enterprise_and_Jurisdiction_tax_type_is_Total_and_account_is_not_linked_and_matching_with_random_enterprise_property_account_id()
			{
				var jurisdiction = TestObjects.AnyJurisdiction;
				jurisdiction.JurisdictionCode = "L1";
				jurisdiction.BaseTaxType = BaseTaxType.Total;
				const int taxYear = 2011;
				const int baseTax = 243;

				const decimal enterpriseBaseTax = baseTax;
				const decimal enterpriseInterestSinkingTax = baseTax;
				const decimal enterpriseMaintenanceOperationsTax = 0;
				var enterpriseDelinquencyDate = new DateTime(2012, 6, 1);
				const int enterpriseTaxYear = taxYear;
				InjectPropertyAccountIntoRavenDb(enterpriseMaintenanceOperationsTax,
					enterpriseTaxYear,
					enterpriseBaseTax,
					enterpriseInterestSinkingTax,
					jurisdiction.Key,
					enterpriseDelinquencyDate,
                    useRandomEnterprisePropertyAccountId:true);
				var anySubjurisdiction = TestObjects.AnySubjurisdiction;
				anySubjurisdiction.Jurisdiction = jurisdiction;
				var caseWrapper = Wrappers.Subcutaneous
					.NewSuit()
					.Save()
                    .ReturnToCase()
                    .NewPlaintiff()
					.Save()
					.ReturnToCase()
					.NewTract()
					.Save()
					.NewPropertyAccount()
					.Set(x => x.AccountNumber = "123123")
					.Save(false, useRandomEnterprisePropertyAccountId: true)
					.NewPropertyTaxRecord(anySubjurisdiction.Id, taxYear, baseTax, DateTimeExtensions.GetDelinquencyDate(taxYear))
					.Update()
					.ReturnToCase();

				var propertyAccount = Wrappers.Subcutaneous.Repository.GetAll<TractPropertyAccount>().First();

				caseWrapper
					.UpdateTaxes()
					.CheckAllTaxRecords()
					.Save();

				var tractTaxRecord = propertyAccount.TractTaxRecords.First();
				tractTaxRecord.DelinquencyDate.ShouldBeEqualTo(new DateTime(2012, 2, 1));
				tractTaxRecord.BaseTax.ShouldBeEqualTo(baseTax);
			}
			[Test][Retry(2)]
			public void Given_there_are_changes_to_delinquency_date_in_tax_records_in_Enterprise_and_Jurisdiction_tax_type_is_Total_and_account_is_linked_and_matching_with_non_random_enterprise_property_account_id()
			{
				var jurisdiction = TestObjects.AnyJurisdiction;
				jurisdiction.JurisdictionCode = "L1";
				jurisdiction.BaseTaxType = BaseTaxType.Total;
				const int taxYear = 2011;
				const int baseTax = 243;

				const decimal enterpriseBaseTax = baseTax;
				const decimal enterpriseInterestSinkingTax = baseTax;
				const decimal enterpriseMaintenanceOperationsTax = 0;
				var enterpriseDelinquencyDate = new DateTime(2012, 6, 1);
				const int enterpriseTaxYear = taxYear;
				var enterprisePropertyAccount = InjectPropertyAccountIntoRavenDb(enterpriseMaintenanceOperationsTax,
					enterpriseTaxYear,
					enterpriseBaseTax,
					enterpriseInterestSinkingTax,
					jurisdiction.Key,
					enterpriseDelinquencyDate);
				var anySubjurisdiction = TestObjects.AnySubjurisdiction;
				anySubjurisdiction.Jurisdiction = jurisdiction;
				var caseWrapper = Wrappers.Subcutaneous
					.NewSuit()
					.Save()
                    .ReturnToCase()
                    .NewPlaintiff()
					.Save()
					.ReturnToCase()
					.NewTract()
					.Save()
					.NewPropertyAccount()
					.Set(x => x.AccountNumber = "123123")
					.Save(false)
					.NewPropertyTaxRecord(anySubjurisdiction.Id, taxYear, baseTax, DateTimeExtensions.GetDelinquencyDate(taxYear))
					.Update()
					.ReturnToCase();

				var propertyAccount = Wrappers.Subcutaneous.Repository.GetAll<TractPropertyAccount>().First();
                propertyAccount.EnterprisePropertyAccountId = enterprisePropertyAccount.EnterprisePropertyAccountId;


                caseWrapper
					.UpdateTaxes()
					.CheckAllTaxRecords()
					.Save();

				var tractTaxRecord = propertyAccount.TractTaxRecords.First();
				tractTaxRecord.DelinquencyDate.ShouldBeEqualTo(enterpriseDelinquencyDate);
				tractTaxRecord.BaseTax.ShouldBeEqualTo(baseTax);
			}
			[Test][Retry(2)]
			public void Given_there_are_changes_to_delinquency_date_in_tax_records_in_Enterprise_and_Jurisdiction_tax_type_is_Total_and_account_is_linked_and_matching_with_random_enterprise_property_account_id()
			{
				var jurisdiction = TestObjects.AnyJurisdiction;
				jurisdiction.JurisdictionCode = "L1";
				jurisdiction.BaseTaxType = BaseTaxType.Total;
				const int taxYear = 2011;
				const int baseTax = 243;

				const decimal enterpriseBaseTax = baseTax;
				const decimal enterpriseInterestSinkingTax = baseTax;
				const decimal enterpriseMaintenanceOperationsTax = 0;
				var enterpriseDelinquencyDate = new DateTime(2012, 6, 1);
				const int enterpriseTaxYear = taxYear;
				var enterprisePropertyAccount = InjectPropertyAccountIntoRavenDb(enterpriseMaintenanceOperationsTax,
					enterpriseTaxYear,
					enterpriseBaseTax,
					enterpriseInterestSinkingTax,
					jurisdiction.Key,
					enterpriseDelinquencyDate,
                    useRandomEnterprisePropertyAccountId:true);
				var anySubjurisdiction = TestObjects.AnySubjurisdiction;
				anySubjurisdiction.Jurisdiction = jurisdiction;
				var caseWrapper = Wrappers.Subcutaneous
					.NewSuit()
					.Save()
                    .ReturnToCase()
                    .NewPlaintiff()
					.Save()
					.ReturnToCase()
					.NewTract()
					.Save()
					.NewPropertyAccount()
					.Set(x => x.AccountNumber = "123123")
					.Save(false, useRandomEnterprisePropertyAccountId: true)
					.NewPropertyTaxRecord(anySubjurisdiction.Id, taxYear, baseTax, DateTimeExtensions.GetDelinquencyDate(taxYear))
					.Update()
					.ReturnToCase();

				var propertyAccount = Wrappers.Subcutaneous.Repository.GetAll<TractPropertyAccount>().First();
                propertyAccount.EnterprisePropertyAccountId = enterprisePropertyAccount.EnterprisePropertyAccountId;


                caseWrapper
					.UpdateTaxes()
					.CheckAllTaxRecords()
					.Save();

				var tractTaxRecord = propertyAccount.TractTaxRecords.First();
				tractTaxRecord.DelinquencyDate.ShouldBeEqualTo(enterpriseDelinquencyDate);
				tractTaxRecord.BaseTax.ShouldBeEqualTo(baseTax);
			}

			[Test][Retry(2)]
			public void Given_there_are_changes_to_tax_records_in_Enterprise_and_Jurisdiction_tax_type_is_MOIS_and_account_is_not_linked_and_matching_with_non_random_enterprise_property_account_id()
			{
				var jurisdiction = TestObjects.AnyJurisdiction;
				jurisdiction.JurisdictionCode = "L1";
				jurisdiction.BaseTaxType = BaseTaxType.Mois;
				const int taxYear = 2011;
				const int baseTax = 243;

				const decimal enterpriseBaseTax = 0m;
				const decimal enterpriseInterestSinkingTax = 120m;
				const decimal enterpriseMaintenanceOperationsTax = 1.5m;
				const int enterpriseTaxYear = taxYear;
				InjectPropertyAccountIntoRavenDb(enterpriseMaintenanceOperationsTax,
					enterpriseTaxYear,
					enterpriseBaseTax,
					enterpriseInterestSinkingTax,
					jurisdiction.Key);
				var anySubjurisdiction = TestObjects.AnySubjurisdiction;
				anySubjurisdiction.Jurisdiction = jurisdiction;
				var caseWrapper = Wrappers.Subcutaneous
					.NewSuit()
					.Save()
                    .ReturnToCase()
                    .NewPlaintiff()
					.Save()
					.ReturnToCase()
					.NewTract()
					.Save()
					.NewPropertyAccount()
					.Set(x => x.AccountNumber = "123123")
					.Save(false)
					.NewPropertyTaxRecord(anySubjurisdiction.Id, taxYear, baseTax, DateTimeExtensions.GetDelinquencyDate(taxYear))
					.Update()
					.ReturnToCase();

				var propertyAccount = Wrappers.Subcutaneous.Repository.GetAll<TractPropertyAccount>().First();

				caseWrapper
					.UpdateTaxes()
					.CheckAllTaxRecords()
					.Save();

				var tractTaxRecord = propertyAccount.TractTaxRecords.First();
				tractTaxRecord.BaseTax.ShouldBeEqualTo(baseTax);
				tractTaxRecord.InterestSinkingTax.ShouldBeEqualTo(0);
				tractTaxRecord.MaintenanceOperationsTax.ShouldBeEqualTo(baseTax);
			}
			[Test][Retry(2)]
			public void Given_there_are_changes_to_tax_records_in_Enterprise_and_Jurisdiction_tax_type_is_MOIS_and_account_is_not_linked_and_matching_with_random_enterprise_property_account_id()
			{
				var jurisdiction = TestObjects.AnyJurisdiction;
				jurisdiction.JurisdictionCode = "L1";
				jurisdiction.BaseTaxType = BaseTaxType.Mois;
				const int taxYear = 2011;
				const int baseTax = 243;

				const decimal enterpriseBaseTax = 0m;
				const decimal enterpriseInterestSinkingTax = 120m;
				const decimal enterpriseMaintenanceOperationsTax = 1.5m;
				const int enterpriseTaxYear = taxYear;
				InjectPropertyAccountIntoRavenDb(enterpriseMaintenanceOperationsTax,
					enterpriseTaxYear,
					enterpriseBaseTax,
					enterpriseInterestSinkingTax,
					jurisdiction.Key,
                    useRandomEnterprisePropertyAccountId:true);
				var anySubjurisdiction = TestObjects.AnySubjurisdiction;
				anySubjurisdiction.Jurisdiction = jurisdiction;
				var caseWrapper = Wrappers.Subcutaneous
					.NewSuit()
					.Save()
                    .ReturnToCase()
                    .NewPlaintiff()
					.Save()
					.ReturnToCase()
					.NewTract()
					.Save()
					.NewPropertyAccount()
					.Set(x => x.AccountNumber = "123123")
					.Save(false, useRandomEnterprisePropertyAccountId: true)
					.NewPropertyTaxRecord(anySubjurisdiction.Id, taxYear, baseTax, DateTimeExtensions.GetDelinquencyDate(taxYear))
					.Update()
					.ReturnToCase();

				var propertyAccount = Wrappers.Subcutaneous.Repository.GetAll<TractPropertyAccount>().First();

				caseWrapper
					.UpdateTaxes()
					.CheckAllTaxRecords()
					.Save();

				var tractTaxRecord = propertyAccount.TractTaxRecords.First();
				tractTaxRecord.BaseTax.ShouldBeEqualTo(baseTax);
				tractTaxRecord.InterestSinkingTax.ShouldBeEqualTo(0);
				tractTaxRecord.MaintenanceOperationsTax.ShouldBeEqualTo(baseTax);
			}
			[Test][Retry(2)]
			public void Given_there_are_changes_to_tax_records_in_Enterprise_and_Jurisdiction_tax_type_is_MOIS_and_account_is_linked_and_matching_with_non_random_enterprise_property_account_id()
			{
				var jurisdiction = TestObjects.AnyJurisdiction;
				jurisdiction.JurisdictionCode = "L1";
				jurisdiction.BaseTaxType = BaseTaxType.Mois;
				const int taxYear = 2011;
				const int baseTax = 243;

				const decimal enterpriseBaseTax = 0m;
				const decimal enterpriseInterestSinkingTax = 120m;
				const decimal enterpriseMaintenanceOperationsTax = 1.5m;
				const int enterpriseTaxYear = taxYear;
				var enterprisePropertyAccount = InjectPropertyAccountIntoRavenDb(enterpriseMaintenanceOperationsTax,
					enterpriseTaxYear,
					enterpriseBaseTax,
					enterpriseInterestSinkingTax,
					jurisdiction.Key);
				var anySubjurisdiction = TestObjects.AnySubjurisdiction;
				anySubjurisdiction.Jurisdiction = jurisdiction;
				var caseWrapper = Wrappers.Subcutaneous
					.NewSuit()
					.Save()
                    .ReturnToCase()
                    .NewPlaintiff()
					.Save()
					.ReturnToCase()
					.NewTract()
					.Save()
					.NewPropertyAccount()
					.Set(x => x.AccountNumber = "123123")
					.Save(false)
					.NewPropertyTaxRecord(anySubjurisdiction.Id, taxYear, baseTax, DateTimeExtensions.GetDelinquencyDate(taxYear))
					.Update()
					.ReturnToCase();

				var propertyAccount = Wrappers.Subcutaneous.Repository.GetAll<TractPropertyAccount>().First();
                propertyAccount.EnterprisePropertyAccountId = enterprisePropertyAccount.EnterprisePropertyAccountId;


                caseWrapper
					.UpdateTaxes()
					.CheckAllTaxRecords()
					.Save();

				var tractTaxRecord = propertyAccount.TractTaxRecords.First();
				tractTaxRecord.BaseTax.ShouldBeEqualTo(enterpriseInterestSinkingTax + enterpriseMaintenanceOperationsTax);
				tractTaxRecord.InterestSinkingTax.ShouldBeEqualTo(enterpriseInterestSinkingTax);
				tractTaxRecord.MaintenanceOperationsTax.ShouldBeEqualTo(enterpriseMaintenanceOperationsTax);
			}
			[Test][Retry(2)]
			public void Given_there_are_changes_to_tax_records_in_Enterprise_and_Jurisdiction_tax_type_is_MOIS_and_account_is_linked_and_matching_with_random_enterprise_property_account_id()
			{
				var jurisdiction = TestObjects.AnyJurisdiction;
				jurisdiction.JurisdictionCode = "L1";
				jurisdiction.BaseTaxType = BaseTaxType.Mois;
				const int taxYear = 2011;
				const int baseTax = 243;

				const decimal enterpriseBaseTax = 0m;
				const decimal enterpriseInterestSinkingTax = 120m;
				const decimal enterpriseMaintenanceOperationsTax = 1.5m;
				const int enterpriseTaxYear = taxYear;
				var enterprisePropertyAccount = InjectPropertyAccountIntoRavenDb(enterpriseMaintenanceOperationsTax,
					enterpriseTaxYear,
					enterpriseBaseTax,
					enterpriseInterestSinkingTax,
					jurisdiction.Key,
                    useRandomEnterprisePropertyAccountId:true);
				var anySubjurisdiction = TestObjects.AnySubjurisdiction;
				anySubjurisdiction.Jurisdiction = jurisdiction;
				var caseWrapper = Wrappers.Subcutaneous
					.NewSuit()
					.Save()
                    .ReturnToCase()
                    .NewPlaintiff()
					.Save()
					.ReturnToCase()
					.NewTract()
					.Save()
					.NewPropertyAccount()
					.Set(x => x.AccountNumber = "123123")
					.Save(false, useRandomEnterprisePropertyAccountId: true)
					.NewPropertyTaxRecord(anySubjurisdiction.Id, taxYear, baseTax, DateTimeExtensions.GetDelinquencyDate(taxYear))
					.Update()
					.ReturnToCase();

				var propertyAccount = Wrappers.Subcutaneous.Repository.GetAll<TractPropertyAccount>().First();
                propertyAccount.EnterprisePropertyAccountId = enterprisePropertyAccount.EnterprisePropertyAccountId;


                caseWrapper
					.UpdateTaxes()
					.CheckAllTaxRecords()
					.Save();

				var tractTaxRecord = propertyAccount.TractTaxRecords.First();
				tractTaxRecord.BaseTax.ShouldBeEqualTo(enterpriseInterestSinkingTax + enterpriseMaintenanceOperationsTax);
				tractTaxRecord.InterestSinkingTax.ShouldBeEqualTo(enterpriseInterestSinkingTax);
				tractTaxRecord.MaintenanceOperationsTax.ShouldBeEqualTo(enterpriseMaintenanceOperationsTax);
			}

			[Test][Retry(2)]
			public void Given_there_are_changes_to_tax_records_in_Enterprise_and_Jurisdiction_tax_type_is_Total_and_account_is_not_linked_and_matching_with_non_random_enterprise_property_account_id()
			{
				var jurisdiction = TestObjects.AnyJurisdiction;
				jurisdiction.JurisdictionCode = "L1";
				jurisdiction.BaseTaxType = BaseTaxType.Total;
				const int taxYear = 2011;
				const int baseTax = 243;

				const decimal enterpriseBaseTax = 121.5m;
				const decimal enterpriseInterestSinkingTax = 120m;
				const decimal enterpriseMaintenanceOperationsTax = 1.5m;
				const int enterpriseTaxYear = taxYear;
				InjectPropertyAccountIntoRavenDb(enterpriseMaintenanceOperationsTax,
					enterpriseTaxYear,
					enterpriseBaseTax,
					enterpriseInterestSinkingTax,
					jurisdiction.Key);
				var anySubjurisdiction = TestObjects.AnySubjurisdiction;
				anySubjurisdiction.Jurisdiction = jurisdiction;
				var caseWrapper = Wrappers.Subcutaneous
					.NewSuit()
					.Save()
                    .ReturnToCase()
                    .NewPlaintiff()
					.Save()
					.ReturnToCase()
					.NewTract()
					.Save()
					.NewPropertyAccount()
					.Set(x => x.AccountNumber = "123123")
					.Save(false)
					.NewPropertyTaxRecord(anySubjurisdiction.Id, taxYear, baseTax, DateTimeExtensions.GetDelinquencyDate(taxYear))
					.Update()
					.ReturnToCase();

				var propertyAccount = Wrappers.Subcutaneous.Repository.GetAll<TractPropertyAccount>().First();

				caseWrapper
					.UpdateTaxes()
					.CheckAllTaxRecords()
					.Save();

				var tractTaxRecord = propertyAccount.TractTaxRecords.First();
				tractTaxRecord.BaseTax.ShouldBeEqualTo(baseTax);
				tractTaxRecord.InterestSinkingTax.ShouldBeEqualTo(0);
				tractTaxRecord.MaintenanceOperationsTax.ShouldBeEqualTo(0);
			}
			[Test][Retry(2)]
			public void Given_there_are_changes_to_tax_records_in_Enterprise_and_Jurisdiction_tax_type_is_Total_and_account_is_not_linked_and_matching_with_random_enterprise_property_account_id()
			{
				var jurisdiction = TestObjects.AnyJurisdiction;
				jurisdiction.JurisdictionCode = "L1";
				jurisdiction.BaseTaxType = BaseTaxType.Total;
				const int taxYear = 2011;
				const int baseTax = 243;

				const decimal enterpriseBaseTax = 121.5m;
				const decimal enterpriseInterestSinkingTax = 120m;
				const decimal enterpriseMaintenanceOperationsTax = 1.5m;
				const int enterpriseTaxYear = taxYear;
				InjectPropertyAccountIntoRavenDb(enterpriseMaintenanceOperationsTax,
					enterpriseTaxYear,
					enterpriseBaseTax,
					enterpriseInterestSinkingTax,
					jurisdiction.Key,
                    useRandomEnterprisePropertyAccountId:true);
				var anySubjurisdiction = TestObjects.AnySubjurisdiction;
				anySubjurisdiction.Jurisdiction = jurisdiction;
				var caseWrapper = Wrappers.Subcutaneous
					.NewSuit()
					.Save()
                    .ReturnToCase()
                    .NewPlaintiff()
					.Save()
					.ReturnToCase()
					.NewTract()
					.Save()
					.NewPropertyAccount()
					.Set(x => x.AccountNumber = "123123")
					.Save(false, useRandomEnterprisePropertyAccountId: true)
					.NewPropertyTaxRecord(anySubjurisdiction.Id, taxYear, baseTax, DateTimeExtensions.GetDelinquencyDate(taxYear))
					.Update()
					.ReturnToCase();

				var propertyAccount = Wrappers.Subcutaneous.Repository.GetAll<TractPropertyAccount>().First();

				caseWrapper
					.UpdateTaxes()
					.CheckAllTaxRecords()
					.Save();

				var tractTaxRecord = propertyAccount.TractTaxRecords.First();
				tractTaxRecord.BaseTax.ShouldBeEqualTo(baseTax);
				tractTaxRecord.InterestSinkingTax.ShouldBeEqualTo(0);
				tractTaxRecord.MaintenanceOperationsTax.ShouldBeEqualTo(0);
			}
			[Test][Retry(2)]
			public void Given_there_are_changes_to_tax_records_in_Enterprise_and_Jurisdiction_tax_type_is_Total_and_account_is_linked_and_matching_with_non_random_enterprise_property_account_id()
			{
				var jurisdiction = TestObjects.AnyJurisdiction;
				jurisdiction.JurisdictionCode = "L1";
				jurisdiction.BaseTaxType = BaseTaxType.Total;
				const int taxYear = 2011;
				const int baseTax = 243;

				const decimal enterpriseBaseTax = 121.5m;
				const decimal enterpriseInterestSinkingTax = 120m;
				const decimal enterpriseMaintenanceOperationsTax = 1.5m;
				const int enterpriseTaxYear = taxYear;
				var enterprisePropertyAccount = InjectPropertyAccountIntoRavenDb(enterpriseMaintenanceOperationsTax,
					enterpriseTaxYear,
					enterpriseBaseTax,
					enterpriseInterestSinkingTax,
					jurisdiction.Key);
				var anySubjurisdiction = TestObjects.AnySubjurisdiction;
				anySubjurisdiction.Jurisdiction = jurisdiction;
				var caseWrapper = Wrappers.Subcutaneous
					.NewSuit()
					.Save()
                    .ReturnToCase()
                    .NewPlaintiff()
					.Save()
					.ReturnToCase()
					.NewTract()
					.Save()
					.NewPropertyAccount()
					.Set(x => x.AccountNumber = "123123")
					.Save(false)
					.NewPropertyTaxRecord(anySubjurisdiction.Id, taxYear, baseTax, DateTimeExtensions.GetDelinquencyDate(taxYear))
					.Update()
					.ReturnToCase();

				var propertyAccount = Wrappers.Subcutaneous.Repository.GetAll<TractPropertyAccount>().First();
                propertyAccount.EnterprisePropertyAccountId = enterprisePropertyAccount.EnterprisePropertyAccountId;


                caseWrapper
					.UpdateTaxes()
					.CheckAllTaxRecords()
					.Save();

				var tractTaxRecord = propertyAccount.TractTaxRecords.First();
				tractTaxRecord.BaseTax.ShouldBeEqualTo(enterpriseBaseTax);
				tractTaxRecord.InterestSinkingTax.ShouldBeEqualTo(enterpriseInterestSinkingTax);
				tractTaxRecord.MaintenanceOperationsTax.ShouldBeEqualTo(enterpriseMaintenanceOperationsTax);
			}
			[Test][Retry(2)]
			public void Given_there_are_changes_to_tax_records_in_Enterprise_and_Jurisdiction_tax_type_is_Total_and_account_is_linked_and_matching_with_random_enterprise_property_account_id()
			{
				var jurisdiction = TestObjects.AnyJurisdiction;
				jurisdiction.JurisdictionCode = "L1";
				jurisdiction.BaseTaxType = BaseTaxType.Total;
				const int taxYear = 2011;
				const int baseTax = 243;

				const decimal enterpriseBaseTax = 121.5m;
				const decimal enterpriseInterestSinkingTax = 120m;
				const decimal enterpriseMaintenanceOperationsTax = 1.5m;
				const int enterpriseTaxYear = taxYear;
				var enterprisePropertyAccount = InjectPropertyAccountIntoRavenDb(enterpriseMaintenanceOperationsTax,
					enterpriseTaxYear,
					enterpriseBaseTax,
					enterpriseInterestSinkingTax,
					jurisdiction.Key,
                    useRandomEnterprisePropertyAccountId:true);
				var anySubjurisdiction = TestObjects.AnySubjurisdiction;
				anySubjurisdiction.Jurisdiction = jurisdiction;
				var caseWrapper = Wrappers.Subcutaneous
					.NewSuit()
					.Save()
                    .ReturnToCase()
                    .NewPlaintiff()
					.Save()
					.ReturnToCase()
					.NewTract()
					.Save()
					.NewPropertyAccount()
					.Set(x => x.AccountNumber = "123123")
					.Save(false, useRandomEnterprisePropertyAccountId: true)
					.NewPropertyTaxRecord(anySubjurisdiction.Id, taxYear, baseTax, DateTimeExtensions.GetDelinquencyDate(taxYear))
					.Update()
					.ReturnToCase();

				var propertyAccount = Wrappers.Subcutaneous.Repository.GetAll<TractPropertyAccount>().First();
                propertyAccount.EnterprisePropertyAccountId = enterprisePropertyAccount.EnterprisePropertyAccountId;


                caseWrapper
					.UpdateTaxes()
					.CheckAllTaxRecords()
					.Save();

				var tractTaxRecord = propertyAccount.TractTaxRecords.First();
				tractTaxRecord.BaseTax.ShouldBeEqualTo(enterpriseBaseTax);
				tractTaxRecord.InterestSinkingTax.ShouldBeEqualTo(enterpriseInterestSinkingTax);
				tractTaxRecord.MaintenanceOperationsTax.ShouldBeEqualTo(enterpriseMaintenanceOperationsTax);
			}

			[Test][Retry(2)]
			public void Given_there_are_half_pay_tax_records_in_Enterprise_and_Jurisdiction_tax_type_is_MOIS_and_account_is_not_linked_and_matching_with_non_random_enterprise_property_account_id()
			{
				var jurisdiction = TestObjects.AnyJurisdiction;
				jurisdiction.JurisdictionCode = "L1";
				jurisdiction.BaseTaxType = BaseTaxType.Mois;
				const int taxYear = 2011;
				const int baseTax = 243;

				const decimal enterpriseBaseTax = baseTax;
				const decimal enterpriseInterestSinkingTax = baseTax;
				const decimal enterpriseMaintenanceOperationsTax = 0;
				const int enterpriseTaxYear = taxYear;
				InjectPropertyAccountIntoRavenDb(enterpriseMaintenanceOperationsTax,
					enterpriseTaxYear,
					enterpriseBaseTax,
					enterpriseInterestSinkingTax,
					jurisdiction.Key,
					DateTimeExtensions.GetDelinquencyDate(enterpriseTaxYear),
					PaidIndicatorType.Half.Description);

				var anySubjurisdiction = TestObjects.AnySubjurisdiction;
				anySubjurisdiction.Jurisdiction = jurisdiction;
				var caseWrapper = Wrappers.Subcutaneous
					.NewSuit()
					.Save()
                    .ReturnToCase()
                    .NewPlaintiff()
					.Save()
					.ReturnToCase()
					.NewTract()
					.Save()
					.NewPropertyAccount()
					.Set(x => x.AccountNumber = "123123")
					.Save(false)
					.NewPropertyTaxRecord(anySubjurisdiction.Id, taxYear, baseTax, DateTimeExtensions.GetDelinquencyDate(taxYear))
					.Update()
					.ReturnToCase();

				var propertyAccount = Wrappers.Subcutaneous.Repository.GetAll<TractPropertyAccount>().First();

				caseWrapper
					.UpdateTaxes()
					.CheckAllTaxRecords()
					.Save();

				var tractTaxRecord = propertyAccount.TractTaxRecords.First();
				tractTaxRecord.BaseTax.ShouldBeEqualTo(baseTax);
				tractTaxRecord.DelinquencyDate.ShouldBeEqualTo(new DateTime(taxYear + 1, 2, 1));
			}
			[Test][Retry(2)]
			public void Given_there_are_half_pay_tax_records_in_Enterprise_and_Jurisdiction_tax_type_is_MOIS_and_account_is_not_linked_and_matching_with_random_enterprise_property_account_id()
			{
				var jurisdiction = TestObjects.AnyJurisdiction;
				jurisdiction.JurisdictionCode = "L1";
				jurisdiction.BaseTaxType = BaseTaxType.Mois;
				const int taxYear = 2011;
				const int baseTax = 243;

				const decimal enterpriseBaseTax = baseTax;
				const decimal enterpriseInterestSinkingTax = baseTax;
				const decimal enterpriseMaintenanceOperationsTax = 0;
				const int enterpriseTaxYear = taxYear;
				InjectPropertyAccountIntoRavenDb(enterpriseMaintenanceOperationsTax,
					enterpriseTaxYear,
					enterpriseBaseTax,
					enterpriseInterestSinkingTax,
					jurisdiction.Key,
					DateTimeExtensions.GetDelinquencyDate(enterpriseTaxYear),
					PaidIndicatorType.Half.Description,
                    true);

				var anySubjurisdiction = TestObjects.AnySubjurisdiction;
				anySubjurisdiction.Jurisdiction = jurisdiction;
				var caseWrapper = Wrappers.Subcutaneous
					.NewSuit()
					.Save()
                    .ReturnToCase()
                    .NewPlaintiff()
					.Save()
					.ReturnToCase()
					.NewTract()
					.Save()
					.NewPropertyAccount()
					.Set(x => x.AccountNumber = "123123")
					.Save(false, useRandomEnterprisePropertyAccountId: true)
					.NewPropertyTaxRecord(anySubjurisdiction.Id, taxYear, baseTax, DateTimeExtensions.GetDelinquencyDate(taxYear))
					.Update()
					.ReturnToCase();

				var propertyAccount = Wrappers.Subcutaneous.Repository.GetAll<TractPropertyAccount>().First();

				caseWrapper
					.UpdateTaxes()
					.CheckAllTaxRecords()
					.Save();

				var tractTaxRecord = propertyAccount.TractTaxRecords.First();
				tractTaxRecord.BaseTax.ShouldBeEqualTo(baseTax);
				tractTaxRecord.DelinquencyDate.ShouldBeEqualTo(new DateTime(taxYear + 1, 2, 1));
			}
			[Test][Retry(2)]
			public void Given_there_are_half_pay_tax_records_in_Enterprise_and_Jurisdiction_tax_type_is_MOIS_and_account_is_linked_and_matching_with_non_random_enterprise_property_account_id()
			{
				var jurisdiction = TestObjects.AnyJurisdiction;
				jurisdiction.JurisdictionCode = "L1";
				jurisdiction.BaseTaxType = BaseTaxType.Mois;
				const int taxYear = 2011;
				const int baseTax = 243;

				const decimal enterpriseBaseTax = baseTax;
				const decimal enterpriseInterestSinkingTax = baseTax;
				const decimal enterpriseMaintenanceOperationsTax = 0;
				const int enterpriseTaxYear = taxYear;
				var enterprisePropertyAccount = InjectPropertyAccountIntoRavenDb(enterpriseMaintenanceOperationsTax,
					enterpriseTaxYear,
					enterpriseBaseTax,
					enterpriseInterestSinkingTax,
					jurisdiction.Key,
					DateTimeExtensions.GetDelinquencyDate(enterpriseTaxYear),
					PaidIndicatorType.Half.Description);

				var anySubjurisdiction = TestObjects.AnySubjurisdiction;
				anySubjurisdiction.Jurisdiction = jurisdiction;
				var caseWrapper = Wrappers.Subcutaneous
					.NewSuit()
					.Save()
                    .ReturnToCase()
                    .NewPlaintiff()
					.Save()
					.ReturnToCase()
					.NewTract()
					.Save()
					.NewPropertyAccount()
					.Set(x => x.AccountNumber = "123123")
					.Save(false)
					.NewPropertyTaxRecord(anySubjurisdiction.Id, taxYear, baseTax, DateTimeExtensions.GetDelinquencyDate(taxYear))
					.Update()
					.ReturnToCase();

				var propertyAccount = Wrappers.Subcutaneous.Repository.GetAll<TractPropertyAccount>().First();
                propertyAccount.EnterprisePropertyAccountId = enterprisePropertyAccount.EnterprisePropertyAccountId;

                caseWrapper
					.UpdateTaxes()
					.CheckAllTaxRecords()
					.Save();

				var tractTaxRecord = propertyAccount.TractTaxRecords.First();
				tractTaxRecord.BaseTax.ShouldBeEqualTo(baseTax);
				tractTaxRecord.DelinquencyDate.ShouldBeEqualTo(new DateTime(enterpriseTaxYear + 1, 7, 1));
			}
			[Test][Retry(2)]
			public void Given_there_are_half_pay_tax_records_in_Enterprise_and_Jurisdiction_tax_type_is_MOIS_and_account_is_linked_and_matching_with_random_enterprise_property_account_id()
			{
				var jurisdiction = TestObjects.AnyJurisdiction;
				jurisdiction.JurisdictionCode = "L1";
				jurisdiction.BaseTaxType = BaseTaxType.Mois;
				const int taxYear = 2011;
				const int baseTax = 243;

				const decimal enterpriseBaseTax = baseTax;
				const decimal enterpriseInterestSinkingTax = baseTax;
				const decimal enterpriseMaintenanceOperationsTax = 0;
				const int enterpriseTaxYear = taxYear;
				var enterprisePropertyAccount = InjectPropertyAccountIntoRavenDb(enterpriseMaintenanceOperationsTax,
					enterpriseTaxYear,
					enterpriseBaseTax,
					enterpriseInterestSinkingTax,
					jurisdiction.Key,
					DateTimeExtensions.GetDelinquencyDate(enterpriseTaxYear),
					PaidIndicatorType.Half.Description,
                    true);

				var anySubjurisdiction = TestObjects.AnySubjurisdiction;
				anySubjurisdiction.Jurisdiction = jurisdiction;
				var caseWrapper = Wrappers.Subcutaneous
					.NewSuit()
					.Save()
                    .ReturnToCase()
                    .NewPlaintiff()
					.Save()
					.ReturnToCase()
					.NewTract()
					.Save()
					.NewPropertyAccount()
					.Set(x => x.AccountNumber = "123123")
					.Save(false, useRandomEnterprisePropertyAccountId: true)
					.NewPropertyTaxRecord(anySubjurisdiction.Id, taxYear, baseTax, DateTimeExtensions.GetDelinquencyDate(taxYear))
					.Update()
					.ReturnToCase();

				var propertyAccount = Wrappers.Subcutaneous.Repository.GetAll<TractPropertyAccount>().First();
                propertyAccount.EnterprisePropertyAccountId = enterprisePropertyAccount.EnterprisePropertyAccountId;

                caseWrapper
					.UpdateTaxes()
					.CheckAllTaxRecords()
					.Save();

				var tractTaxRecord = propertyAccount.TractTaxRecords.First();
				tractTaxRecord.BaseTax.ShouldBeEqualTo(baseTax);
				tractTaxRecord.DelinquencyDate.ShouldBeEqualTo(new DateTime(enterpriseTaxYear + 1, 7, 1));
			}

			[Test][Retry(2)]
			public void Given_there_are_half_pay_tax_records_in_Enterprise_and_Jurisdiction_tax_type_is_Total_and_account_is_not_linked_and_matching_with_non_random_enterprise_property_account_id()
			{
				var jurisdiction = TestObjects.AnyJurisdiction;
				jurisdiction.JurisdictionCode = "L1";
				jurisdiction.BaseTaxType = BaseTaxType.Total;
				const int taxYear = 2011;
				const int baseTax = 243;

				const decimal enterpriseBaseTax = baseTax;
				const decimal enterpriseInterestSinkingTax = baseTax;
				const decimal enterpriseMaintenanceOperationsTax = 0;
				const int enterpriseTaxYear = taxYear;
				InjectPropertyAccountIntoRavenDb(enterpriseMaintenanceOperationsTax,
					enterpriseTaxYear,
					enterpriseBaseTax,
					enterpriseInterestSinkingTax,
					jurisdiction.Key,
					DateTimeExtensions.GetDelinquencyDate(enterpriseTaxYear),
					PaidIndicatorType.Half.Description);

				var anySubjurisdiction = TestObjects.AnySubjurisdiction;
				anySubjurisdiction.Jurisdiction = jurisdiction;
				var caseWrapper = Wrappers.Subcutaneous
					.NewSuit()
					.Save()
                    .ReturnToCase()
                    .NewPlaintiff()
					.Save()
					.ReturnToCase()
					.NewTract()
					.Save()
					.NewPropertyAccount()
					.Set(x => x.AccountNumber = "123123")
					.Save(false)
					.NewPropertyTaxRecord(anySubjurisdiction.Id, taxYear, baseTax, DateTimeExtensions.GetDelinquencyDate(taxYear))
					.Update()
					.ReturnToCase();

				var propertyAccount = Wrappers.Subcutaneous.Repository.GetAll<TractPropertyAccount>().First();

				caseWrapper
					.UpdateTaxes()
					.CheckAllTaxRecords()
					.Save();

				var tractTaxRecord = propertyAccount.TractTaxRecords.First();
				tractTaxRecord.BaseTax.ShouldBeEqualTo(baseTax);
				tractTaxRecord.DelinquencyDate.ShouldBeEqualTo(new DateTime(taxYear + 1, 2, 1));
			}
			[Test][Retry(2)]
			public void Given_there_are_half_pay_tax_records_in_Enterprise_and_Jurisdiction_tax_type_is_Total_and_account_is_not_linked_and_matching_with_random_enterprise_property_account_id()
			{
				var jurisdiction = TestObjects.AnyJurisdiction;
				jurisdiction.JurisdictionCode = "L1";
				jurisdiction.BaseTaxType = BaseTaxType.Total;
				const int taxYear = 2011;
				const int baseTax = 243;

				const decimal enterpriseBaseTax = baseTax;
				const decimal enterpriseInterestSinkingTax = baseTax;
				const decimal enterpriseMaintenanceOperationsTax = 0;
				const int enterpriseTaxYear = taxYear;
				InjectPropertyAccountIntoRavenDb(enterpriseMaintenanceOperationsTax,
					enterpriseTaxYear,
					enterpriseBaseTax,
					enterpriseInterestSinkingTax,
					jurisdiction.Key,
					DateTimeExtensions.GetDelinquencyDate(enterpriseTaxYear),
					PaidIndicatorType.Half.Description,
                    true);

				var anySubjurisdiction = TestObjects.AnySubjurisdiction;
				anySubjurisdiction.Jurisdiction = jurisdiction;
				var caseWrapper = Wrappers.Subcutaneous
					.NewSuit()
					.Save()
                    .ReturnToCase()
                    .NewPlaintiff()
					.Save()
					.ReturnToCase()
					.NewTract()
					.Save()
					.NewPropertyAccount()
					.Set(x => x.AccountNumber = "123123")
					.Save(false, useRandomEnterprisePropertyAccountId: true)
					.NewPropertyTaxRecord(anySubjurisdiction.Id, taxYear, baseTax, DateTimeExtensions.GetDelinquencyDate(taxYear))
					.Update()
					.ReturnToCase();

				var propertyAccount = Wrappers.Subcutaneous.Repository.GetAll<TractPropertyAccount>().First();

				caseWrapper
					.UpdateTaxes()
					.CheckAllTaxRecords()
					.Save();

				var tractTaxRecord = propertyAccount.TractTaxRecords.First();
				tractTaxRecord.BaseTax.ShouldBeEqualTo(baseTax);
				tractTaxRecord.DelinquencyDate.ShouldBeEqualTo(new DateTime(taxYear + 1, 2, 1));
			}
			[Test][Retry(2)]
			public void Given_there_are_half_pay_tax_records_in_Enterprise_and_Jurisdiction_tax_type_is_Total_and_account_is_linked_and_matching_with_non_random_enterprise_property_account_id()
			{
				var jurisdiction = TestObjects.AnyJurisdiction;
				jurisdiction.JurisdictionCode = "L1";
				jurisdiction.BaseTaxType = BaseTaxType.Total;
				const int taxYear = 2011;
				const int baseTax = 243;

				const decimal enterpriseBaseTax = baseTax;
				const decimal enterpriseInterestSinkingTax = baseTax;
				const decimal enterpriseMaintenanceOperationsTax = 0;
				const int enterpriseTaxYear = taxYear;
				var enterprisePropertyAccount = InjectPropertyAccountIntoRavenDb(enterpriseMaintenanceOperationsTax,
					enterpriseTaxYear,
					enterpriseBaseTax,
					enterpriseInterestSinkingTax,
					jurisdiction.Key,
					DateTimeExtensions.GetDelinquencyDate(enterpriseTaxYear),
					PaidIndicatorType.Half.Description);

				var anySubjurisdiction = TestObjects.AnySubjurisdiction;
				anySubjurisdiction.Jurisdiction = jurisdiction;
				var caseWrapper = Wrappers.Subcutaneous
					.NewSuit()
					.Save()
                    .ReturnToCase()
                    .NewPlaintiff()
					.Save()
					.ReturnToCase()
					.NewTract()
					.Save()
					.NewPropertyAccount()
					.Set(x => x.AccountNumber = "123123")
					.Save(false)
					.NewPropertyTaxRecord(anySubjurisdiction.Id, taxYear, baseTax, DateTimeExtensions.GetDelinquencyDate(taxYear))
					.Update()
					.ReturnToCase();

				var propertyAccount = Wrappers.Subcutaneous.Repository.GetAll<TractPropertyAccount>().First();
                propertyAccount.EnterprisePropertyAccountId = enterprisePropertyAccount.EnterprisePropertyAccountId;
                
                caseWrapper
					.UpdateTaxes()
					.CheckAllTaxRecords()
					.Save();

				var tractTaxRecord = propertyAccount.TractTaxRecords.First();
				tractTaxRecord.BaseTax.ShouldBeEqualTo(baseTax);
				tractTaxRecord.DelinquencyDate.ShouldBeEqualTo(new DateTime(enterpriseTaxYear + 1, 7, 1));
			}
			[Test][Retry(2)]
			public void Given_there_are_half_pay_tax_records_in_Enterprise_and_Jurisdiction_tax_type_is_Total_and_account_is_linked_and_matching_with_random_enterprise_property_account_id()
			{
				var jurisdiction = TestObjects.AnyJurisdiction;
				jurisdiction.JurisdictionCode = "L1";
				jurisdiction.BaseTaxType = BaseTaxType.Total;
				const int taxYear = 2011;
				const int baseTax = 243;

				const decimal enterpriseBaseTax = baseTax;
				const decimal enterpriseInterestSinkingTax = baseTax;
				const decimal enterpriseMaintenanceOperationsTax = 0;
				const int enterpriseTaxYear = taxYear;
				var enterprisePropertyAccount = InjectPropertyAccountIntoRavenDb(enterpriseMaintenanceOperationsTax,
					enterpriseTaxYear,
					enterpriseBaseTax,
					enterpriseInterestSinkingTax,
					jurisdiction.Key,
					DateTimeExtensions.GetDelinquencyDate(enterpriseTaxYear),
					PaidIndicatorType.Half.Description,
                    true);

				var anySubjurisdiction = TestObjects.AnySubjurisdiction;
				anySubjurisdiction.Jurisdiction = jurisdiction;
				var caseWrapper = Wrappers.Subcutaneous
					.NewSuit()
					.Save()
                    .ReturnToCase()
                    .NewPlaintiff()
					.Save()
					.ReturnToCase()
					.NewTract()
					.Save()
					.NewPropertyAccount()
					.Set(x => x.AccountNumber = "123123")
					.Save(false, useRandomEnterprisePropertyAccountId: true)
					.NewPropertyTaxRecord(anySubjurisdiction.Id, taxYear, baseTax, DateTimeExtensions.GetDelinquencyDate(taxYear))
					.Update()
					.ReturnToCase();

				var propertyAccount = Wrappers.Subcutaneous.Repository.GetAll<TractPropertyAccount>().First();
                propertyAccount.EnterprisePropertyAccountId = enterprisePropertyAccount.EnterprisePropertyAccountId;
                
                caseWrapper
					.UpdateTaxes()
					.CheckAllTaxRecords()
					.Save();

				var tractTaxRecord = propertyAccount.TractTaxRecords.First();
				tractTaxRecord.BaseTax.ShouldBeEqualTo(baseTax);
				tractTaxRecord.DelinquencyDate.ShouldBeEqualTo(new DateTime(enterpriseTaxYear + 1, 7, 1));
			}

			[Test][Retry(2)]
			public void Given_there_are_new_subjurisdiction_taxes_in_Enterprise_that_do_not_exist_in_suit_and_Jurisdiction_tax_type_is_Total_and_account_is_not_linked_and_matching_with_non_random_enterprise_property_account_id()
			{
				var jurisdiction = TestObjects.AnyJurisdiction;
				jurisdiction.JurisdictionCode = "L1";

				TestObjects.AnyJurisdiction.BaseTaxType = BaseTaxType.Total;

				const int taxYear = 2011;
				const int baseTax = 243;

				const decimal enterpriseBaseTax = baseTax;
				const decimal enterpriseInterestSinkingTax = baseTax;
				const decimal enterpriseMaintenanceOperationsTax = 0;
				const int enterpriseTaxYear = taxYear;
				ConfigureEnterpriseResponseToTaxRecordRequestWithNewSubjurisdictionTaxRecords(enterpriseMaintenanceOperationsTax,
					enterpriseTaxYear,
					enterpriseBaseTax,
					enterpriseInterestSinkingTax,
					jurisdiction.Key);
				var anySubjurisdiction = TestObjects.AnySubjurisdiction;
				anySubjurisdiction.Jurisdiction = jurisdiction;

				var caseWrapper = Wrappers.Subcutaneous
					.NewSuit()
					.Save()
                    .ReturnToCase()
                    .NewPlaintiff()
					.Save()
					.ReturnToCase()
					.NewTract()
					.Save()
					.NewPropertyAccount()
					.Set(x => x.AccountNumber = "123123")
					.Save(false)
					.NewPropertyTaxRecord(anySubjurisdiction.Id, taxYear, baseTax, DateTimeExtensions.GetDelinquencyDate(taxYear))
					.Update()
					.ReturnToCase();

				var propertyAccount = Wrappers.Subcutaneous.Repository.GetAll<TractPropertyAccount>().First();

				caseWrapper
					.UpdateTaxes()
					.CheckAllTaxRecords()
					.Save();

				propertyAccount.Tract.Case.Parties.Count.ShouldBeEqualTo(2);
				propertyAccount.TractTaxRecords.Count.ShouldBeEqualTo(2);
				var tractTaxRecord = propertyAccount.TractTaxRecords.First(x => x.TaxYear == enterpriseTaxYear + 1);
				tractTaxRecord.BaseTax.ShouldBeEqualTo(enterpriseBaseTax);
				tractTaxRecord.InterestSinkingTax.ShouldBeEqualTo(enterpriseInterestSinkingTax);
				tractTaxRecord.MaintenanceOperationsTax.ShouldBeEqualTo(enterpriseMaintenanceOperationsTax);
			}
			[Test][Retry(2)]
			public void Given_there_are_new_subjurisdiction_taxes_in_Enterprise_that_do_not_exist_in_suit_and_Jurisdiction_tax_type_is_Total_and_account_is_not_linked_and_matching_with_random_enterprise_property_account_id()
			{
				var jurisdiction = TestObjects.AnyJurisdiction;
				jurisdiction.JurisdictionCode = "L1";

				TestObjects.AnyJurisdiction.BaseTaxType = BaseTaxType.Total;

				const int taxYear = 2011;
				const int baseTax = 243;

				const decimal enterpriseBaseTax = baseTax;
				const decimal enterpriseInterestSinkingTax = baseTax;
				const decimal enterpriseMaintenanceOperationsTax = 0;
				const int enterpriseTaxYear = taxYear;
				ConfigureEnterpriseResponseToTaxRecordRequestWithNewSubjurisdictionTaxRecords(enterpriseMaintenanceOperationsTax,
					enterpriseTaxYear,
					enterpriseBaseTax,
					enterpriseInterestSinkingTax,
					jurisdiction.Key);
				var anySubjurisdiction = TestObjects.AnySubjurisdiction;
				anySubjurisdiction.Jurisdiction = jurisdiction;

				var caseWrapper = Wrappers.Subcutaneous
					.NewSuit()
					.Save()
                    .ReturnToCase()
                    .NewPlaintiff()
					.Save()
					.ReturnToCase()
					.NewTract()
					.Save()
					.NewPropertyAccount()
					.Set(x => x.AccountNumber = "123123")
					.Save(false, useRandomEnterprisePropertyAccountId: true)
					.NewPropertyTaxRecord(anySubjurisdiction.Id, taxYear, baseTax, DateTimeExtensions.GetDelinquencyDate(taxYear))
					.Update()
					.ReturnToCase();

				var propertyAccount = Wrappers.Subcutaneous.Repository.GetAll<TractPropertyAccount>().First();

				caseWrapper
					.UpdateTaxes()
					.CheckAllTaxRecords()
					.Save();

				propertyAccount.Tract.Case.Parties.Count.ShouldBeEqualTo(2);
				propertyAccount.TractTaxRecords.Count.ShouldBeEqualTo(2);
				var tractTaxRecord = propertyAccount.TractTaxRecords.First(x => x.TaxYear == enterpriseTaxYear + 1);
				tractTaxRecord.BaseTax.ShouldBeEqualTo(enterpriseBaseTax);
				tractTaxRecord.InterestSinkingTax.ShouldBeEqualTo(enterpriseInterestSinkingTax);
				tractTaxRecord.MaintenanceOperationsTax.ShouldBeEqualTo(enterpriseMaintenanceOperationsTax);
			}
			[Test][Retry(2)]
			public void Given_there_are_new_subjurisdiction_taxes_in_Enterprise_that_do_not_exist_in_suit_and_Jurisdiction_tax_type_is_Total_and_account_is_linked_and_matching_with_non_random_enterprise_property_account_id()
			{
				var jurisdiction = TestObjects.AnyJurisdiction;
				jurisdiction.JurisdictionCode = "L1";

				TestObjects.AnyJurisdiction.BaseTaxType = BaseTaxType.Total;

				const int taxYear = 2011;
				const int baseTax = 243;

				const decimal enterpriseBaseTax = baseTax;
				const decimal enterpriseInterestSinkingTax = baseTax;
				const decimal enterpriseMaintenanceOperationsTax = 0;
				const int enterpriseTaxYear = taxYear;
				var enterprisePropertyAccount = ConfigureEnterpriseResponseToTaxRecordRequestWithNewSubjurisdictionTaxRecords(enterpriseMaintenanceOperationsTax,
					enterpriseTaxYear,
					enterpriseBaseTax,
					enterpriseInterestSinkingTax,
					jurisdiction.Key);
				var anySubjurisdiction = TestObjects.AnySubjurisdiction;
				anySubjurisdiction.Jurisdiction = jurisdiction;

				var caseWrapper = Wrappers.Subcutaneous
					.NewSuit()
					.Save()
                    .ReturnToCase()
                    .NewPlaintiff()
					.Save()
					.ReturnToCase()
					.NewTract()
					.Save()
					.NewPropertyAccount()
					.Set(x => x.AccountNumber = "123123")
					.Save(false)
					.NewPropertyTaxRecord(anySubjurisdiction.Id, taxYear, baseTax, DateTimeExtensions.GetDelinquencyDate(taxYear))
					.Update()
					.ReturnToCase();

				var propertyAccount = Wrappers.Subcutaneous.Repository.GetAll<TractPropertyAccount>().First();
                propertyAccount.EnterprisePropertyAccountId = enterprisePropertyAccount.EnterprisePropertyAccountId;

                caseWrapper
					.UpdateTaxes()
					.CheckAllTaxRecords()
					.Save();

				propertyAccount.Tract.Case.Parties.Count.ShouldBeEqualTo(2);
				propertyAccount.TractTaxRecords.Count.ShouldBeEqualTo(1);
				var tractTaxRecord = propertyAccount.TractTaxRecords.First(x => x.TaxYear == enterpriseTaxYear + 1);
				tractTaxRecord.BaseTax.ShouldBeEqualTo(enterpriseBaseTax);
				tractTaxRecord.InterestSinkingTax.ShouldBeEqualTo(enterpriseInterestSinkingTax);
				tractTaxRecord.MaintenanceOperationsTax.ShouldBeEqualTo(enterpriseMaintenanceOperationsTax);
			}
			[Test][Retry(2)]
			public void Given_there_are_new_subjurisdiction_taxes_in_Enterprise_that_do_not_exist_in_suit_and_Jurisdiction_tax_type_is_Total_and_account_is_linked_and_matching_with_random_enterprise_property_account_id()
			{
				var jurisdiction = TestObjects.AnyJurisdiction;
				jurisdiction.JurisdictionCode = "L1";

				TestObjects.AnyJurisdiction.BaseTaxType = BaseTaxType.Total;

				const int taxYear = 2011;
				const int baseTax = 243;

				const decimal enterpriseBaseTax = baseTax;
				const decimal enterpriseInterestSinkingTax = baseTax;
				const decimal enterpriseMaintenanceOperationsTax = 0;
				const int enterpriseTaxYear = taxYear;
				var enterprisePropertyAccount = ConfigureEnterpriseResponseToTaxRecordRequestWithNewSubjurisdictionTaxRecords(enterpriseMaintenanceOperationsTax,
					enterpriseTaxYear,
					enterpriseBaseTax,
					enterpriseInterestSinkingTax,
					jurisdiction.Key);
				var anySubjurisdiction = TestObjects.AnySubjurisdiction;
				anySubjurisdiction.Jurisdiction = jurisdiction;

				var caseWrapper = Wrappers.Subcutaneous
					.NewSuit()
					.Save()
                    .ReturnToCase()
                    .NewPlaintiff()
					.Save()
					.ReturnToCase()
					.NewTract()
					.Save()
					.NewPropertyAccount()
					.Set(x => x.AccountNumber = "123123")
					.Save(false, useRandomEnterprisePropertyAccountId: true)
					.NewPropertyTaxRecord(anySubjurisdiction.Id, taxYear, baseTax, DateTimeExtensions.GetDelinquencyDate(taxYear))
					.Update()
					.ReturnToCase();

				var propertyAccount = Wrappers.Subcutaneous.Repository.GetAll<TractPropertyAccount>().First();
                propertyAccount.EnterprisePropertyAccountId = enterprisePropertyAccount.EnterprisePropertyAccountId;

                caseWrapper
					.UpdateTaxes()
					.CheckAllTaxRecords()
					.Save();

				propertyAccount.Tract.Case.Parties.Count.ShouldBeEqualTo(2);
				propertyAccount.TractTaxRecords.Count.ShouldBeEqualTo(1);
				var tractTaxRecord = propertyAccount.TractTaxRecords.First(x => x.TaxYear == enterpriseTaxYear + 1);
				tractTaxRecord.BaseTax.ShouldBeEqualTo(enterpriseBaseTax);
				tractTaxRecord.InterestSinkingTax.ShouldBeEqualTo(enterpriseInterestSinkingTax);
				tractTaxRecord.MaintenanceOperationsTax.ShouldBeEqualTo(enterpriseMaintenanceOperationsTax);
			}

			[Test][Retry(2)]
			public void Given_there_are_new_taxes_in_Enterprise_and_Jurisdiction_tax_type_is_MOIS_and_matching_with_non_random_enterprise_property_account_id()
			{
				var jurisdiction = TestObjects.AnyJurisdiction;
				jurisdiction.JurisdictionCode = "L1";
				jurisdiction.BaseTaxType = BaseTaxType.Mois;

				const int taxYear = 2011;
				const int baseTax = 243;
				const decimal enterpriseBaseTax = baseTax;
				const decimal enterpriseInterestSinkingTax = baseTax;
				const decimal enterpriseMaintenanceOperationsTax = 0;
				const int enterpriseTaxYear = taxYear;
				ConfigureEnterpriseResponseToTaxRecordRequestWith2TaxRecords(enterpriseMaintenanceOperationsTax,
					enterpriseTaxYear,
					enterpriseBaseTax,
					enterpriseInterestSinkingTax,
					jurisdiction.Key);
				var anySubjurisdiction = TestObjects.AnySubjurisdiction;
				anySubjurisdiction.Jurisdiction = jurisdiction;
				var caseWrapper = Wrappers.Subcutaneous
					.NewSuit()
					.Save()
                    .ReturnToCase()
                    .NewPlaintiff()
					.Save()
					.ReturnToCase()
					.NewTract()
					.Save()
					.NewPropertyAccount()
					.Set(x => x.AccountNumber = "123123")
					.Save(false)
					.NewPropertyTaxRecord(anySubjurisdiction.Id, taxYear, baseTax, DateTimeExtensions.GetDelinquencyDate(taxYear))
					.Update()
					.ReturnToCase();

				var propertyAccount = Wrappers.Subcutaneous.Repository.GetAll<TractPropertyAccount>().First();

				caseWrapper
					.UpdateTaxes()
					.CheckAllTaxRecords()
					.Save();

				propertyAccount.TractTaxRecords.Count.ShouldBeEqualTo(2);
				var tractTaxRecord = propertyAccount.TractTaxRecords.First(x => x.TaxYear == enterpriseTaxYear + 1);
				tractTaxRecord.BaseTax.ShouldBeEqualTo(enterpriseBaseTax);
				tractTaxRecord.InterestSinkingTax.ShouldBeEqualTo(enterpriseInterestSinkingTax);
				tractTaxRecord.MaintenanceOperationsTax.ShouldBeEqualTo(enterpriseMaintenanceOperationsTax);
			}
			[Test][Retry(2)]
			public void Given_there_are_new_taxes_in_Enterprise_and_Jurisdiction_tax_type_is_MOIS_and_matching_with_random_enterprise_property_account_id()
			{
				var jurisdiction = TestObjects.AnyJurisdiction;
				jurisdiction.JurisdictionCode = "L1";
				jurisdiction.BaseTaxType = BaseTaxType.Mois;

				const int taxYear = 2011;
				const int baseTax = 243;
				const decimal enterpriseBaseTax = baseTax;
				const decimal enterpriseInterestSinkingTax = baseTax;
				const decimal enterpriseMaintenanceOperationsTax = 0;
				const int enterpriseTaxYear = taxYear;
				ConfigureEnterpriseResponseToTaxRecordRequestWith2TaxRecords(enterpriseMaintenanceOperationsTax,
					enterpriseTaxYear,
					enterpriseBaseTax,
					enterpriseInterestSinkingTax,
					jurisdiction.Key,
                    false);
				var anySubjurisdiction = TestObjects.AnySubjurisdiction;
				anySubjurisdiction.Jurisdiction = jurisdiction;
				var caseWrapper = Wrappers.Subcutaneous
					.NewSuit()
					.Save()
                    .ReturnToCase()
                    .NewPlaintiff()
					.Save()
					.ReturnToCase()
					.NewTract()
					.Save()
					.NewPropertyAccount()
					.Set(x => x.AccountNumber = "123123")
					.Save(false, useRandomEnterprisePropertyAccountId: true)
					.NewPropertyTaxRecord(anySubjurisdiction.Id, taxYear, baseTax, DateTimeExtensions.GetDelinquencyDate(taxYear))
					.Update()
					.ReturnToCase();

				var propertyAccount = Wrappers.Subcutaneous.Repository.GetAll<TractPropertyAccount>().First();

				caseWrapper
					.UpdateTaxes()
					.CheckAllTaxRecords()
					.Save();

				propertyAccount.TractTaxRecords.Count.ShouldBeEqualTo(2);
				var tractTaxRecord = propertyAccount.TractTaxRecords.First(x => x.TaxYear == enterpriseTaxYear + 1);
				tractTaxRecord.BaseTax.ShouldBeEqualTo(enterpriseBaseTax);
				tractTaxRecord.InterestSinkingTax.ShouldBeEqualTo(enterpriseInterestSinkingTax);
				tractTaxRecord.MaintenanceOperationsTax.ShouldBeEqualTo(enterpriseMaintenanceOperationsTax);
			}

			[Test][Retry(2)]
			public void Given_there_are_new_taxes_in_Enterprise_and_Jurisdiction_tax_type_is_Total_and_matching_with_non_random_enterprise_property_account_id()
			{
				var jurisdiction = TestObjects.AnyJurisdiction;
				jurisdiction.JurisdictionCode = "L1";
				jurisdiction.BaseTaxType = BaseTaxType.Total;

				const int taxYear = 2011;
				const int baseTax = 243;

				const decimal enterpriseBaseTax = baseTax;
				const decimal enterpriseInterestSinkingTax = baseTax;
				const decimal enterpriseMaintenanceOperationsTax = 0;
				const int enterpriseTaxYear = taxYear;
				ConfigureEnterpriseResponseToTaxRecordRequestWith2TaxRecords(enterpriseMaintenanceOperationsTax,
					enterpriseTaxYear,
					enterpriseBaseTax,
					enterpriseInterestSinkingTax,
					jurisdiction.Key);
				var anySubjurisdiction = TestObjects.AnySubjurisdiction;
				anySubjurisdiction.Jurisdiction = jurisdiction;

				var caseWrapper = Wrappers.Subcutaneous
					.NewSuit()
					.Save()
                    .ReturnToCase()
                    .NewPlaintiff()
					.Save()
					.ReturnToCase()
					.NewTract()
					.Save()
					.NewPropertyAccount()
					.Set(x => x.AccountNumber = "123123")
					.Save(false)
					.NewPropertyTaxRecord(anySubjurisdiction.Id, taxYear, baseTax, DateTimeExtensions.GetDelinquencyDate(taxYear))
					.Update()
					.ReturnToCase();

				var propertyAccount = Wrappers.Subcutaneous.Repository.GetAll<TractPropertyAccount>().First();

				caseWrapper
					.UpdateTaxes()
					.CheckAllTaxRecords()
					.Save();

				propertyAccount.TractTaxRecords.Count.ShouldBeEqualTo(2);
				var tractTaxRecord = propertyAccount.TractTaxRecords.First(x => x.TaxYear == enterpriseTaxYear + 1);
				tractTaxRecord.BaseTax.ShouldBeEqualTo(enterpriseBaseTax);
				tractTaxRecord.InterestSinkingTax.ShouldBeEqualTo(enterpriseInterestSinkingTax);
				tractTaxRecord.MaintenanceOperationsTax.ShouldBeEqualTo(enterpriseMaintenanceOperationsTax);
			}
			[Test][Retry(2)]
			public void Given_there_are_new_taxes_in_Enterprise_and_Jurisdiction_tax_type_is_Total_and_matching_with_random_enterprise_property_account_id()
			{
				var jurisdiction = TestObjects.AnyJurisdiction;
				jurisdiction.JurisdictionCode = "L1";
				jurisdiction.BaseTaxType = BaseTaxType.Total;

				const int taxYear = 2011;
				const int baseTax = 243;

				const decimal enterpriseBaseTax = baseTax;
				const decimal enterpriseInterestSinkingTax = baseTax;
				const decimal enterpriseMaintenanceOperationsTax = 0;
				const int enterpriseTaxYear = taxYear;
				ConfigureEnterpriseResponseToTaxRecordRequestWith2TaxRecords(enterpriseMaintenanceOperationsTax,
					enterpriseTaxYear,
					enterpriseBaseTax,
					enterpriseInterestSinkingTax,
					jurisdiction.Key,
                    false);
				var anySubjurisdiction = TestObjects.AnySubjurisdiction;
				anySubjurisdiction.Jurisdiction = jurisdiction;

				var caseWrapper = Wrappers.Subcutaneous
					.NewSuit()
					.Save()
                    .ReturnToCase()
                    .NewPlaintiff()
					.Save()
					.ReturnToCase()
					.NewTract()
					.Save()
					.NewPropertyAccount()
					.Set(x => x.AccountNumber = "123123")
					.Save(false, useRandomEnterprisePropertyAccountId: true)
					.NewPropertyTaxRecord(anySubjurisdiction.Id, taxYear, baseTax, DateTimeExtensions.GetDelinquencyDate(taxYear))
					.Update()
					.ReturnToCase();

				var propertyAccount = Wrappers.Subcutaneous.Repository.GetAll<TractPropertyAccount>().First();

				caseWrapper
					.UpdateTaxes()
					.CheckAllTaxRecords()
					.Save();

				propertyAccount.TractTaxRecords.Count.ShouldBeEqualTo(2);
				var tractTaxRecord = propertyAccount.TractTaxRecords.First(x => x.TaxYear == enterpriseTaxYear + 1);
				tractTaxRecord.BaseTax.ShouldBeEqualTo(enterpriseBaseTax);
				tractTaxRecord.InterestSinkingTax.ShouldBeEqualTo(enterpriseInterestSinkingTax);
				tractTaxRecord.MaintenanceOperationsTax.ShouldBeEqualTo(enterpriseMaintenanceOperationsTax);
			}

			[Test][Retry(2)]
			public void Given_there_are_new_taxes_in_Enterprise_and_the_EnterpriseId_exists_under_two_tracts_in_Suit_and_matching_with_non_random_enterprise_property_account_id()
			{
				var jurisdiction = TestObjects.AnyJurisdiction;
				jurisdiction.JurisdictionCode = "L1";
				jurisdiction.BaseTaxType = BaseTaxType.Total;

				const int taxYear = 2011;
				const int baseTax = 243;
				const decimal enterpriseBaseTax = baseTax;
				const decimal enterpriseInterestSinkingTax = baseTax;
				const decimal enterpriseMaintenanceOperationsTax = 0;
				const int enterpriseTaxYear = taxYear;
				ConfigureEnterpriseResponseToTaxRecordRequestWith2TaxRecords(enterpriseMaintenanceOperationsTax,
					enterpriseTaxYear,
					enterpriseBaseTax,
					enterpriseInterestSinkingTax,
					jurisdiction.Key);
				TractPropertyAccount propertyAccount1 = null;
				var anySubjurisdiction = TestObjects.AnySubjurisdiction;
				anySubjurisdiction.Jurisdiction = jurisdiction;

				var caseWrapper = Wrappers.Subcutaneous
					.NewSuit()
					.Save()
                    .ReturnToCase()
                    .NewPlaintiff()
					.Save()
					.ReturnToCase()
					.NewTract()
					.Save()
					.NewPropertyAccount()
					.Set(x => x.AccountNumber = "123123")
					.Save(false)
					.Set(x => propertyAccount1 = IoCUtility.GetInstance<IMediator>().GetTractPropertyAccount(x.Id.ToInt32()))
					.NewPropertyTaxRecord(anySubjurisdiction.Id, taxYear, baseTax, DateTimeExtensions.GetDelinquencyDate(taxYear))
					.Update()
					.ReturnToCase()
					.NewTract()
					.Save()
					.NewPropertyAccount()
					.Set(x => x.AccountNumber = "321123")
					.Save(false)
					.ReturnToCase();

				caseWrapper
					.UpdateTaxes()
					.CheckAllTaxRecords()
					.Save();

				propertyAccount1.TractTaxRecords.Count.ShouldBeEqualTo(2);
				var tractTaxRecord = propertyAccount1.TractTaxRecords.First(x => x.TaxYear == enterpriseTaxYear + 1);
				tractTaxRecord.BaseTax.ShouldBeEqualTo(enterpriseBaseTax);
				tractTaxRecord.InterestSinkingTax.ShouldBeEqualTo(enterpriseInterestSinkingTax);
				tractTaxRecord.MaintenanceOperationsTax.ShouldBeEqualTo(enterpriseMaintenanceOperationsTax);
			}
			[Test][Retry(2)]
			public void Given_there_are_new_taxes_in_Enterprise_and_the_EnterpriseId_exists_under_two_tracts_in_Suit_and_matching_with_random_enterprise_property_account_id()
			{
				var jurisdiction = TestObjects.AnyJurisdiction;
				jurisdiction.JurisdictionCode = "L1";
				jurisdiction.BaseTaxType = BaseTaxType.Total;

				const int taxYear = 2011;
				const int baseTax = 243;
				const decimal enterpriseBaseTax = baseTax;
				const decimal enterpriseInterestSinkingTax = baseTax;
				const decimal enterpriseMaintenanceOperationsTax = 0;
				const int enterpriseTaxYear = taxYear;
				ConfigureEnterpriseResponseToTaxRecordRequestWith2TaxRecords(enterpriseMaintenanceOperationsTax,
					enterpriseTaxYear,
					enterpriseBaseTax,
					enterpriseInterestSinkingTax,
					jurisdiction.Key,
                    false);
				TractPropertyAccount propertyAccount1 = null;
				var anySubjurisdiction = TestObjects.AnySubjurisdiction;
				anySubjurisdiction.Jurisdiction = jurisdiction;

				var caseWrapper = Wrappers.Subcutaneous
					.NewSuit()
					.Save()
                    .ReturnToCase()
                    .NewPlaintiff()
					.Save()
					.ReturnToCase()
					.NewTract()
					.Save()
					.NewPropertyAccount()
					.Set(x => x.AccountNumber = "123123")
					.Set(x => x.PropertyType.SelectedValue = new DropDownListItemModel(PropertyAccountType.Real.Key, null))
					.Save(false, useRandomEnterprisePropertyAccountId: true)
					.Set(x => propertyAccount1 = IoCUtility.GetInstance<IMediator>().GetTractPropertyAccount(x.Id.ToInt32()))
					.NewPropertyTaxRecord(anySubjurisdiction.Id, taxYear, baseTax, DateTimeExtensions.GetDelinquencyDate(taxYear))
					.Update()
					.ReturnToCase()
					.NewTract()
					.Save()
					.NewPropertyAccount()
					.Set(x => x.AccountNumber = "321123")
                    .Set(x => x.PropertyType.SelectedValue = new DropDownListItemModel(PropertyAccountType.Real.Key, null))
					.Save(false, useRandomEnterprisePropertyAccountId: true)
					.ReturnToCase();

				caseWrapper
					.UpdateTaxes()
					.CheckAllTaxRecords()
					.Save();

				propertyAccount1.TractTaxRecords.Count.ShouldBeEqualTo(2);
				var tractTaxRecord = propertyAccount1.TractTaxRecords.First(x => x.TaxYear == enterpriseTaxYear + 1);
				tractTaxRecord.BaseTax.ShouldBeEqualTo(enterpriseBaseTax);
				tractTaxRecord.InterestSinkingTax.ShouldBeEqualTo(enterpriseInterestSinkingTax);
				tractTaxRecord.MaintenanceOperationsTax.ShouldBeEqualTo(enterpriseMaintenanceOperationsTax);
			}

			[Test][Retry(2)]
			public void Given_there_are_no_changes_to_tax_records_in_Enterprise_and_Jurisdiction_tax_type_is_MOIS_and_matching_with_non_random_enterprise_property_account_id()
			{
				var jurisdiction = TestObjects.AnyJurisdiction;
				jurisdiction.JurisdictionCode = "L1";
				jurisdiction.BaseTaxType = BaseTaxType.Mois;
				const int taxYear = 2011;
				const int baseTax = 243;

				const decimal enterpriseBaseTax = baseTax;
				const decimal enterpriseInterestSinkingTax = baseTax;
				const decimal enterpriseMaintenanceOperationsTax = 0;
				const int enterpriseTaxYear = taxYear;
				InjectPropertyAccountIntoRavenDb(enterpriseMaintenanceOperationsTax,
					enterpriseTaxYear,
					enterpriseBaseTax,
					enterpriseInterestSinkingTax,
					jurisdiction.Key);

				var anySubjurisdiction = TestObjects.AnySubjurisdiction;
				anySubjurisdiction.Jurisdiction = jurisdiction;

				var caseWrapper = Wrappers.Subcutaneous
					.NewSuit()
					.Save()
                    .ReturnToCase()
                    .NewPlaintiff()
					.Save()
					.ReturnToCase()
					.NewTract()
					.Save()
					.NewPropertyAccount()
					.Set(x => x.AccountNumber = "123123")
					.Save(false)
					.NewPropertyTaxRecord(anySubjurisdiction.Id, taxYear, baseTax, DateTimeExtensions.GetDelinquencyDate(taxYear))
					.Update()
					.ReturnToCase();

				var propertyAccount = Wrappers.Subcutaneous.Repository.GetAll<TractPropertyAccount>().First();

				caseWrapper
					.UpdateTaxes()
					.CheckAllTaxRecords()
					.Save();

				var tractTaxRecord = propertyAccount.TractTaxRecords.First();
				tractTaxRecord.BaseTax.ShouldBeEqualTo(baseTax);
			}
			[Test][Retry(2)]
			public void Given_there_are_no_changes_to_tax_records_in_Enterprise_and_Jurisdiction_tax_type_is_MOIS_and_matching_with_random_enterprise_property_account_id()
			{
				var jurisdiction = TestObjects.AnyJurisdiction;
				jurisdiction.JurisdictionCode = "L1";
				jurisdiction.BaseTaxType = BaseTaxType.Mois;
				const int taxYear = 2011;
				const int baseTax = 243;

				const decimal enterpriseBaseTax = baseTax;
				const decimal enterpriseInterestSinkingTax = baseTax;
				const decimal enterpriseMaintenanceOperationsTax = 0;
				const int enterpriseTaxYear = taxYear;
				InjectPropertyAccountIntoRavenDb(enterpriseMaintenanceOperationsTax,
					enterpriseTaxYear,
					enterpriseBaseTax,
					enterpriseInterestSinkingTax,
					jurisdiction.Key,
                    useRandomEnterprisePropertyAccountId:true);

				var anySubjurisdiction = TestObjects.AnySubjurisdiction;
				anySubjurisdiction.Jurisdiction = jurisdiction;

				var caseWrapper = Wrappers.Subcutaneous
					.NewSuit()
					.Save()
                    .ReturnToCase()
                    .NewPlaintiff()
					.Save()
					.ReturnToCase()
					.NewTract()
					.Save()
					.NewPropertyAccount()
					.Set(x => x.AccountNumber = "123123")
					.Save(false, useRandomEnterprisePropertyAccountId: true)
					.NewPropertyTaxRecord(anySubjurisdiction.Id, taxYear, baseTax, DateTimeExtensions.GetDelinquencyDate(taxYear))
					.Update()
					.ReturnToCase();

				var propertyAccount = Wrappers.Subcutaneous.Repository.GetAll<TractPropertyAccount>().First();

				caseWrapper
					.UpdateTaxes()
					.CheckAllTaxRecords()
					.Save();

				var tractTaxRecord = propertyAccount.TractTaxRecords.First();
				tractTaxRecord.BaseTax.ShouldBeEqualTo(baseTax);
			}

			[Test][Retry(2)]
			public void Given_there_are_no_changes_to_tax_records_in_Enterprise_and_Jurisdiction_tax_type_is_Total_and_matching_with_non_random_enterprise_property_account_id()
			{
				var jurisdiction = TestObjects.AnyJurisdiction;
				jurisdiction.JurisdictionCode = "L1";
				jurisdiction.BaseTaxType = BaseTaxType.Total;
				const int taxYear = 2011;
				const int baseTax = 243;

				const decimal enterpriseBaseTax = baseTax;
				const decimal enterpriseInterestSinkingTax = baseTax;
				const decimal enterpriseMaintenanceOperationsTax = 0;
				const int enterpriseTaxYear = taxYear;
				InjectPropertyAccountIntoRavenDb(enterpriseMaintenanceOperationsTax,
					enterpriseTaxYear,
					enterpriseBaseTax,
					enterpriseInterestSinkingTax,
					jurisdiction.Key);

				var anySubjurisdiction = TestObjects.AnySubjurisdiction;
				anySubjurisdiction.Jurisdiction = jurisdiction;

				var caseWrapper = Wrappers.Subcutaneous
					.NewSuit()
					.Save()
                    .ReturnToCase()
                    .NewPlaintiff()
					.Save()
					.ReturnToCase()
					.NewTract()
					.Save()
					.NewPropertyAccount()
					.Set(x => x.AccountNumber = "123123")
					.Save(false)
					.NewPropertyTaxRecord(anySubjurisdiction.Id, taxYear, baseTax, DateTimeExtensions.GetDelinquencyDate(taxYear))
					.Update()
					.ReturnToCase();

				var propertyAccount = Wrappers.Subcutaneous.Repository.GetAll<TractPropertyAccount>().First();

				caseWrapper
					.UpdateTaxes()
					.CheckAllTaxRecords()
					.Save();

				var tractTaxRecord = propertyAccount.TractTaxRecords.First();
				tractTaxRecord.BaseTax.ShouldBeEqualTo(baseTax);
			}
			[Test][Retry(2)]
			public void Given_there_are_no_changes_to_tax_records_in_Enterprise_and_Jurisdiction_tax_type_is_Total_and_matching_with_random_enterprise_property_account_id()
			{
				var jurisdiction = TestObjects.AnyJurisdiction;
				jurisdiction.JurisdictionCode = "L1";
				jurisdiction.BaseTaxType = BaseTaxType.Total;
				const int taxYear = 2011;
				const int baseTax = 243;

				const decimal enterpriseBaseTax = baseTax;
				const decimal enterpriseInterestSinkingTax = baseTax;
				const decimal enterpriseMaintenanceOperationsTax = 0;
				const int enterpriseTaxYear = taxYear;
				InjectPropertyAccountIntoRavenDb(enterpriseMaintenanceOperationsTax,
					enterpriseTaxYear,
					enterpriseBaseTax,
					enterpriseInterestSinkingTax,
					jurisdiction.Key,
                    useRandomEnterprisePropertyAccountId:true);

				var anySubjurisdiction = TestObjects.AnySubjurisdiction;
				anySubjurisdiction.Jurisdiction = jurisdiction;

				var caseWrapper = Wrappers.Subcutaneous
					.NewSuit()
					.Save()
                    .ReturnToCase()
                    .NewPlaintiff()
					.Save()
					.ReturnToCase()
					.NewTract()
					.Save()
					.NewPropertyAccount()
					.Set(x => x.AccountNumber = "123123")
					.Save(false, useRandomEnterprisePropertyAccountId: true)
					.NewPropertyTaxRecord(anySubjurisdiction.Id, taxYear, baseTax, DateTimeExtensions.GetDelinquencyDate(taxYear))
					.Update()
					.ReturnToCase();

				var propertyAccount = Wrappers.Subcutaneous.Repository.GetAll<TractPropertyAccount>().First();

				caseWrapper
					.UpdateTaxes()
					.CheckAllTaxRecords()
					.Save();

				var tractTaxRecord = propertyAccount.TractTaxRecords.First();
				tractTaxRecord.BaseTax.ShouldBeEqualTo(baseTax);
			}

			[Test][Retry(2)]
			public void Given_there_are_taxes_that_no_longer_exist_in_Enterprise_and_Jurisdiction_tax_type_is_MOIS_and_matching_with_non_random_enterprise_property_account_id()
			{
				var jurisdiction = TestObjects.AnyJurisdiction;
				jurisdiction.JurisdictionCode = "LJ1";
				jurisdiction.BaseTaxType = BaseTaxType.Mois;

				const int taxYear = 2011;
				const int baseTax = 243;
				const int maintenanceOperationsTax = 20;
				const int interestSinkingTax = 40;
				InjectPropertyAccountIntoRavenDb(0m, 2011, 0m, 0m, jurisdiction.Key);

				var anySubjurisdiction = TestObjects.AnySubjurisdiction;
				anySubjurisdiction.Jurisdiction = jurisdiction;

				var caseWrapper = Wrappers.Subcutaneous
					.NewSuit()
					.Save()
                    .ReturnToCase()
                    .NewPlaintiff()
					.Save()
					.ReturnToCase()
					.NewTract()
					.Save()
					.NewPropertyAccount()
					.Set(x => x.AccountNumber = "123123")
					.Save()
					.NewPropertyTaxRecord(anySubjurisdiction.Id, taxYear, baseTax, DateTimeExtensions.GetDelinquencyDate(taxYear))
					.Update()
					.ReturnToCase();

				var propertyAccount = Wrappers.Subcutaneous.Repository.GetAll<TractPropertyAccount>().First();
//				propertyAccount.EnterpriseId = Key;
				var suitTaxRecord = propertyAccount.TractTaxRecords.First();
				suitTaxRecord.MaintenanceOperationsTax = maintenanceOperationsTax;
				suitTaxRecord.InterestSinkingTax = interestSinkingTax;

				caseWrapper
					.UpdateTaxes()
					.CheckAllTaxRecords()
					.Save();

				propertyAccount.TractTaxRecords.ShouldBeEmpty();
			}
			[Test][Retry(2)]
			public void Given_there_are_taxes_that_no_longer_exist_in_Enterprise_and_Jurisdiction_tax_type_is_MOIS_and_matching_with_random_enterprise_property_account_id()
			{
				var jurisdiction = TestObjects.AnyJurisdiction;
				jurisdiction.JurisdictionCode = "LJ1";
				jurisdiction.BaseTaxType = BaseTaxType.Mois;

				const int taxYear = 2011;
				const int baseTax = 243;
				const int maintenanceOperationsTax = 20;
				const int interestSinkingTax = 40;
				InjectPropertyAccountIntoRavenDb(0m, 2011, 0m, 0m, jurisdiction.Key, useRandomEnterprisePropertyAccountId:true);

				var anySubjurisdiction = TestObjects.AnySubjurisdiction;
				anySubjurisdiction.Jurisdiction = jurisdiction;

				var caseWrapper = Wrappers.Subcutaneous
					.NewSuit()
					.Save()
                    .ReturnToCase()
                    .NewPlaintiff()
					.Save()
					.ReturnToCase()
					.NewTract()
					.Save()
					.NewPropertyAccount()
					.Set(x => x.AccountNumber = "123123")
					.Save(useRandomEnterprisePropertyAccountId: true)
					.NewPropertyTaxRecord(anySubjurisdiction.Id, taxYear, baseTax, DateTimeExtensions.GetDelinquencyDate(taxYear))
					.Update()
					.ReturnToCase();

				var propertyAccount = Wrappers.Subcutaneous.Repository.GetAll<TractPropertyAccount>().First();
//				propertyAccount.EnterpriseId = Key;
				var suitTaxRecord = propertyAccount.TractTaxRecords.First();
				suitTaxRecord.MaintenanceOperationsTax = maintenanceOperationsTax;
				suitTaxRecord.InterestSinkingTax = interestSinkingTax;

				caseWrapper
					.UpdateTaxes()
					.CheckAllTaxRecords()
					.Save();

				propertyAccount.TractTaxRecords.ShouldBeEmpty();
			}

			[Test][Retry(2)]
			public void Given_there_are_taxes_that_no_longer_exist_in_Enterprise_and_Jurisdiction_tax_type_is_Total_and_matching_with_non_random_enterprise_property_account_id()
			{
				var jurisdiction = TestObjects.AnyJurisdiction;
				jurisdiction.JurisdictionCode = "LJ1";
				jurisdiction.BaseTaxType = BaseTaxType.Total;

				const int taxYear = 2011;
				const int baseTax = 243;
				const int maintenanceOperationsTax = 20;
				const int interestSinkingTax = 40;
				InjectPropertyAccountIntoRavenDb(0m, 2011, 0m, 0m, jurisdiction.Key);

				var anySubjurisdiction = TestObjects.AnySubjurisdiction;
				anySubjurisdiction.Jurisdiction = jurisdiction;

				var caseWrapper = Wrappers.Subcutaneous
					.NewSuit()
					.Save()
                    .ReturnToCase()
                    .NewPlaintiff()
					.Save()
					.ReturnToCase()
					.NewTract()
					.Save()
					.NewPropertyAccount()
					.Set(x => x.AccountNumber = "123123")
					.Save()
					.NewPropertyTaxRecord(anySubjurisdiction.Id, taxYear, baseTax, DateTimeExtensions.GetDelinquencyDate(taxYear))
					.Update()
					.ReturnToCase();

				var propertyAccount = Wrappers.Subcutaneous.Repository.GetAll<TractPropertyAccount>().First();
//				propertyAccount.EnterpriseId = Key;
				var suitTaxRecord = propertyAccount.TractTaxRecords.First();
				suitTaxRecord.MaintenanceOperationsTax = maintenanceOperationsTax;
				suitTaxRecord.InterestSinkingTax = interestSinkingTax;

				caseWrapper
					.UpdateTaxes()
					.CheckAllTaxRecords()
					.Save();

				propertyAccount.TractTaxRecords.ShouldBeEmpty();
			}
			[Test][Retry(2)]
			public void Given_there_are_taxes_that_no_longer_exist_in_Enterprise_and_Jurisdiction_tax_type_is_Total_and_matching_with_random_enterprise_property_account_id()
			{
				var jurisdiction = TestObjects.AnyJurisdiction;
				jurisdiction.JurisdictionCode = "LJ1";
				jurisdiction.BaseTaxType = BaseTaxType.Total;

				const int taxYear = 2011;
				const int baseTax = 243;
				const int maintenanceOperationsTax = 20;
				const int interestSinkingTax = 40;
				InjectPropertyAccountIntoRavenDb(0m, 2011, 0m, 0m, jurisdiction.Key, useRandomEnterprisePropertyAccountId:true);

				var anySubjurisdiction = TestObjects.AnySubjurisdiction;
				anySubjurisdiction.Jurisdiction = jurisdiction;

				var caseWrapper = Wrappers.Subcutaneous
					.NewSuit()
					.Save()
                    .ReturnToCase()
                    .NewPlaintiff()
					.Save()
					.ReturnToCase()
					.NewTract()
					.Save()
					.NewPropertyAccount()
					.Set(x => x.AccountNumber = "123123")
					.Save(useRandomEnterprisePropertyAccountId:true)
					.NewPropertyTaxRecord(anySubjurisdiction.Id, taxYear, baseTax, DateTimeExtensions.GetDelinquencyDate(taxYear))
					.Update()
					.ReturnToCase();

				var propertyAccount = Wrappers.Subcutaneous.Repository.GetAll<TractPropertyAccount>().First();
//				propertyAccount.EnterpriseId = Key;
				var suitTaxRecord = propertyAccount.TractTaxRecords.First();
				suitTaxRecord.MaintenanceOperationsTax = maintenanceOperationsTax;
				suitTaxRecord.InterestSinkingTax = interestSinkingTax;

				caseWrapper
					.UpdateTaxes()
					.CheckAllTaxRecords()
					.Save();

				propertyAccount.TractTaxRecords.ShouldBeEmpty();
			}

			private static EnterprisePropertyAccount InjectPropertyAccountIntoRavenDb(decimal enterpriseMaintenanceOperationsTax,
				int enterpriseTaxYear,
				decimal enterpriseBaseTax,
				decimal enterpriseInterestSinkingTax,
// ReSharper disable once SuggestBaseTypeForParameter
				string jurisdictionKey,
				DateTime? enterpriseDelinquencyDate = null,
				string paidIndicator = null,
                bool useRandomEnterprisePropertyAccountId = false)
			{
				if (paidIndicator is null)
				{
					paidIndicator = PaidIndicatorType.No.Key;
				}
				var enterprisePropertyAccount = new EnterprisePropertyAccount
				{
					JurisdictionKey = jurisdictionKey,
					AccountNumber = "123123",
					LastUpdatedByClient = "9/11/2016".GetDate(),
					TaxRecords = new List<TaxRecord>
					{
						new TaxRecord
						{
							BaseTax = enterpriseBaseTax,
							InterestSinkingTax = enterpriseInterestSinkingTax,
							MaintenanceOperationsTax = enterpriseMaintenanceOperationsTax,
							SubjurisdictionKey =
								TestObjects.AnySubjurisdiction.Key,
							TaxYear = enterpriseTaxYear,
							PaidIndicator = paidIndicator,
							DelinquencyDate = DateTimeExtensions.GetDelinquencyDate(enterpriseTaxYear, enterpriseDelinquencyDate),
							CancelIndicator = CancelIndicatorType.No.Key
						}
					},
					TaxRollOwner = new Owner
					{
						Name = "Bob Jones",
						Address = new Address
						{
							Street = "700 Jeffrey Way",
							City = "Round Rock",
							State = "TX",
							ZipCode = "78665"
						}
					}
				};

                SubcutaneousCaseNewPropertyAccountWrapper.SetEnterprisePropertyAccountId(enterprisePropertyAccount, useRandomEnterprisePropertyAccountId);

                IoCUtility.GetInstance<IRavenDbSaveService>().Save(enterprisePropertyAccount);
                return enterprisePropertyAccount;
            }

			private static void ConfigureEnterpriseResponseToTaxRecordRequestWith2TaxRecords(decimal enterpriseMaintenanceOperationsTax,
				int enterpriseTaxYear,
				decimal enterpriseBaseTax,
				decimal enterpriseInterestSinkingTax,
// ReSharper disable once SuggestBaseTypeForParameter
				string jurisdictionKey,
                bool useRandomEnterprisePropertyAccountId = false)
			{
				var anySubjurisdiction = TestObjects.AnySubjurisdiction;
				var enterprisePropertyAccount = new EnterprisePropertyAccount
				{
					JurisdictionKey = jurisdictionKey,
					AccountNumber = "123123",
					LastUpdatedByClient = new DateTime(2016, 11, 9),
					TaxRecords = new List<TaxRecord>
					{
						new TaxRecord
						{
							BaseTax = enterpriseBaseTax,
							InterestSinkingTax = enterpriseInterestSinkingTax,
							MaintenanceOperationsTax = enterpriseMaintenanceOperationsTax,
							SubjurisdictionKey = anySubjurisdiction.Key,
							TaxYear = enterpriseTaxYear,
							DelinquencyDate = DateTimeExtensions.GetDelinquencyDate(enterpriseTaxYear),
							CancelIndicator = CancelIndicatorType.No.Key,
							PaidIndicator = PaidIndicatorType.No.Key
						},
						new TaxRecord
						{
							BaseTax = enterpriseBaseTax,
							InterestSinkingTax = enterpriseInterestSinkingTax,
							MaintenanceOperationsTax = enterpriseMaintenanceOperationsTax,
							SubjurisdictionKey = anySubjurisdiction.Key,
							TaxYear = enterpriseTaxYear + 1,
							DelinquencyDate = DateTimeExtensions.GetDelinquencyDate(enterpriseTaxYear+1),
							CancelIndicator = CancelIndicatorType.No.Key,
							PaidIndicator = PaidIndicatorType.No.Key
						}
					},
					TaxRollOwner = new Owner
					{
						Name = "Bob Jones",
						Address = new Address
						{
							Street = "700 Jeffrey Way",
							City = "Round Rock",
							State = "TX",
							ZipCode = "78665"
						}
					}
				};

                SubcutaneousCaseNewPropertyAccountWrapper.SetEnterprisePropertyAccountId(enterprisePropertyAccount, useRandomEnterprisePropertyAccountId);

                IoCUtility.GetInstance<IRavenDbSaveService>().Save(enterprisePropertyAccount);
			}

			private static EnterprisePropertyAccount ConfigureEnterpriseResponseToTaxRecordRequestWithNewSubjurisdictionTaxRecords(decimal enterpriseMaintenanceOperationsTax,
				int enterpriseTaxYear,
				decimal enterpriseBaseTax,
				decimal enterpriseInterestSinkingTax,
// ReSharper disable once SuggestBaseTypeForParameter
				string jurisdictionKey,
                bool useRandomEnterprisePropertyAccountId=false)
			{
				var subjurisdiction = TestObjects.GetNewSubjurisdiction();
				subjurisdiction.Jurisdiction.SubjurisdictionsArePlaintiffs = true;
				Wrappers.Subcutaneous.SaveService.Save(subjurisdiction);

				var enterprisePropertyAccount = new EnterprisePropertyAccount
				{
					JurisdictionKey = jurisdictionKey,
					AccountNumber = "123123",
					LastUpdatedByClient = new DateTime(2016, 11, 9),
					TaxRecords = new List<TaxRecord>
					{
						new TaxRecord
						{
							BaseTax = enterpriseBaseTax,
							InterestSinkingTax = enterpriseInterestSinkingTax,
							MaintenanceOperationsTax = enterpriseMaintenanceOperationsTax,
							SubjurisdictionKey = subjurisdiction.Key,
							TaxYear = enterpriseTaxYear + 1,
							DelinquencyDate = DateTimeExtensions.GetDelinquencyDate(enterpriseTaxYear),
							CancelIndicator = CancelIndicatorType.No.Key,
							PaidIndicator = PaidIndicatorType.No.Key
						}
					},
					TaxRollOwner = new Owner
					{
						Name = "Bob Jones",
						Address = new Address
						{
							Street = "700 Jeffrey Way",
							City = "Round Rock",
							State = "TX",
							ZipCode = "78665"
						}
					}
				};

                SubcutaneousCaseNewPropertyAccountWrapper.SetEnterprisePropertyAccountId(enterprisePropertyAccount, useRandomEnterprisePropertyAccountId);

                IoCUtility.GetInstance<IRavenDbSaveService>().Save(enterprisePropertyAccount);
                return enterprisePropertyAccount;
            }
		}
	}
}