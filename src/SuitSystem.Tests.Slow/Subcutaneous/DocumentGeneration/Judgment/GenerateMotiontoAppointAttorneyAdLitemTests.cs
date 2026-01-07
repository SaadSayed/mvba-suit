using System;
using System.Linq;

using FluentAssert;

using NUnit.Framework;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Core.Web.TemplateGeneration.TemplateGenerationSteps;
using SuitSystem.Core.Xpertdoc.TemplateData;
using SuitSystem.Core.Xpertdoc.TemplateSteps;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Processes;

namespace SuitSystem.Tests.Slow.Subcutaneous.DocumentGeneration.Judgment
{
    [TestFixture]
	public class GenerateMotionToAppointAttorneyAdLitemTests : SubcutaneousIntegrationTestWithRepositoryAndFileSystemResetBeforeEachTest
    {
        [Test][Retry(2)]
        public void Can_generate_if_there_are_active_defendants_cited_by_posting_and_plaintiffs()
        {
            const int taxCalculationMonth = 5;
            const int taxCalculationYear = 2011;
            const int taxYear = 2009;

            Web.Tests.Subcutaneous.Wrappers.Subcutaneous.SetCurrentDateTime(new DateTime(taxCalculationYear, taxCalculationMonth, 1));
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
				.Set(x => x.Capacity = new SemanticDropDownListModel
	            {
		            SelectedValue = GetCapacitiesDropDownList.GetItem(Capacity.Lienholder)
                })
				.Set(x => x.ServiceType = new SemanticDropDownListModel
	            {
		            SelectedValue = GetServiceTypesDropDownList.GetItem(ServiceType.CitationByPosting)
	            })
                .Save()
                .ReturnToCase()
                .GotoGenerateDocuments()
                .SelectJudgment()
                .Select(DocumentType.MotionAppointingAttorneyAdLitem)
                .GotoGenerationDetails()
                .Set(x => x.SignYear = 2011)
                .Generate();

            var cases = Web.Tests.Subcutaneous.Wrappers.Subcutaneous.Repository.GetAll<Case>().ToList();
            cases.Count.ShouldBeEqualTo(1);

            VerifyCreatedMessages_for_ByPosting();
        }

        [Test][Retry(2)]
        public void Can_generate_if_there_are_active_defendants_cited_by_publication_and_plaintiffs()
        {
            const int taxCalculationMonth = 5;
            const int taxCalculationYear = 2011;
            const int taxYear = 2009;

            Web.Tests.Subcutaneous.Wrappers.Subcutaneous.SetCurrentDateTime(new DateTime(taxCalculationYear, taxCalculationMonth, 1));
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
                .SelectJudgment()
                .Select(DocumentType.MotionAppointingAttorneyAdLitem)
                .GotoGenerationDetails()
                .Set(x => x.SignYear = 2011)
                .Generate();

            var cases = Web.Tests.Subcutaneous.Wrappers.Subcutaneous.Repository.GetAll<Case>().ToList();
            cases.Count.ShouldBeEqualTo(1);

            VerifyCreatedMessages_for_ByPublication();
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
				    SelectedValue = GetServiceTypesDropDownList.GetItem(ServiceType.CitationByPosting)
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
        public void Can_not_generate_if_the_only_defendants_cited_by_posting_or_publication_have_been_dismissed()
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
			        .NewDefendant()
			        .Set(x => x.Capacity = new SemanticDropDownListModel
			        {
				        SelectedValue = GetCapacitiesDropDownList.GetItem(Capacity.Lienholder)
                    })
			        .Set(x => x.ServiceType = new SemanticDropDownListModel
			        {
				        SelectedValue = GetServiceTypesDropDownList.GetItem(ServiceType.CitationByPosting)
			        })
			        .Save()
			        .Dismiss()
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
			        .SelectJudgment()
			        .Select(DocumentType.MotionAppointingAttorneyAdLitem)
			        .GotoGenerationDetails()
			        .Generate(VerifyThatCaseHasActiveDefendantsCitedByPostingOrPublication.Message, expectedStatusCode:400); // warning: "No active Defendants cited by Posting or Publication."
        }

        [Test][Retry(2)]
        public void Can_not_generate_if_there_are_active_defendants_but_none_are_cited_by_posting_or_publication()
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
			        .SelectJudgment()
			        .Select(DocumentType.MotionAppointingAttorneyAdLitem)
			        .GotoGenerationDetails()
			        .Generate(VerifyThatCaseHasActiveDefendantsCitedByPostingOrPublication.Message, expectedStatusCode:400); // warning: "No active Defendants cited by Posting or Publication."
        }

        [Test][Retry(2)]
        public void Can_not_generate_if_there_are_defendants_but_none_are_active()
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
			        .Dismiss()
			        .ReturnToCase()
			        .GotoGenerateDocuments()
			        .SelectJudgment()
			        .Select(DocumentType.MotionAppointingAttorneyAdLitem)
			        .GotoGenerationDetails()
			        .Generate(VerifyThatCaseHasActiveDefendants.Message, false);
        }

        [Test][Retry(2)]
        public void Can_not_generate_if_there_are_no_defendants()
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
			        .GotoGenerateDocuments()
			        .SelectJudgment()
			        .Select(DocumentType.MotionAppointingAttorneyAdLitem)
			        .GotoGenerationDetails()
			        .Generate(VerifyThatCaseHasActiveDefendants.Message, false);
        }

        [Test][Retry(2)]
        public void Can_generate_if_there_are_no_defendants_with_personal_liability()
        {
	        Exception actualException = null;
	        try
	        {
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
			        .SelectJudgment()
			        .Select(DocumentType.MotionAppointingAttorneyAdLitem)
			        .GotoGenerationDetails()
			        .Generate();
	        }
	        catch (Exception exception)
	        {
                actualException = exception;
	        }

	        actualException?.Message.ShouldBeNull();
        }

        private static void VerifyCreatedMessages_for_ByPosting()
        {
			ITestFileSystemExtensions.VerifyDataMessageContent<JudgmentTemplateData>("Subcutaneous/DocumentGeneration/TestData/motion_to_appoint_attorney_ad_litem_for_by_posting.json");
        }

        private static void VerifyCreatedMessages_for_ByPublication()
        {
			ITestFileSystemExtensions.VerifyDataMessageContent<JudgmentTemplateData>("Subcutaneous/DocumentGeneration/TestData/motion_to_appoint_attorney_ad_litem_for_by_publication.json");
        }
    }
}