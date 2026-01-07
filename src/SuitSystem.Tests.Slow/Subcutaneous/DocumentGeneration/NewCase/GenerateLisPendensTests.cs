using System;
using System.Collections.Generic;

using FluentAssert;

using NUnit.Framework;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.Converters.DropDownLists;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Core.Web.TemplateGeneration.TemplateGenerationSteps;
using SuitSystem.Core.Xpertdoc.TemplateData;
using SuitSystem.Core.Xpertdoc.TemplateSteps;
using SuitSystem.Web.Controllers.Actions.Suit;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Processes;

namespace SuitSystem.Tests.Slow.Subcutaneous.DocumentGeneration.NewCase
{
	[TestFixture]
	public class GenerateLisPendensTests : SubcutaneousIntegrationTestWithRepositoryAndFileSystemResetBeforeEachTest
	{
		[Test][Retry(2)]
		public void Can_generate_if_there_are_active_defendants_and_active_tracts_and_plaintiffs_and_tracts_are_selected()
		{
			const int taxCalculationMonth = 5;
			const int taxCalculationYear = 2011;
			const int taxYear = 2009;

			Web.Tests.Subcutaneous.Wrappers.Subcutaneous.SetCurrentDateTime(new DateTime(2011, 5, 1));
			var subjurisdiction =TestObjects.AnySubjurisdiction;

			SuitCaseTractModel3 tractModel = null;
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
				.GetModel(m => tractModel = m)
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
				.Select(DocumentType.LisPendens)
				.GotoGenerationDetails()
				.Set(x => x.TaxCalculationMonth = new DropDownListRequestModelHavingSelectedValueWithKey{SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth)})
				.Set(x => x.TaxCalculationYear = taxCalculationYear.ToString())
				.Set(x => x.TractsForLisPendens.Add(new KeyValue(tractModel.Id, tractModel.AccountNumber)))
				.Set(x => x.SignYear = 2011.ToString())
				.Set(x => x.IssueYear = 2011.ToString())
				.Set(x => x.ReturnYear = 2011.ToString())
				.Generate();

			VerifyCreatedMessages();
		}

		[Test][Retry(2)]
		public void Can_not_generate_if_no_and_tracts_are_selected()
		{
			Exception expectedException = null;
			try
			{
				const int taxCalculationMonth = 5;
				const int taxCalculationYear = 2011;
				const int taxYear = 2009;

				Web.Tests.Subcutaneous.Wrappers.Subcutaneous
					.NewSuit()
					.Set(x => x.ControlNumber = "MONDAY")
					.Save()
					.ReturnToCase()
					.NewPlaintiff()
					.Save()
					.ReturnToCase()
					.NewTract()
					.Save()
					.NewPropertyAccount()
					.Save()
					.NewPropertyTaxRecord(TestObjects.AnySubjurisdiction.Id, taxYear, 121.5m, DateTimeExtensions.GetDelinquencyDate(taxYear))
					.Update()
					.ReturnToCase()
					.NewDefendant()
					.Save()
					.ReturnToCase()
					.GotoGenerateDocuments()
					.SelectNewCase()
					.Select(DocumentType.LisPendens)
					.GotoGenerationDetails()
					.Set(x => x.TaxCalculationMonth = new DropDownListRequestModelHavingSelectedValueWithKey { SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth) })
					.Set(x => x.TaxCalculationYear = taxCalculationYear.ToString())
					.Set(x => x.TractsForLisPendens.ForEach(y => y.Selected = false))
					.Generate();
			}
			catch (Exception exception)
			{
				expectedException = exception;
			}

