using System;
using System.Linq;

using FluentAssert;

using MvbaCore.Services;

using NUnit.Framework;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Core.Web.TemplateGeneration.TemplateGenerationSteps;
using SuitSystem.Core.Xpertdoc.TemplateSteps;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Processes;

namespace SuitSystem.Tests.Slow.Subcutaneous.DocumentGeneration.NewCase
{
	[TestFixture]
	public class GenerateCitationByPublicationTests : SubcutaneousIntegrationTestWithRepositoryAndFileSystemResetBeforeEachTest
	{
		[Test][Retry(2)]
		public void Can_generate_if_there_are_active_defendants_cited_by_Publication_and_plaintiffs_and_defendants_are_selected()
		{
			Web.Tests.Subcutaneous.Wrappers.Subcutaneous.SetCurrentDateTime(new DateTime(2012, 1, 2));
			const int taxCalculationMonth = 5;
			const int taxCalculationYear = 2011;
			const int taxYear = 2009;
			var subjurisdiction =TestObjects.AnySubjurisdiction;

			DefendantAngularModel defendant = null;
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
				.Set(x => x.Capacity = new SemanticDropDownListModel
                {
					SelectedValue = GetCapacitiesDropDownList.GetItem(Capacity.Lienholder)
				})
				.Set(x => x.ServiceType = new SemanticDropDownListModel
				{
					SelectedValue = GetServiceTypesDropDownList.GetItem(ServiceType.CitationByPublication)
				})
				.Save()
				.GetModel(m => defendant = m)
				.ReturnToCase()
				.GotoGenerateDocuments()
				.SelectNewCase()
				.Select(DocumentType.CitationByPublication)
				.GotoGenerationDetails()
				.Set(x => x.TaxCalculationMonth = new DropDownListRequestModelHavingSelectedValueWithKey { SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth) })
				.Set(x => x.TaxCalculationYear = taxCalculationYear.ToString())
				.Set(x => x.SignYear = 2011.ToString())
				.Set(x => x.IssueYear = 2011.ToString())
				.Set(x => x.ReturnYear = 2011.ToString())
				.Set(x => x.CitationsByPublicationFor.Add(new KeyValue(defendant.Id, defendant.Name)))
				.Generate();

            VerifyCreatedCitationRecord();
			VerifyCreatedMessages();
		}

