using System;
using System.Linq;

using FluentAssert;

using JetBrains.Annotations;

using MediatR;

using NUnit.Framework;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Common.Messaging;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Domain.Validators;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Actions.DropDownLists;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.Converters.DropDownLists;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Tests.Slow.Subcutaneous.LastActions;
using SuitSystem.Web.Controllers.Actions.Suit;
using SuitSystem.Web.Tests.Subcutaneous;

namespace SuitSystem.Tests.Slow.Subcutaneous.Suit
{
	[UsedImplicitly]
	public class SuitCaseEditTests
	{
		[TestFixture]
		public class Add_Bankruptcy_Number : SubcutaneousIntegrationTestBase
		{
			[Test][Retry(2)]
			public void Given_a_bankruptcy_number_should_add_the_Bankruptcy_Number_to_the_Case()
			{
				const string bankruptcyNumber = "089102";
				var bankruptcyCourt =TestObjects.AnyBankruptcyCourt;
				Web.Tests.Subcutaneous.Wrappers.Subcutaneous
					.NewBankruptcy()
					.Set(x => x.CourtState.SelectedValue = GetStateDropDownListForCountryAngular.GetItem(bankruptcyCourt.State))
					.Set(x => x.CourtDistrict.SelectedValue = new DropDownListItemModel(bankruptcyCourt.District, bankruptcyCourt.District))
					.Set(x => x.CourtDivision.SelectedValue = new KeyValue(bankruptcyCourt.Division, bankruptcyCourt.Division))
					.Set(x =>
					{
						var signingAttorney =TestObjects.AnyBankruptcySigningAttorney;
						x.SigningAttorney.SelectedValue = GetActiveAndSelectedAttorneysDropDownList.GetItem(signingAttorney);
					})
					.Set(x => x.CaseNumber = bankruptcyNumber)
					.Save();

				var bankruptcyCase = Repository.GetAll<BankruptcyCase>().Single();

				Web.Tests.Subcutaneous.Wrappers.Subcutaneous
					.NewSuit()
					.Save()
                    .ReturnToCase()
					.AddBankruptcy(bankruptcyCase.Id);

				var @case = Repository.GetAll<Case>().Single();
				@case.Bankruptcies.Contains(bankruptcyCase).ShouldBeTrue();
			}
		}

		[TestFixture]
		public class Change_Cause_Number : SubcutaneousIntegrationTestWithRepositoryAndFileSystemResetBeforeEachTest
		{
			[Test][Retry(2)]
			public void When_the_Cause_Number_is_changed__should_update_the_Cause_Number_on_all_existing_Statistics_for_the_Case()
			{
				const int taxCalculationMonth = 5;
				const int taxCalculationYear = 2011;
				const int taxYear = 2009;
				var subjurisdiction =TestObjects.AnySubjurisdiction;


				var caseWrapper = Web.Tests.Subcutaneous.Wrappers.Subcutaneous
					.NewSuit()
					.Save()
					.ReturnToCase()
					.NewPlaintiff()
					.Set(x=>x.Name = subjurisdiction.Jurisdiction.PlaintiffLongName)
					.Save()
					.ReturnToCase()
					.NewTract()
					.Save()
					.NewPropertyAccount()
					.Save()
					.NewPropertyTaxRecord(subjurisdiction.Id, taxYear, 121.5m, DateTimeExtensions.GetDelinquencyDate(taxYear))
					.Update()
					.ReturnToCase()
					.NewDefendant()
					.Save()
					.ReturnToCase()
					.GotoGenerateDocuments()
					.SelectNewCase()
					.Select(DocumentType.Petition)
					.GotoGenerationDetails()
					.Set(x => x.TaxCalculationMonth = new DropDownListRequestModelHavingSelectedValueWithKey { SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth) })
					.Set(x => x.TaxCalculationYear = taxCalculationYear.ToString())
					.Generate();

			    Web.Tests.Subcutaneous.Wrappers.Subcutaneous.ProcessMessages(MessagePriority.GenerateDocumentInBackground, MessagePriority.SaveStatistic);