            Assert.That(expectedException?.Message, Is.EqualTo("expected message type Success but was Failure with message: Failure: " + VerifyThatTractsWereSelected.Message));
		}

		[Test][Retry(2)]
		public void Can_not_generate_if_the_case_has_been_dismissed()
		{
			const int taxYear = 2009;

			Web.Tests.Subcutaneous.Wrappers.Subcutaneous
				.NewSuit()
				.Set(x => x.ControlNumber = "MONDAY")
				.Save()
				.ReturnToCase()
				.NewPlaintiff()
				.Save()
				.ReturnToCase()
				.NewTract()
				.Save()
				.NewPropertyAccount()
				.Save()
				.NewPropertyTaxRecord(TestObjects.AnySubjurisdiction.Id, taxYear, 121.5m, DateTimeExtensions.GetDelinquencyDate(taxYear))
				.Update()
				.ReturnToCase()
				.NewDefendant()
				.Save()
				.ReturnToCase()
				.GotoGenerateDocuments()
				.SelectDismissalsAndReleases()
				.Select(DocumentType.Nonsuit)
				.GotoGenerationDetails()
				.Generate()
				.ReturnToCase()
				.GotoGenerateDocuments(VerifyThatCaseIsActiveOrDocumentTypeIsReleaseOfLisPendens.Message, false);
		}

		[Test][Retry(2)]
		public void Can_not_generate_if_there_are_defendants_but_none_are_active()
		{
			Exception expectedException = null;
			try
			{
				const int taxCalculationMonth = 5;
				const int taxCalculationYear = 2011;
				var court =TestObjects.AnyCourt;
				SuitCaseTractModel3 tractModel = null;
				Web.Tests.Subcutaneous.Wrappers.Subcutaneous
					.NewSuit()
					.Set(x => x.ControlNumber = "MONDAY")
					.Set(x => x.FileDate = new DateTime(2011, 8, 3))
					.Set(x => x.CauseNumber = "avad")
					.Set(x => x.CourtNumber.SelectedValue = CourtNumbersDropDownList.GetItem(court))
					.Save()
					.ReturnToCase()
					.NewPlaintiff()
					.Save()
					.ReturnToCase()
					.NewTract()
					.Save()
					.GetModel(m => tractModel = m)
					.ReturnToCase()
					.NewDefendant()
					.Save()
					.Dismiss()
					.ReturnToCase()
					.GotoGenerateDocuments()
					.SelectNewCase()
					.Select(DocumentType.LisPendens)
					.GotoGenerationDetails()
					.Set(x => x.TaxCalculationMonth = new DropDownListRequestModelHavingSelectedValueWithKey { SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth) })
					.Set(x => x.TaxCalculationYear = taxCalculationYear.ToString())
					.Set(x => x.TractsForLisPendens.Add(new KeyValue(tractModel.Id, tractModel.AccountNumber)))
					.Generate();
			}
			catch (Exception exception)
			{
				expectedException = exception;
			}

            Assert.That(expectedException?.Message, Is.EqualTo("expected message type Success but was Failure with message: Failure: " + VerifyThatCaseHasActiveDefendants.Message));
		}

		[Test][Retry(2)]
		public void Can_generate_if_there_are_plaintiffs()
		{
			Exception actualException = null;
			try
			{
				const int taxCalculationMonth = 5;
				const int taxCalculationYear = 2011;
				const int taxYear = 2009;
				var county =TestObjects.AnyCounty;

				SuitCaseTractModel3 tractModel = null;
				Web.Tests.Subcutaneous.Wrappers.Subcutaneous
					.NewSuit()
					.Set(x => x.ControlNumber = "MONDAY")
					.Set(x => x.County.SelectedValue = GetCountiesDropDownList.GetItem(county))
					.Save()
					.ReturnToCase()
					.NewTract()
					.Save()
					.GetModel(m => tractModel = m)
					.NewPropertyAccount()
					.Save()
					.NewPropertyTaxRecord(TestObjects.AnySubjurisdiction.Id, taxYear, 121.5m, DateTimeExtensions.GetDelinquencyDate(taxYear))
					.Update()
					.ReturnToCase()
					.NewDefendant()
					.Save()
					.ReturnToCase()
					.GotoGenerateDocuments()
					.SelectNewCase()
					.Select(DocumentType.LisPendens)
					.GotoGenerationDetails()
					.Set(x => x.TaxCalculationMonth = new DropDownListRequestModelHavingSelectedValueWithKey { SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth) })
					.Set(x => x.TaxCalculationYear = taxCalculationYear.ToString())
					.Set(x => x.TractsForLisPendens.Add(new KeyValue(tractModel.Id, tractModel.AccountNumber)))
					.Generate();
			}
			catch (Exception exception)
			{
                actualException = exception;
			}

			actualException?.Message.ShouldBeNull();
		}

		[Test][Retry(2)]
		public void Can_not_generate_if_there_are_tracts_but_none_are_active()
		{
			Exception expectedException = null;
			try
			{
				const int taxCalculationMonth = 5;
				const int taxCalculationYear = 2011;
				var court =TestObjects.AnyCourt;
				SuitCaseTractModel3 tractModel = null;
				Web.Tests.Subcutaneous.Wrappers.Subcutaneous
					.NewSuit()
					.Set(x => x.ControlNumber = "MONDAY")
					.Set(x => x.FileDate = new DateTime(2011, 8, 3))
					.Set(x => x.CauseNumber = "avad")
					.Set(x => x.CourtNumber.SelectedValue = CourtNumbersDropDownList.GetItem(court))
					.Save()
					.ReturnToCase()
					.NewPlaintiff()
					.Save()
					.ReturnToCase()
					.NewTract()
					.Save()
					.GetModel(m => tractModel = m)
					.Dismiss()
					.NewDefendant()
					.Save()
					.ReturnToCase()
					.GotoGenerateDocumentsButIgnoreInformationalMessage()
					.SelectNewCase()
					.Select(DocumentType.LisPendens)
					.GotoGenerationDetails()
					.Set(x => x.TaxCalculationMonth = new DropDownListRequestModelHavingSelectedValueWithKey { SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth) })
					.Set(x => x.TaxCalculationYear = taxCalculationYear.ToString())
					.Set(x => x.TractsForLisPendens.Add(new KeyValue(tractModel.Id, tractModel.AccountNumber)))
					.Generate();
			}
			catch (Exception exception)
			{
				expectedException = exception;
			}

            Assert.That(expectedException?.Message, Is.EqualTo("expected message type Success but was Failure with message: Failure: " + VerifyThatCaseHasActiveTracts.Message));
		}

		private static void VerifyCreatedMessages()
		{
			ITestFileSystemExtensions.VerifyDataMessageContent<NewCaseTemplateData>("Subcutaneous/DocumentGeneration/TestData/lis_pendens.json");
		}
	}
}