using System;
using System.Linq;

using FluentAssert;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Subcutaneous;

namespace SuitSystem.Tests.Slow.Subcutaneous.Statistics
{
    [UsedImplicitly]
    [TestFixture]
    public class BankruptcyStatisticCreationTests : SubcutaneousIntegrationTestWithRepositoryAndFileSystemResetBeforeEachTest
    {
        [Test][Retry(2)]
        public void Given_AdministrativeExpenseClaim_with_1_claimant_having_1_PropertyAccount_having_TaxRecords_before_on_and_after_the_file_date_year_and_1_claimant_having_no_Tracts()
        {
            BankruptcyClaimantAngularModel claimant = null;
            Web.Tests.Subcutaneous.Wrappers.Subcutaneous.SetCurrentDateTime(new DateTime(2011, 3, 23));

            const int taxYear = 2010;
            var dateFiled = new DateTime(taxYear + 1, 3, 1);
            const int baseTax1 = 121;
            const int baseTax2 = 243;
            const int baseTax3 = 365;
            var jurisdiction = TestObjects.AnyJurisdiction;
            var subjurisdiction = TestObjects.AnySubjurisdiction;

            Web.Tests.Subcutaneous.Wrappers.Subcutaneous
                .NewBankruptcy()
                .Set(x => x.DateFiled = dateFiled)
                .Save()
                .NewTract()
                .Save()
                .NewPropertyAccount()
                .Set(x => x.AccountNumber = "abc123")
                .Set(x => x.Jurisdiction.SelectedValue = GetJurisdictionsForTaxCollectionThatAreActiveDropDownList.GetItem(jurisdiction, false))
                .Set(x => x.PropertyType.SelectedValue = new DropDownListItemModel(PropertyAccountType.Real.Key, null))
                .Save()
                .NewPropertyTaxRecord(subjurisdiction.Id, taxYear, baseTax1, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear))
                .Update()
                .NewPropertyTaxRecord(subjurisdiction.Id, dateFiled.Year, baseTax2, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(dateFiled.Year))
                .Update()
                .NewPropertyTaxRecord(subjurisdiction.Id, dateFiled.Year + 1, baseTax3, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(dateFiled.Year + 1))
                .Update()
                .ReturnToCase()
                .NewPotentialClaimant()
                .GetModel(x => claimant = x)
                .Save()
                .SetAsFullClaimant()
                .Update()
                .ReturnToCase()
                .NewPotentialClaimant(TestObjects.GetOrCreateJurisdiction())
                .Save()
                .ReturnToCase()
                .GotoGenerateDocuments()
                .SelectClaims()
                .Select(DocumentType.AdminExpenseClaim)
                .GotoGenerationDetails()
                .SelectClaimant(claimant)
                .SelectClaimantTracts(claimant, DocumentType.AdminExpenseClaim)
                .Generate();

            var statistics = Web.Tests.Subcutaneous.Wrappers.Subcutaneous.Repository.GetAll<BankruptcyStatistic>().ToList();

            statistics.Count.ShouldBeEqualTo(1);
            var first = statistics.First();
            first.BaseTax.ShouldBeEqualTo(baseTax3);
            CheckRequiredFields(first);
        }