                var statistics = Repository.GetAll<Statistic>().ToList();
				statistics.Count.ShouldBeGreaterThan(0);
				statistics.All(x => x.CauseNumber is null).ShouldBeTrue();
				var court =TestObjects.AnyCourt;
				const string causeNumber = "abc123";
				caseWrapper
					.ReturnToCase()
					.Edit()
					.Set(x => x.CauseNumber = causeNumber)
					.Set(x => x.CourtNumber.SelectedValue = CourtNumbersDropDownList.GetItem(court))
					.Set(x => x.FileDate = new DateTime(2011, 8, 5))
					.Update();

				statistics = Repository.GetAll<Statistic>().ToList();
				var statisticCount = statistics.Count;
				statisticCount.ShouldBeGreaterThan(0);
				statistics.All(x => x.CauseNumber == causeNumber).ShouldBeTrue("cause number on existing statistics should have been updated");
			}

			[Test][Retry(2)]
			public void When_the_Cause_Number_is_changed_to_value_with_leading_whitespace__should_trim_the_whitespace()
			{
				var court =TestObjects.AnyCourt;

				Web.Tests.Subcutaneous.Wrappers.Subcutaneous
					.NewSuit()
					.Save()
					.Set(x => x.CauseNumber = " \t\n\rabc")
					.Set(x => x.CourtNumber.SelectedValue = CourtNumbersDropDownList.GetItem(court))
					.Set(x => x.FileDate = new DateTime(2011, 8, 5))
					.Update();

				var @case = Repository.GetAll<Case>().Single();
				@case.CauseNumber.ShouldBeEqualTo("abc");
			}

			[Test][Retry(2)]
			public void When_the_Cause_Number_is_changed_to_value_with_trailing_whitespace__should_trim_the_whitespace()
			{
				var court =TestObjects.AnyCourt;

				Web.Tests.Subcutaneous.Wrappers.Subcutaneous
					.NewSuit()
					.Save()
					.Set(x => x.CauseNumber = "abc \t\n\r")
					.Set(x => x.CourtNumber.SelectedValue = CourtNumbersDropDownList.GetItem(court))
					.Set(x => x.FileDate = new DateTime(2011, 8, 5))
					.Update();

				var @case = Repository.GetAll<Case>().Single();
				@case.CauseNumber.ShouldBeEqualTo("abc");
			}
		}

		[TestFixture]
		public class Change_Filing_county : SubcutaneousIntegrationTestBase
		{
			[Test][Retry(2)]
			public void Given_a_case_in_sale__should_not_be_able_to_change_filing_county()
			{
				WorkingSetListItemModel workingSetModel = null;
				var county =TestObjects.AnyCounty;
				var court =TestObjects.AnyCourt;

				var suit = Web.Tests.Subcutaneous.Wrappers.Subcutaneous
					.NewSuit()
					.Set(x => x.County.SelectedValue = GetCountiesDropDownList.GetItem(county))
					.Set(x => x.CourtNumber.SelectedValue = CourtNumbersDropDownList.GetItem(court))
					.Set(x => x.FileDate = new DateTime(2011, 11, 8))
					.Set(x => x.CauseNumber = "C1234")
					.Save()
					.ReturnToCase()
					.NewTract()
					.Save()
					.ReturnToCase();

				var caseWrapper = suit
					.NewSaleWorkingSet()
					.GetWorkingSetListItemModel(x => workingSetModel = x)
                    .Edit()
					.Set(x => x.JudgmentDate = new DateTime(2011, 11, 8))
					.Update()
					.ReturnToCase()
					.SetWorkingSetToAddCaseTo(workingSetModel.Id)
					.AddToWorkingSet();

				var newCounty =TestObjects.NewCounty;

				caseWrapper
                    .Edit()
					.Set(x => x.County.SelectedValue = GetCountiesDropDownList.GetItem(newCounty))
					.Update(string.Format(CountyCannotBeChangedWhenASuitCaseIsInSale.CountyCannotBeChangedWhenCaseIsInSaleMessage, $"{county.Name} 10/26/2011"), false);

				Web.Tests.Subcutaneous.Wrappers.Subcutaneous.Repository.GetAll<Case>().Count.ShouldBeEqualTo(1);
			}
		}