		[Test][Retry(2)]
		public void Can_not_generate_if_no_defendants_are_selected()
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
					.Set(x => x.Capacity = new SemanticDropDownListModel
                    {
						SelectedValue = GetCapacitiesDropDownList.GetItem(Capacity.Lienholder)
					})
					.Set(x => x.ServiceType = new SemanticDropDownListModel
					{
						SelectedValue = GetServiceTypesDropDownList.GetItem(ServiceType.CitationByPublication)
					})
					.Save()
					.ReturnToCase()
					.GotoGenerateDocuments()
					.SelectNewCase()
					.Select(DocumentType.CitationByPublication)
					.GotoGenerationDetails()
					.Set(x => x.CitationsByPublicationFor.Clear())
					.Set(x => x.TaxCalculationMonth = new DropDownListRequestModelHavingSelectedValueWithKey { SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth) })
					.Set(x => x.TaxCalculationYear = taxCalculationYear.ToString())
					.Generate();
			}
			catch (Exception exception)
			{
				expectedException = exception;
			}

            Assert.That(expectedException?.Message, Is.EqualTo("expected message type Success but was Failure with message: Failure: " + VerifyThatDefendantsWereSelectedWithWarning.Message));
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
				.Set(x => x.Capacity = new SemanticDropDownListModel
                {
					SelectedValue = GetCapacitiesDropDownList.GetItem(Capacity.Lienholder)
				})
				.Set(x => x.ServiceType = new SemanticDropDownListModel
				{
					SelectedValue = GetServiceTypesDropDownList.GetItem(ServiceType.CitationByPublication)
				})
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
		public void Can_generate_if_there_are_active_defendants_cited_by_Publication_and_plaintiffs()
		{
			Exception actualException = null;
			try
			{
				const int taxCalculationMonth = 5;
				const int taxCalculationYear = 2011;
				const int taxYear = 2009;
				var county =TestObjects.AnyCounty;

				Web.Tests.Subcutaneous.Wrappers.Subcutaneous
					.NewSuit()
					.Set(x => x.ControlNumber = "MONDAY")
					.Set(x => x.County.SelectedValue = GetCountiesDropDownList.GetItem(county))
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
					.Set(x => x.Capacity = new SemanticDropDownListModel
                    {
						SelectedValue = GetCapacitiesDropDownList.GetItem(Capacity.Lienholder)
					})
					.Set(x => x.ServiceType = new SemanticDropDownListModel
					{
						SelectedValue = GetServiceTypesDropDownList.GetItem(ServiceType.CitationByPublication)
					})
					.Save()
					.ReturnToCase()
					.GotoGenerateDocuments()
					.SelectNewCase()
					.Select(DocumentType.CitationByPublication)
					.GotoGenerationDetails()
					.Set(x => x.TaxCalculationMonth = new DropDownListRequestModelHavingSelectedValueWithKey { SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth) })
					.Set(x => x.TaxCalculationYear = taxCalculationYear.ToString())
					.Generate();
			}
			catch (Exception exception)
			{
                actualException = exception;
			}

			actualException?.Message.ShouldBeNull();
		}

		[Test][Retry(2)]
		public void Can_not_generate_if_there_are_defendants_but_none_are_active()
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
					.Dismiss()
					.ReturnToCase()
					.GotoGenerateDocuments()
					.SelectNewCase()
					.Select(DocumentType.CitationByPublication)
					.GotoGenerationDetails()
					.Set(x => x.TaxCalculationMonth = new DropDownListRequestModelHavingSelectedValueWithKey { SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth) })
					.Set(x => x.TaxCalculationYear = taxCalculationYear.ToString())
					.Generate();
			}
			catch (Exception exception)
			{
				expectedException = exception;
			}

            Assert.That(expectedException?.Message, Is.EqualTo("expected message type Success but was Failure with message: Failure: " + VerifyThatCaseHasActiveDefendants.Message));
		}

		[Test][Retry(2)]
		public void Can_not_generate_if_there_are_defendants_cited_by_Publication_but_none_are_active_and_plaintiffs()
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
					.Set(x => x.Capacity = new SemanticDropDownListModel
                    {
						SelectedValue = GetCapacitiesDropDownList.GetItem(Capacity.Lienholder)
					})
					.Set(x => x.ServiceType = new SemanticDropDownListModel
					{
						SelectedValue = GetServiceTypesDropDownList.GetItem(ServiceType.CitationByPublication)
					})
					.Save()
					.Dismiss()
					.ReturnToCase()
					.GotoGenerateDocuments()
					.SelectNewCase()
					.Select(DocumentType.CitationByPublication)
					.GotoGenerationDetails()
					.Set(x => x.TaxCalculationMonth = new DropDownListRequestModelHavingSelectedValueWithKey { SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth) })
					.Set(x => x.TaxCalculationYear = taxCalculationYear.ToString())
					.Generate();
			}
			catch (Exception exception)
			{
				expectedException = exception;
			}

            Assert.That(expectedException?.Message, Is.EqualTo("expected message type Success but was Failure with message: Failure: " + VerifyThatCaseHasActiveDefendants.Message));
		}

		[Test][Retry(2)]
		public void Can_not_generate_if_there_are_no_defendants()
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
					.GotoGenerateDocuments()
					.SelectNewCase()
					.Select(DocumentType.CitationByPublication)
					.GotoGenerationDetails()
					.Set(x => x.TaxCalculationMonth = new DropDownListRequestModelHavingSelectedValueWithKey { SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth) })
					.Set(x => x.TaxCalculationYear = taxCalculationYear.ToString())
					.Generate();
			}
			catch (Exception exception)
			{
				expectedException = exception;
			}

            Assert.That(expectedException?.Message, Is.EqualTo("expected message type Success but was Failure with message: Failure: " + VerifyThatCaseHasActiveDefendants.Message));
		}

		private static void VerifyCreatedCitationRecord()
		{
			var citations = Web.Tests.Subcutaneous.Wrappers.Subcutaneous.Repository.GetAll<Citation>().ToList();
			citations.Count.ShouldBeEqualTo(1);
			var citation = citations.First();
			citation.HasBeenIssuedCitation.ShouldBeTrue();
			citation.HasBeenServed.ShouldBeFalse();
			citation.CitationDate.ShouldNotBeNull();
// ReSharper disable once PossibleInvalidOperationException
			citation.CitationDate.Value.Date.ShouldBeEqualTo(IoCUtility.GetInstance<ISystemService>().CurrentDateTime);
		}

		private static void VerifyCreatedMessages()
		{
			ITestFileSystemExtensions.VerifyDataMessageContentWhereMultipleMessagesExist("Subcutaneous/DocumentGeneration/TestData/citation_by_publication.json", DocumentType.CitationByPublicationWithoutAffidavit);
            ITestFileSystemExtensions.VerifyDataMessageContentWhereMultipleMessagesExist("Subcutaneous/DocumentGeneration/TestData/citation_by_publication_affidavit.json", DocumentType.CitationByPublicationAffidavit);
		}
	}
}