        [Test][Retry(2)]
        public void Given_NoticeOfAppearance_with_1_claimant_having_1_PropertyAccount_having_2_TaxRecords()
        {
            BankruptcyClaimantAngularModel claimant = null;
            Web.Tests.Subcutaneous.Wrappers.Subcutaneous.SetCurrentDateTime(new DateTime(2011, 3, 23));

            const int taxYear = 2010;
            var dateFiled = new DateTime(taxYear + 1, 3, 1);
            const int baseTax1 = 121;
            const int baseTax2 = 243;
            var jurisdiction = TestObjects.AnyJurisdiction;
            var subjurisdiction = TestObjects.AnySubjurisdiction;

            Web.Tests.Subcutaneous.Wrappers.Subcutaneous
                .NewBankruptcy()
                .Set(x => x.DateFiled = dateFiled)
                .Save()
                .NewTract()
                .Save()
                .NewPropertyAccount()
                .Set(x => x.AccountNumber = "abc123")
                .Set(x => x.Jurisdiction.SelectedValue = GetJurisdictionsForTaxCollectionThatAreActiveDropDownList.GetItem(jurisdiction, false))
                .Set(x => x.PropertyType.SelectedValue = new DropDownListItemModel(PropertyAccountType.Real.Key, null))
                .Save()
                .NewPropertyTaxRecord(subjurisdiction.Id, taxYear, baseTax1, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear))
                .Update()
                .NewPropertyTaxRecord(subjurisdiction.Id, dateFiled.Year, baseTax2, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(dateFiled.Year))
                .Update()
                .ReturnToCase()
                .NewPotentialClaimant()
                .GetModel(x => claimant = x)
                .Save()
                .ReturnToCase()
                .GotoGenerateDocuments()
                .SelectClaims()
                .Select(DocumentType.NoticeOfAppearance)
                .GotoGenerationDetails()
                .SelectClaimant(claimant)
                .Generate();

            var statistics = Web.Tests.Subcutaneous.Wrappers.Subcutaneous.Repository.GetAll<BankruptcyStatistic>().ToList();