		[TestFixture]
		public class Remove_Bankruptcy_Number : SubcutaneousIntegrationTestBase
		{
			[Test][Retry(2)]
			public void Given_a_Case_with_a_bankruptcy_number_should_remove_the_Bankruptcy_Number_from_the_Case()
			{
				const string bankruptcyNumber = "089102";

				var bankruptcyCourt =TestObjects.AnyBankruptcyCourt;
				Web.Tests.Subcutaneous.Wrappers.Subcutaneous
					.NewBankruptcy()
					.Set(x => x.CourtState.SelectedValue = GetStateDropDownListForCountryAngular.GetItem(bankruptcyCourt.State))
					.Set(x => x.CourtDistrict.SelectedValue = new DropDownListItemModel(bankruptcyCourt.District, bankruptcyCourt.District))
					.Set(x => x.CourtDivision.SelectedValue = new KeyValue(bankruptcyCourt.Division, bankruptcyCourt.Division))
					.Set(x =>
					{
						var signingAttorney =TestObjects.AnyBankruptcySigningAttorney;
						x.SigningAttorney.SelectedValue = GetActiveAndSelectedAttorneysDropDownList.GetItem(signingAttorney);
					})
					.Set(x => x.CaseNumber = bankruptcyNumber)
					.Save();

				var bankruptcyCase = Repository.GetAll<BankruptcyCase>().Single();

				Web.Tests.Subcutaneous.Wrappers.Subcutaneous
					.NewSuit()
					.Save()
                    .ReturnToCase()
					.AddBankruptcy(bankruptcyCase.Id)
					.RemoveBankruptcy(bankruptcyCase.Id);

				var @case = Repository.GetAll<Case>().Single();
				@case.Bankruptcies.Count.ShouldBeEqualTo(0);
			}
		}

		[TestFixture]
		public class Remove_Judgment_date : SubcutaneousIntegrationTestWithRepositoryAndFileSystemResetBeforeEachTest
		{
			[Test][Retry(2)]
			public void Cannot_remove_judgment_date_if_the_case_is_on_sale()
			{
				WorkingSetListItemModel activeWorkingSet = null;
				SuitCaseTractModel3 tract = null;
				var county =TestObjects.AnyCounty;
				var court =TestObjects.AnyCourt;

				var suit = Web.Tests.Subcutaneous.Wrappers.Subcutaneous
					.NewSaleWorkingSet()
					.GetModel(m => activeWorkingSet = m)
					.NewSuit()
					.Set(x => x.County.SelectedValue = GetCountiesDropDownList.GetItem(county))
					.Set(x => x.CourtNumber.SelectedValue = CourtNumbersDropDownList.GetItem(court))
					.Set(x => x.FileDate = new DateTime(2011, 11, 8)).Set(x => x.CauseNumber = "C1234")
					.Save()
					.ReturnToCase()
					.NewTract()
					.Save()
					.GetModel(x => tract = x)
					.ReturnToCase();

				var caseWrapper = suit
                    .Edit()
					.Set(x => x.JudgmentDate = new DateTime(2011, 11, 8))
					.Update();

				caseWrapper
                    .ReturnToCase()
					.SetWorkingSetToAddCaseTo(activeWorkingSet.Id)
					.AddToWorkingSet()
					.GotoMyWorkingSets()
					.EditWorkingSet_ExpectSale(activeWorkingSet)
					.GoToAddTracts()
					.SelectTract(tract.Id)
					.AddTractsToSale();

				caseWrapper
					.Set(x => x.JudgmentDate = null);

				var searchName = IoCUtility.GetInstance<IMediator>().GetAllSales().First().SearchName;
				caseWrapper.Update(string.Format(JudgmentDateCannotBeRemovedIfSuitCaseIsInSaleValidator.JudgmentDateCannotBeRemovedIfCaseIsInSaleErrorMessage, searchName), false);
			}
		}

		[TestFixture]
		public class Set_Cause_Number : SubcutaneousIntegrationTestBase
		{
			[Test][Retry(2)]
			public void Given_a_Plaintiff_and_Tract_with_no_Tax_Records_should_save_the_Cause_Number()
			{
				var causeNumber = Guid.NewGuid().ToString();
				var court =TestObjects.AnyCourt;

				Web.Tests.Subcutaneous.Wrappers.Subcutaneous
					.NewSuit()
					.Save()
					.ReturnToCase()
					.NewPlaintiff()
					.Save()
					.ReturnToCase()
					.NewTract()
					.Save()
					.NewPropertyAccount()
					.Save()
					.ReturnToCase()
					.Edit()
					.Set(x => x.FileDate = new DateTime(2011, 6, 30))
					.Set(x => x.CauseNumber = causeNumber)
					.Set(x => x.CourtNumber.SelectedValue = CourtNumbersDropDownList.GetItem(court))
					.Update();

				var @case = Repository.GetAll<Case>().Single();
				@case.CauseNumber.ShouldBeEqualTo(causeNumber);
			}
		}

		[TestFixture]
		public class Set_Judgment_Date : SubcutaneousIntegrationTestWithRepositoryAndFileSystemResetBeforeEachTest
		{
			[Test][Retry(2)]
			public void Given_the_Judgment_Date_and_Date_Filed_and_Cause_Number_should_require_the_Court_Number_to_be_filled_in()
			{
				Web.Tests.Subcutaneous.Wrappers.Subcutaneous
					.NewSuit()
					.Save()
					.Set(x => x.JudgmentDate = new DateTime(2011, 7, 26))
					.Set(x => x.FileDate = new DateTime(2011, 6, 30))
					.Set(x => x.CauseNumber = Guid.NewGuid().ToString())
					.Update("When Date Filed is entered, Court Number cannot be blank\r\nWhen Cause Number is entered, Court Number cannot be blank", false);
			}

			[Test][Retry(2)]
			public void Given_the_Judgment_Date_and_Date_Filed_and_Court_Number_should_require_the_Cause_Number_to_be_filled_in()
			{
				var court =TestObjects.AnyCourt;
				Web.Tests.Subcutaneous.Wrappers.Subcutaneous
					.NewSuit()
					.Save()
					.Set(x => x.JudgmentDate = new DateTime(2011, 7, 26))
					.Set(x => x.FileDate = new DateTime(2011, 6, 30))
					.Set(x => x.CourtNumber.SelectedValue = CourtNumbersDropDownList.GetItem(court))
					.Update(SuitCaseFileDateValidator.MissingCauseNumberMessage, false);
			}

			[Test][Retry(2)]
			public void Given_the_Judgment_Date_and_Date_Filed_should_require_the_Cause_Number_and_Court_Number_to_be_filled_in()
			{
				Web.Tests.Subcutaneous.Wrappers.Subcutaneous
					.NewSuit()
					.Save()
					.Set(x => x.JudgmentDate = new DateTime(2011, 7, 26))
					.Set(x => x.FileDate = new DateTime(2011, 6, 30))
					.Update(SuitCaseFileDateValidator.MissingCauseNumberAndCourtNumberMessage, false);
			}