            statistics.Count.ShouldBeEqualTo(1);
            var first = statistics.First();
            first.BaseTax.ShouldBeEqualTo(baseTax1 + baseTax2);
            CheckRequiredFields(first);
        }

        [Test][Retry(2)]
        public void Given_NoticeOfAppearance_with_1_claimant_having_1_PropertyAccount_having_no_TaxRecords()
        {
            BankruptcyClaimantAngularModel claimant = null;
            Web.Tests.Subcutaneous.Wrappers.Subcutaneous.SetCurrentDateTime(new DateTime(2012, 3, 23));
            var jurisdiction = TestObjects.AnyJurisdiction;

            Web.Tests.Subcutaneous.Wrappers.Subcutaneous
                .NewBankruptcy()
                .Save()
                .NewTract()
                .Save()
                .NewPropertyAccount()
                .Set(x => x.AccountNumber = "abc123")
                .Set(x => x.Jurisdiction.SelectedValue = GetJurisdictionsForTaxCollectionThatAreActiveDropDownList.GetItem(jurisdiction, false))
                .Set(x => x.PropertyType.SelectedValue = new DropDownListItemModel(PropertyAccountType.Real.Key, null))
                .Save()
                .ReturnToCase()
                .NewPotentialClaimant()
                .GetModel(x => claimant = x)
                .Save()
                .ReturnToCase()
                .GotoGenerateDocuments()
                .SelectClaims()
                .Select(DocumentType.NoticeOfAppearance)
                .GotoGenerationDetails()
                .SelectClaimant(claimant)
                .Generate();

            var statistics = Web.Tests.Subcutaneous.Wrappers.Subcutaneous.Repository.GetAll<BankruptcyStatistic>().ToList();

            statistics.Count.ShouldBeEqualTo(1);
            var first = statistics.First();
            first.BaseTax.ShouldBeEqualTo(0);
            first.TotalDue.ShouldBeEqualTo(0);
            first.SubjurisdictionCode.ShouldBeNull();
            first.JurisdictionCode.ShouldNotBeNullOrEmpty();
        }

        [Test][Retry(2)]
        public void Given_NoticeOfAppearance_with_1_claimant_having_1_Tract_and_no_PropertyAccounts()
        {
            BankruptcyClaimantAngularModel claimant = null;
            Web.Tests.Subcutaneous.Wrappers.Subcutaneous.SetCurrentDateTime(new DateTime(2012, 3, 23));

            Web.Tests.Subcutaneous.Wrappers.Subcutaneous
                .NewBankruptcy()
                .Save()
                .NewTract()
                .Save()
                .ReturnToCase()
                .NewPotentialClaimant()
                .GetModel(x => claimant = x)
                .Save()
                .ReturnToCase()
                .GotoGenerateDocuments()
                .SelectClaims()
                .Select(DocumentType.NoticeOfAppearance)
                .GotoGenerationDetails()
                .SelectClaimant(claimant)
                .Generate();

            var statistics = Web.Tests.Subcutaneous.Wrappers.Subcutaneous.Repository.GetAll<BankruptcyStatistic>().ToList();

            statistics.Count.ShouldBeEqualTo(1);
            var first = statistics.First();
            first.BaseTax.ShouldBeEqualTo(0);
            first.TotalDue.ShouldBeEqualTo(0);
            first.SubjurisdictionCode.ShouldBeNull();
            first.JurisdictionCode.ShouldNotBeNullOrEmpty();
        }

        [Test][Retry(2)]
        public void Given_NoticeOfAppearance_with_1_claimant_having_no_Tracts()
        {
            BankruptcyClaimantAngularModel claimant = null;
            Web.Tests.Subcutaneous.Wrappers.Subcutaneous.SetCurrentDateTime(new DateTime(2012, 3, 23));

            Web.Tests.Subcutaneous.Wrappers.Subcutaneous
                .NewBankruptcy()
                .Save()
                .NewPotentialClaimant()
                .GetModel(x => claimant = x)
                .Save()
                .ReturnToCase()
                .GotoGenerateDocuments()
                .SelectClaims()
                .Select(DocumentType.NoticeOfAppearance)
                .GotoGenerationDetails()
                .SelectClaimant(claimant)
                .Generate();

            var statistics = Web.Tests.Subcutaneous.Wrappers.Subcutaneous.Repository.GetAll<BankruptcyStatistic>().ToList();

            statistics.Count.ShouldBeEqualTo(1);
            var first = statistics.First();
            first.BaseTax.ShouldBeEqualTo(0);
            first.TotalDue.ShouldBeEqualTo(0);
            first.SubjurisdictionCode.ShouldBeNull();
            first.JurisdictionCode.ShouldNotBeNullOrEmpty();
        }

        [Test][Retry(2)]
        public void Given_ProofOfClaim_with_1_claimant_having_1_PropertyAccount_having_TaxRecords_before_on_and_after_the_file_date_year()
        {
            BankruptcyClaimantAngularModel claimant = null;
            Web.Tests.Subcutaneous.Wrappers.Subcutaneous.SetCurrentDateTime(new DateTime(2011, 3, 23));

            const int taxYear = 2010;
            var dateFiled = new DateTime(taxYear + 1, 3, 1);
            const int baseTax1 = 121;
            const int baseTax2 = 243;
            const int baseTax3 = 365;
            var jurisdiction = TestObjects.AnyJurisdiction;
            var subjurisdiction = TestObjects.AnySubjurisdiction;

            Web.Tests.Subcutaneous.Wrappers.Subcutaneous
                .NewBankruptcy()
                .Set(x => x.DateFiled = dateFiled)
                .Save()
                .NewTract()
                .Save()
                .NewPropertyAccount()
                .Set(x => x.AccountNumber = "abc123")
                .Set(x => x.Jurisdiction.SelectedValue = GetJurisdictionsForTaxCollectionThatAreActiveDropDownList.GetItem(jurisdiction, false))
                .Set(x => x.PropertyType.SelectedValue = new DropDownListItemModel(PropertyAccountType.Real.Key, null))
                .Save()
                .NewPropertyTaxRecord(subjurisdiction.Id, taxYear, baseTax1, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear))
                .Update()
                .NewPropertyTaxRecord(subjurisdiction.Id, dateFiled.Year, baseTax2, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(dateFiled.Year))
                .Update()
                .NewPropertyTaxRecord(subjurisdiction.Id, dateFiled.Year + 1, baseTax3, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(dateFiled.Year + 1))
                .Update()
                .ReturnToCase()
                .NewPotentialClaimant()
                .GetModel(x => claimant = x)
                .Save()
                .SetAsFullClaimant()
                .Update()
                .ReturnToCase()
                .GotoGenerateDocuments()
                .SelectClaims()
                .Select(DocumentType.ProofOfClaim)
                .GotoGenerationDetails()
                .SelectClaimant(claimant)
                .SelectClaimantTracts(claimant, DocumentType.ProofOfClaim)
                .Generate();

            var statistics = Web.Tests.Subcutaneous.Wrappers.Subcutaneous.Repository.GetAll<BankruptcyStatistic>().ToList();

            statistics.Count.ShouldBeEqualTo(1);
            var first = statistics.First();
            first.BaseTax.ShouldBeEqualTo(baseTax1 + baseTax2);
            CheckRequiredFields(first);
        }

        [Test][Retry(2)]
        public void Given_ProofOfClaim_with_1_claimant_having_1_PropertyAccount_having_TaxRecords_before_on_and_after_the_file_date_year_and_1_claimant_having_no_Tracts()
        {
            BankruptcyClaimantAngularModel claimant = null;
            Web.Tests.Subcutaneous.Wrappers.Subcutaneous.SetCurrentDateTime(new DateTime(2011, 3, 23));

            const int taxYear = 2010;
            var dateFiled = new DateTime(taxYear + 1, 3, 1);
            const int baseTax1 = 121;
            const int baseTax2 = 243;
            const int baseTax3 = 365;
            var jurisdiction = TestObjects.AnyJurisdiction;
            var subjurisdiction = TestObjects.AnySubjurisdiction;

            Web.Tests.Subcutaneous.Wrappers.Subcutaneous
                .NewBankruptcy()
                .Set(x => x.DateFiled = dateFiled)
                .Save()
                .NewTract()
                .Save()
                .NewPropertyAccount()
                .Set(x => x.AccountNumber = "abc123")
                .Set(x => x.Jurisdiction.SelectedValue = GetJurisdictionsForTaxCollectionThatAreActiveDropDownList.GetItem(jurisdiction, false))
                .Set(x => x.PropertyType.SelectedValue = new DropDownListItemModel(PropertyAccountType.Real.Key, null))
                .Save()
                .NewPropertyTaxRecord(subjurisdiction.Id, taxYear, baseTax1, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear))
                .Update()
                .NewPropertyTaxRecord(subjurisdiction.Id, dateFiled.Year, baseTax2, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(dateFiled.Year))
                .Update()
                .NewPropertyTaxRecord(subjurisdiction.Id, dateFiled.Year + 1, baseTax3, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(dateFiled.Year + 1))
                .Update()
                .ReturnToCase()
                .NewPotentialClaimant()
                .GetModel(x => claimant = x)
                .Save()
                .SetAsFullClaimant()
                .Update()
                .ReturnToCase()
                .NewPotentialClaimant(TestObjects.GetOrCreateJurisdiction())
                .Save()
                .ReturnToCase()
                .GotoGenerateDocuments()
                .SelectClaims()
                .Select(DocumentType.ProofOfClaim)
                .GotoGenerationDetails()
                .SelectClaimant(claimant)
                .SelectClaimantTracts(claimant, DocumentType.ProofOfClaim)
                .Generate();

            var statistics = Web.Tests.Subcutaneous.Wrappers.Subcutaneous.Repository.GetAll<BankruptcyStatistic>().ToList();

            statistics.Count.ShouldBeEqualTo(1);
            var first = statistics.First();
            first.BaseTax.ShouldBeEqualTo(baseTax1 + baseTax2);
            CheckRequiredFields(first);
        }

        private static void CheckRequiredFields(BankruptcyStatistic first)
        {
            first.SubjurisdictionCode.ShouldNotBeNullOrEmpty();
            first.JurisdictionCode.ShouldNotBeNullOrEmpty();
        }
    }
}