			[Test][Retry(2)]
			public void Given_the_Judgment_Date_and_required_fields_filled_in_and_Court_Costs_Judgment_document_was_generated()
			{
				const int taxYear = 2009;
				var court =TestObjects.AnyCourt;
				var subjurisdiction =TestObjects.AnySubjurisdiction;

				Web.Tests.Subcutaneous.Wrappers.Subcutaneous
					.NewSuit()
					.Save()
					.ReturnToCase()
					.NewPlaintiff()
					.Set(x=>x.Name = subjurisdiction.Jurisdiction.PlaintiffLongName)
					.Save()
					.ReturnToCase()
					.NewTract()
					.Save()
					.NewPropertyAccount()
					.Save()
					.NewPropertyTaxRecord(subjurisdiction.Id, taxYear, 121.5m, DateTimeExtensions.GetDelinquencyDate(taxYear))
					.Update()
					.ReturnToCase()
					.NewDefendant()
					.Save()
					.ReturnToCase()
					.Edit()
					.Set(x => x.FileDate = new DateTime(2011, 6, 30))
					.Set(x => x.CauseNumber = Guid.NewGuid().ToString())
					.Set(x => x.CourtNumber.SelectedValue = CourtNumbersDropDownList.GetItem(court))
					.Update()
					.Set(x => x.JudgmentType.SelectedValue = GetJudgmentTypesDropDownList.GetItem(JudgmentType.CourtCostsJudgment))
					.Set(x => x.JudgmentDate = new DateTime(2011, 7, 26))
					.Update()
                    .ReturnToCase()
                    .GotoGenerateDocuments()
                    .SelectJudgment()
                    .Select(DocumentType.Judgment)
                    .GotoGenerationDetails()
                    .Generate();

				var @case = Web.Tests.Subcutaneous.Wrappers.Subcutaneous.Repository.GetAll<Case>().Single();
                @case.CaseHistory.ShouldOnlyContain(
                    SuitCaseEventType.CaseCreated,
                    SuitCaseEventType.TractAddedToCase,
                    SuitCaseEventType.TractPropertyAccountAddedToCase,
                    SuitCaseEventType.DocumentCreated,
                    SuitCaseEventType.SuitFiled,
                    SuitCaseEventType.CauseNumberAdded,
                    SuitCaseEventType.CourtCostsJudgmentTaken
                );
            }

			[Test][Retry(2)]
			public void Given_the_Judgment_Date_and_required_fields_filled_in_and_Judgment_document_was_generated()
			{
				const int taxYear = 2009;
				var court =TestObjects.AnyCourt;
				var subjurisdiction =TestObjects.AnySubjurisdiction;

				Web.Tests.Subcutaneous.Wrappers.Subcutaneous
					.NewSuit()
					.Save()
					.ReturnToCase()
					.NewPlaintiff()
					.Set(x => x.Name = subjurisdiction.Jurisdiction.PlaintiffLongName)
					.Save()
					.ReturnToCase()
					.NewTract()
					.Save()
					.NewPropertyAccount()
					.Save()
					.NewPropertyTaxRecord(subjurisdiction.Id, taxYear, 121.5m, DateTimeExtensions.GetDelinquencyDate(taxYear))
					.Update()
					.ReturnToCase()
					.NewDefendant()
					.Save()
					.ReturnToCase()
                    .Edit()
                    .Set(x => x.FileDate = new DateTime(2011, 6, 30))
                    .Set(x => x.CauseNumber = Guid.NewGuid().ToString())
					.Set(x => x.CourtNumber.SelectedValue = CourtNumbersDropDownList.GetItem(court))
                    .Update()
                    .Set(x => x.JudgmentType.SelectedValue = GetJudgmentTypesDropDownList.GetItem(JudgmentType.Judgment))
                    .Set(x => x.JudgmentDate = new DateTime(2011, 7, 26))
                    .Update()
                    .ReturnToCase()
					.GotoGenerateDocuments()
					.SelectJudgment()
					.Select(DocumentType.Judgment)
					.GotoGenerationDetails()
					.Generate();

				var @case = Web.Tests.Subcutaneous.Wrappers.Subcutaneous.Repository.GetAll<Case>().Single();
                @case.CaseHistory.ShouldOnlyContain(
                    SuitCaseEventType.CaseCreated,
                    SuitCaseEventType.TractAddedToCase,
                    SuitCaseEventType.TractPropertyAccountAddedToCase,
                    SuitCaseEventType.DocumentCreated,
                    SuitCaseEventType.SuitFiled,
                    SuitCaseEventType.JudgmentTaken,
                    SuitCaseEventType.CauseNumberAdded
                    );
			}

			[Test][Retry(2)]
			public void Given_the_Judgment_Date_and_required_fields_filled_in_and_Take_Nothing_Judgment_document_was_generated()
			{
				const int taxYear = 2009;
				var court =TestObjects.AnyCourt;
				var subjurisdiction =TestObjects.AnySubjurisdiction;

				Web.Tests.Subcutaneous.Wrappers.Subcutaneous
					.NewSuit()
					.Save()
					.ReturnToCase()
					.NewPlaintiff()
					.Set(x => x.Name = subjurisdiction.Jurisdiction.PlaintiffLongName)
					.Save()
					.ReturnToCase()
					.NewTract()
					.Save()
					.NewPropertyAccount()
					.Save()
					.NewPropertyTaxRecord(subjurisdiction.Id, taxYear, 121.5m, DateTimeExtensions.GetDelinquencyDate(taxYear))
					.Update()
					.ReturnToCase()
					.NewDefendant()
					.Save()
					.ReturnToCase()
                    .Edit()
                    .Set(x => x.FileDate = new DateTime(2011, 6, 30))
                    .Set(x => x.CauseNumber = Guid.NewGuid().ToString())
					.Set(x => x.CourtNumber.SelectedValue = CourtNumbersDropDownList.GetItem(court))
					.Update()
                    .Set(x => x.JudgmentType.SelectedValue = GetJudgmentTypesDropDownList.GetItem(JudgmentType.TakeNothingJudgment))
                    .Set(x => x.JudgmentDate = new DateTime(2011, 7, 26))
                    .Update()
                    .ReturnToCase()
					.GotoGenerateDocuments()
					.SelectJudgment()
					.Select(DocumentType.TakeNothingJudgment)
					.GotoGenerationDetails()
					.Generate();

				var @case = Web.Tests.Subcutaneous.Wrappers.Subcutaneous.Repository.GetAll<Case>().Single();
                @case.CaseHistory.ShouldOnlyContain(
                    SuitCaseEventType.CaseCreated,
                    SuitCaseEventType.TractAddedToCase,
                    SuitCaseEventType.TractPropertyAccountAddedToCase,
                    SuitCaseEventType.DocumentCreated,
                    SuitCaseEventType.SuitFiled,
                    SuitCaseEventType.TakeNothingJudgmentTaken,
                    SuitCaseEventType.CauseNumberAdded
                );
			}

			[Test][Retry(2)]
			public void Given_the_Judgment_Date_and_required_fields_filled_in_and_no_documents_generated()
			{
				var court =TestObjects.AnyCourt;

				Web.Tests.Subcutaneous.Wrappers.Subcutaneous
					.NewSuit()
					.Save()
					.Set(x => x.FileDate = new DateTime(2011, 6, 30))
					.Set(x => x.CauseNumber = Guid.NewGuid().ToString())
					.Set(x => x.CourtNumber.SelectedValue = CourtNumbersDropDownList.GetItem(court))
					.Update()
					.Set(x => x.JudgmentDate = new DateTime(2011, 7, 26))
					.Update();

				var @case = Web.Tests.Subcutaneous.Wrappers.Subcutaneous.Repository.GetAll<Case>().Single();
                @case.CaseHistory.ShouldOnlyContain(
                    SuitCaseEventType.CaseCreated,
                    SuitCaseEventType.SuitFiled,
                    SuitCaseEventType.JudgmentTaken,
                    SuitCaseEventType.CauseNumberAdded
                );
			}

			[Test][Retry(2)]
			public void Given_the_Judgment_Date_should_require_the_Date_Filed_to_be_filled_in()
			{
				Web.Tests.Subcutaneous.Wrappers.Subcutaneous
					.NewSuit()
					.Save()
					.Set(x => x.JudgmentDate = new DateTime(2011, 7, 26))
					.Update(SuitCaseJudgmentDateValidator.MissingDateFiledMessage, false);
			}

			[TestFixture]
			public class Generate_documents_without_filing_county : SubcutaneousIntegrationTestWithRepositoryAndFileSystemResetBeforeEachTest
			{
				[Test][Retry(2)]
				public void Given_case_without_filing_county()
				{
					Web.Tests.Subcutaneous.Wrappers.Subcutaneous
						.NewSuit()
                        .Set(x=>x.County.SelectedValue = null)
						.Save()
						.ReturnToCase()
						.NewPlaintiffWithoutCounty()
						.Save()
						.ReturnToCase()
						.NewTract()
						.Save()
						.NewPropertyAccount()
						.Save()
						.ReturnToCase()
						.NewDefendant()
						.Save()
						.ReturnToCase()
						.GotoGenerateDocuments("Case doesn't have filing county. Update filing county before you continue.", false);
				}
			}
		}
	}
}