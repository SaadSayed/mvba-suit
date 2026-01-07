using System.Collections.Generic;
using System.Linq;

using FluentAssert;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;

namespace SuitSystem.Tests.Core.Domain.NamedConstants
{
	[UsedImplicitly]
	public class DocumentTypeTests
	{
		[TestFixture]
		public class Verify_ShowPartiesInSignatureBlock_Setting
		{
			private static void Check(DocumentType documentType, bool expectedTrue, SignatureRepresentationCategoryForMvbaAttorneys expected)
			{
				if (expectedTrue)
				{
					documentType.ShowPartiesInSignatureBlock.ShouldBeTrue();
				}
				else
				{
					documentType.ShowPartiesInSignatureBlock.ShouldBeFalse();
				}
				documentType.SignatureRepresentationCategoryForMvbaAttorneys.ShouldBeEqualTo(expected);
			}

			[Test][Retry(2)]
			public void AbstractOfJudgment()
			{
				Check(DocumentType.AbstractOfJudgment, true, SignatureRepresentationCategoryForMvbaAttorneys.All);
			}
			[Test][Retry(2)]
			public void AdLitemReport()
			{
				Check(DocumentType.AdLitemReport, false, SignatureRepresentationCategoryForMvbaAttorneys.All);
			}
			[Test][Retry(2)]
			public void AdLitemAnswer()
			{
				Check(DocumentType.AdLitemAnswer, false, SignatureRepresentationCategoryForMvbaAttorneys.All);
			}
			[Test][Retry(2)]
			public void BidderAcknowledgement()
			{
				Check(DocumentType.BidderAcknowledgement, false, SignatureRepresentationCategoryForMvbaAttorneys.AllMultiCase);
			}
			[Test][Retry(2)]
			public void BidSheet()
			{
				Check(DocumentType.BidSheet, false, SignatureRepresentationCategoryForMvbaAttorneys.AllMultiCase);
			}
			[Test][Retry(2)]
			public void CauseList()
			{
				Check(DocumentType.CauseList, false, SignatureRepresentationCategoryForMvbaAttorneys.AllMultiCase);
			}
			[Test][Retry(2)]
			public void CertificateOfLastKnownAddress()
			{
				Check(DocumentType.CertificateOfLastKnownAddress, true, SignatureRepresentationCategoryForMvbaAttorneys.All);
			}
			[Test][Retry(2)]
			public void CertificateOfServiceWithMailingAddress()
			{
				Check(DocumentType.CertificateOfServiceWithMailingAddress, false, SignatureRepresentationCategoryForMvbaAttorneys.AllMultiCase);
			}
			[Test][Retry(2)]
			public void CertificateOfServiceWithServiceAddress()
			{
				Check(DocumentType.CertificateOfServiceWithServiceAddress, false, SignatureRepresentationCategoryForMvbaAttorneys.AllMultiCase);
			}
			[Test][Retry(2)]
			public void CertifiedTaxAffidavit()
			{
				Check(DocumentType.CertifiedTaxAffidavit, false, SignatureRepresentationCategoryForMvbaAttorneys.All);
			}
			[Test][Retry(2)]
			public void CertifiedMailCardWithMailingAddress()
			{
				Check(DocumentType.CertifiedMailCardWithMailingAddress, false, SignatureRepresentationCategoryForMvbaAttorneys.AllMultiCase);
			}
			[Test][Retry(2)]
			public void CertifiedMailCardWithServiceAddress()
			{
				Check(DocumentType.CertifiedMailCardWithServiceAddress, false, SignatureRepresentationCategoryForMvbaAttorneys.AllMultiCase);
			}
			[Test][Retry(2)]
			public void CertifiedMailLogWithMailingAddress()
			{
				Check(DocumentType.CertifiedMailLogWithMailingAddress, false, SignatureRepresentationCategoryForMvbaAttorneys.AllMultiCase);
			}
			[Test][Retry(2)]
			public void CertifiedMailLogWithServiceAddress()
			{
				Check(DocumentType.CertifiedMailLogWithServiceAddress, false, SignatureRepresentationCategoryForMvbaAttorneys.AllMultiCase);
			}
			[Test][Retry(2)]
			public void CitationByPosting()
			{
				Check(DocumentType.CitationByPosting, true, SignatureRepresentationCategoryForMvbaAttorneys.OnlyMvbaPlaintiffs);
			}
			[Test][Retry(2)]
			public void CitationByPostingAffidavit()
			{
				Check(DocumentType.CitationByPostingAffidavit, true, SignatureRepresentationCategoryForMvbaAttorneys.OnlyMvbaPlaintiffs);
			}
			[Test][Retry(2)]
			public void CitationByPostingWithoutAffidavit()
			{
				Check(DocumentType.CitationByPostingWithoutAffidavit, true, SignatureRepresentationCategoryForMvbaAttorneys.OnlyMvbaPlaintiffs);
			}
			[Test][Retry(2)]
			public void CitationByPublication()
			{
				Check(DocumentType.CitationByPublication, true, SignatureRepresentationCategoryForMvbaAttorneys.OnlyMvbaPlaintiffs);
			}
			[Test][Retry(2)]
			public void CitationByPublicationAffidavit()
			{
				Check(DocumentType.CitationByPublicationAffidavit, true, SignatureRepresentationCategoryForMvbaAttorneys.OnlyMvbaPlaintiffs);
			}
			[Test][Retry(2)]
			public void CitationByPublicationWithoutAffidavit()
			{
				Check(DocumentType.CitationByPublicationWithoutAffidavit, true, SignatureRepresentationCategoryForMvbaAttorneys.OnlyMvbaPlaintiffs);
			}
			[Test][Retry(2)]
			public void CourtCostsJudgment()
			{
				Check(DocumentType.CourtCostsJudgment, true, SignatureRepresentationCategoryForMvbaAttorneys.All);
			}
			[Test][Retry(2)]
			public void PreSuitDefaultPayoutLetter()
			{
				Check(DocumentType.PreSuitDefaultPayoutLetter, false, SignatureRepresentationCategoryForMvbaAttorneys.All);
			}
			[Test][Retry(2)]
			public void PreSuitDemandLetter()
			{
				Check(DocumentType.PreSuitDemandLetter, false, SignatureRepresentationCategoryForMvbaAttorneys.All);
			}
			[Test][Retry(2)]
			public void Disclaimer()
			{
				Check(DocumentType.Disclaimer, true, SignatureRepresentationCategoryForMvbaAttorneys.All);
			}
			[Test][Retry(2)]
			public void DismissalForWantOfProsecution()
			{
				Check(DocumentType.DismissalForWantOfProsecution, true, SignatureRepresentationCategoryForMvbaAttorneys.All);
			}
			[Test][Retry(2)]
			public void Judgment()
			{
				Check(DocumentType.Judgment, true, SignatureRepresentationCategoryForMvbaAttorneys.All);
			}
			[Test][Retry(2)]
			public void LisPendens()
			{
				Check(DocumentType.LisPendens, true, SignatureRepresentationCategoryForMvbaAttorneys.OnlyMvbaPlaintiffs);
			}
			[Test][Retry(2)]
			public void PreSuitMildLetter()
			{
				Check(DocumentType.PreSuitMildLetter, false, SignatureRepresentationCategoryForMvbaAttorneys.All);
			}
			[Test][Retry(2)]
			public void MilitaryServiceAffidavit()
			{
				Check(DocumentType.MilitaryServiceAffidavit, false, SignatureRepresentationCategoryForMvbaAttorneys.All);
			}
			[Test][Retry(2)]
			public void PreSuitMineralLetter()
			{
				Check(DocumentType.PreSuitMineralLetter, false, SignatureRepresentationCategoryForMvbaAttorneys.All);
			}
			[Test][Retry(2)]
			public void MineralApplicationForTaxSearchSeizureWarrant()
			{
				Check(DocumentType.MineralApplicationForTaxSearchSeizureWarrant, true, SignatureRepresentationCategoryForMvbaAttorneys.All);
			}
			[Test][Retry(2)]
			public void MineralApplicationForTaxSearchSeizureWarrantAffidavit()
			{
				Check(DocumentType.MineralApplicationForTaxSearchSeizureWarrantAffidavit, false, SignatureRepresentationCategoryForMvbaAttorneys.All);
			}
			[Test][Retry(2)]
			public void MineralNoticeOfOrderTaxSearchSeizureWarrant()
			{
				Check(DocumentType.MineralNoticeOfOrderTaxSearchSeizureWarrant, false, SignatureRepresentationCategoryForMvbaAttorneys.All);
			}
			[Test][Retry(2)]
			public void MineralOrderTaxSearchSeizureWarrant()
			{
				Check(DocumentType.MineralOrderTaxSearchSeizureWarrant, true, SignatureRepresentationCategoryForMvbaAttorneys.All);
			}
			[Test][Retry(2)]
			public void MotionForDismissalAndDissolution()
			{
				Check(DocumentType.MotionForDismissalAndDissolution, true, SignatureRepresentationCategoryForMvbaAttorneys.All);
			}
			[Test][Retry(2)]
			public void MotionForDismissalWithCostsDue()
			{
				Check(DocumentType.MotionForDismissalWithCostsDue, true, SignatureRepresentationCategoryForMvbaAttorneys.All);
			}
			[Test][Retry(2)]
			public void MotionForDismissalCostsPaid()
			{
				Check(DocumentType.MotionForDismissalCostsPaid, true, SignatureRepresentationCategoryForMvbaAttorneys.All);
			}
			[Test][Retry(2)]
			public void MotionForPartialDismissal()
			{
				Check(DocumentType.MotionForPartialDismissal, true, SignatureRepresentationCategoryForMvbaAttorneys.All);
			}
			[Test][Retry(2)]
			public void MotionAppointingAttorneyAdLitem()
			{
				Check(DocumentType.MotionAppointingAttorneyAdLitem, true, SignatureRepresentationCategoryForMvbaAttorneys.All);
			}
			[Test][Retry(2)]
			public void MotionToRetain()
			{
				Check(DocumentType.MotionToRetain, true, SignatureRepresentationCategoryForMvbaAttorneys.All);
			}
			[Test][Retry(2)]
			public void SuitNewLienHolderLetter()
			{
				Check(DocumentType.SuitNewLienHolderLetter, false, SignatureRepresentationCategoryForMvbaAttorneys.All);
			}
			[Test][Retry(2)]
			public void Nonsuit()
			{
				Check(DocumentType.Nonsuit, true, SignatureRepresentationCategoryForMvbaAttorneys.All);
			}
			[Test][Retry(2)]
			public void NoticeOfSaleCoverLetter()
			{
				Check(DocumentType.NoticeOfSaleCoverLetter, false, SignatureRepresentationCategoryForMvbaAttorneys.All);
			}
			[Test][Retry(2)]
			public void NoticeOfSale()
			{
				Check(DocumentType.NoticeOfSale, false, SignatureRepresentationCategoryForMvbaAttorneys.AllMultiCase);
			}
			[Test][Retry(2)]
			public void SuitNoticeOfTrialCourtCostsNoAmountsLetter()
			{
				Check(DocumentType.SuitNoticeOfTrialCourtCostsNoAmountsLetter, false, SignatureRepresentationCategoryForMvbaAttorneys.All);
			}
			[Test][Retry(2)]
			public void SuitNoticeOfTrialCourtCostsWithAmountsLetter()
			{
				Check(DocumentType.SuitNoticeOfTrialCourtCostsWithAmountsLetter, false, SignatureRepresentationCategoryForMvbaAttorneys.All);
			}
			[Test][Retry(2)]
			public void SuitNoticeOfTrialNoTaxAmountsLetter()
			{
				Check(DocumentType.SuitNoticeOfTrialNoTaxAmountsLetter, false, SignatureRepresentationCategoryForMvbaAttorneys.All);
			}
			[Test][Retry(2)]
			public void SuitNoticeOfTrialWithTaxAmountsLetter()
			{
				Check(DocumentType.SuitNoticeOfTrialWithTaxAmountsLetter, false, SignatureRepresentationCategoryForMvbaAttorneys.All);
			}
			[Test][Retry(2)]
			public void OrderAppointingAttorneyAdLitem()
			{
				Check(DocumentType.OrderAppointingAttorneyAdLitem, true, SignatureRepresentationCategoryForMvbaAttorneys.All);
			}
			[Test][Retry(2)]
			public void OrderApprovingFeeForAttorneyAdLitem()
			{
				Check(DocumentType.OrderApprovingFeeForAttorneyAdLitem, true, SignatureRepresentationCategoryForMvbaAttorneys.All);
			}
			[Test][Retry(2)]
			public void OrderOfDismissalAndDissolutionTaxWarrantPersonalProperty()
			{
				Check(DocumentType.OrderOfDismissalAndDissolutionTaxWarrantPersonalProperty, true, SignatureRepresentationCategoryForMvbaAttorneys.All);
			}
			[Test][Retry(2)]
			public void OrderOfDismissalWithCostsDue()
			{
				Check(DocumentType.OrderOfDismissalWithCostsDue, true, SignatureRepresentationCategoryForMvbaAttorneys.All);
			}
			[Test][Retry(2)]
			public void OrderOfDismissalCostsPaid()
			{
				Check(DocumentType.OrderOfDismissalCostsPaid, true, SignatureRepresentationCategoryForMvbaAttorneys.All);
			}
			[Test][Retry(2)]
			public void OrderOfPartialDismissal()
			{
				Check(DocumentType.OrderOfPartialDismissal, true, SignatureRepresentationCategoryForMvbaAttorneys.All);
			}
			[Test][Retry(2)]
			public void OrderOfSale()
			{
				Check(DocumentType.OrderOfSale, false, SignatureRepresentationCategoryForMvbaAttorneys.All);
			}
			[Test][Retry(2)]
			public void OrderToRetain()
			{
				Check(DocumentType.OrderToRetain, true, SignatureRepresentationCategoryForMvbaAttorneys.All);
			}
			[Test][Retry(2)]
			public void PartialNonSuit()
			{
				Check(DocumentType.PartialNonSuit, true, SignatureRepresentationCategoryForMvbaAttorneys.All);
			}
			[Test][Retry(2)]
			public void PartialReleaseOfJudgment()
			{
				Check(DocumentType.PartialReleaseOfJudgment, true, SignatureRepresentationCategoryForMvbaAttorneys.All);
			}
			[Test][Retry(2)]
			public void SuitPayOrSellLetter()
			{
				Check(DocumentType.SuitPayOrSellLetter, false, SignatureRepresentationCategoryForMvbaAttorneys.All);
			}
			[Test][Retry(2)]
			public void SuitPayOrSetLetter()
			{
				Check(DocumentType.SuitPayOrSetLetter, false, SignatureRepresentationCategoryForMvbaAttorneys.All);
			}
			[Test][Retry(2)]
			public void PreSuitPersonalPropertyLetter()
			{
				Check(DocumentType.PreSuitPersonalPropertyLetter, false, SignatureRepresentationCategoryForMvbaAttorneys.All);
			}
			[Test][Retry(2)]
			public void PreSuitPersonalPropertySeizureLetter()
			{
				Check(DocumentType.PreSuitPersonalPropertySeizureLetter, false, SignatureRepresentationCategoryForMvbaAttorneys.All);
			}
			[Test][Retry(2)]
			public void PersonalPropertyApplicationForTaxSearchSeizureWarrantAffidavit()
			{
				Check(DocumentType.PersonalPropertyApplicationForTaxSearchSeizureWarrantAffidavit, false, SignatureRepresentationCategoryForMvbaAttorneys.All);
			}
			[Test][Retry(2)]
			public void PersonalPropertyApplicationForTaxSearchSeizureWarrant()
			{
				Check(DocumentType.PersonalPropertyApplicationForTaxSearchSeizureWarrant, true, SignatureRepresentationCategoryForMvbaAttorneys.All);
			}
			[Test][Retry(2)]
			public void PersonalPropertyTaxWarrantNoticeOfLevy()
			{
				Check(DocumentType.PersonalPropertyTaxWarrantNoticeOfLevy, false, SignatureRepresentationCategoryForMvbaAttorneys.All);
			}
			[Test][Retry(2)]
			public void PersonalPropertyTaxWarrantNoticeOfSheriffsSale()
			{
				Check(DocumentType.PersonalPropertyTaxWarrantNoticeOfSheriffsSale, false, SignatureRepresentationCategoryForMvbaAttorneys.All);
			}
			[Test][Retry(2)]
			public void PersonalPropertyOrderTaxSearchSeizureWarrant()
			{
				Check(DocumentType.PersonalPropertyOrderTaxSearchSeizureWarrant, true, SignatureRepresentationCategoryForMvbaAttorneys.All);
			}
			[Test][Retry(2)]
			public void PersonalPropertyTaxSearchSeizureWarrant()
			{
				Check(DocumentType.PersonalPropertyTaxSearchSeizureWarrant, true, SignatureRepresentationCategoryForMvbaAttorneys.All);
			}
			[Test][Retry(2)]
			public void PetitionCoverLetter()
			{
				Check(DocumentType.PetitionCoverLetter, false, SignatureRepresentationCategoryForMvbaAttorneys.OnlyMvbaPlaintiffs);
			}
			[Test][Retry(2)]
			public void Petition()
			{
				Check(DocumentType.Petition, true, SignatureRepresentationCategoryForMvbaAttorneys.OnlyMvbaPlaintiffs);
			}
			[Test][Retry(2)]
			public void PleaOfIntervention()
			{
				Check(DocumentType.PleaOfIntervention, true, SignatureRepresentationCategoryForMvbaAttorneys.OnlyMvbaIntervenors);
			}
			[Test][Retry(2)]
			public void PreSuitInquiryLetter()
			{
				Check(DocumentType.PreSuitInquiryLetter, false, SignatureRepresentationCategoryForMvbaAttorneys.All);
			}
			[Test][Retry(2)]
			public void PreSuitNewOwnerLetter()
			{
				Check(DocumentType.PreSuitNewOwnerLetter, false, SignatureRepresentationCategoryForMvbaAttorneys.All);
			}
			[Test][Retry(2)]
			public void ProseSeAnswerGeneralDenial()
			{
				Check(DocumentType.ProseSeAnswerGeneralDenial, false, SignatureRepresentationCategoryForMvbaAttorneys.OnlyMvbaPlaintiffs);
			}
			[Test][Retry(2)]
			public void ReleaseOfJudgment()
			{
				Check(DocumentType.ReleaseOfJudgment, true, SignatureRepresentationCategoryForMvbaAttorneys.All);
			}
			[Test][Retry(2)]
			public void ReleaseOfLisPendens()
			{
				Check(DocumentType.ReleaseOfLisPendens, true, SignatureRepresentationCategoryForMvbaAttorneys.OnlyMvbaPlaintiffs);
			}
			[Test][Retry(2)]
			public void RequiredInitialDisclosure()
			{
				Check(DocumentType.RequiredInitialDisclosures, true, SignatureRepresentationCategoryForMvbaAttorneys.All);
			}
			[Test][Retry(2)]
			public void ResponseToRequestForDisclosure()
			{
				Check(DocumentType.ResponseToRequestForDisclosure, true, SignatureRepresentationCategoryForMvbaAttorneys.All);
			}
			[Test][Retry(2)]
			public void Rule106Motion()
			{
				Check(DocumentType.Rule106Motion, true, SignatureRepresentationCategoryForMvbaAttorneys.OnlyMvbaPlaintiffs);
			}
			[Test][Retry(2)]
			public void Rule106Order()
			{
				Check(DocumentType.Rule106Order, true, SignatureRepresentationCategoryForMvbaAttorneys.OnlyMvbaPlaintiffs);
			}
			[Test][Retry(2)]
			public void Rule106MotionAndOrder()
			{
				Check(DocumentType.Rule106MotionAndOrder, true, SignatureRepresentationCategoryForMvbaAttorneys.OnlyMvbaPlaintiffs);
			}
			[Test][Retry(2)]
			public void SaleExport()
			{
				Check(DocumentType.SaleExport, false, SignatureRepresentationCategoryForMvbaAttorneys.AllMultiCase);
			}
			[Test][Retry(2)]
			public void SaleRecord()
			{
				Check(DocumentType.SaleRecord, false, SignatureRepresentationCategoryForMvbaAttorneys.AllMultiCase);
			}
			[Test][Retry(2)]
			public void SetList()
			{
				Check(DocumentType.SetList, false, SignatureRepresentationCategoryForMvbaAttorneys.AllMultiCase);
			}
			[Test][Retry(2)]
			public void SheriffsDeed()
			{
				Check(DocumentType.SheriffsDeed, false, SignatureRepresentationCategoryForMvbaAttorneys.All);
			}
			[Test][Retry(2)]
			public void SheriffsReturn()
			{
				Check(DocumentType.SheriffsReturn, false, SignatureRepresentationCategoryForMvbaAttorneys.All);
			}
			[Test][Retry(2)]
			public void StatementOfEvidence()
			{
				Check(DocumentType.StatementOfEvidence, true, SignatureRepresentationCategoryForMvbaAttorneys.All);
			}
			[Test][Retry(2)]
			public void SuitDefaultPayoutLetter()
			{
				Check(DocumentType.SuitDefaultPayoutLetter, false, SignatureRepresentationCategoryForMvbaAttorneys.All);
			}
			[Test][Retry(2)]
			public void SuitInquiryLetter()
			{
				Check(DocumentType.SuitInquiryLetter, false, SignatureRepresentationCategoryForMvbaAttorneys.All);
			}
			[Test][Retry(2)]
			public void SuitNewOwnerLetter()
			{
				Check(DocumentType.SuitNewOwnerLetter, false, SignatureRepresentationCategoryForMvbaAttorneys.All);
			}
			[Test][Retry(2)]
			public void TakeNothingJudgment()
			{
				Check(DocumentType.TakeNothingJudgment, true, SignatureRepresentationCategoryForMvbaAttorneys.All);
			}
			[Test][Retry(2)]
			public void WaiverOfService()
			{
				Check(DocumentType.WaiverOfService, false, SignatureRepresentationCategoryForMvbaAttorneys.OnlyMvbaPlaintiffs);
			}
			[Test][Retry(2)]
			public void WritOfExecution()
			{
				Check(DocumentType.WritOfExecution, false, SignatureRepresentationCategoryForMvbaAttorneys.All);
			}
		}

		[TestFixture]
		public class All_DocumentTypes
		{
			[Test][Retry(2)]
			public void All_DocumentType_StepToPerform_should_implement_an_orderable_interface()
			{
				var documentTypes = DocumentType.GetAll();
				foreach (var documentType in documentTypes)
				{
					var steps = documentType.InterfaceTypesOfStepsToPerformInOrder;

					var previousOrderId = 0;
					foreach (var step in steps)
					{
						var orderId = DocumentTypeExtensions.GetDocumentTypeExecutionOrder(step);
						if (orderId < previousOrderId)
						{
							Assert.Fail("document type " + documentType.Description + " step " + step.Name + " is in the wrong order");
						}
						previousOrderId = orderId;
					}
				}
			}
		}

		[TestFixture]
		public class When_asked_to_GetDefendantsForMilitaryServiceAffidavit
		{
			[Test][Retry(2)]
			public void Given_a_defendant_that_has_an_answer__Should_return_that_defendant()
			{
				var defendants = new List<Defendant>();
				var defendant = new Defendant
				{
					DefendantType = SuitDefendantType.Individual
				};
				defendant.Answers.Add(new Answer());
				defendants.Add(defendant);
				var result = DocumentType.GetDefendantsForMilitaryServiceAffidavit(defendants).ToList();
				result.Count.ShouldBeEqualTo(1);
			}

			[Test][Retry(2)]
			public void Given_a_defendant_that_has_defendant_type_other_than_individual__Should_not_return_that_defendant()
			{
				foreach (var defendantType in SuitDefendantType.GetAll().Where(x => x != SuitDefendantType.Individual))
				{
					var defendants = new List<Defendant>();
					var defendant = new Defendant
					{
						DefendantType = defendantType
					};
					defendants.Add(defendant);
					var result = DocumentType.GetDefendantsForMilitaryServiceAffidavit(defendants).ToList();
					result.Count.ShouldBeEqualTo(0, "should not include defendants of type " + defendantType.Description);
				}
			}

			[Test][Retry(2)]
			public void Given_a_defendant_that_has_service_type_CitationByPosting__Should_not_return_that_defendant()
			{
				var defendants = new List<Defendant>();
				var defendant = new Defendant
				{
					DefendantType = SuitDefendantType.Individual,
					ServiceType = ServiceType.CitationByPosting
				};
				defendant.Answers.Add(new Answer());
				defendants.Add(defendant);
				var result = DocumentType.GetDefendantsForMilitaryServiceAffidavit(defendants).ToList();
				result.Count.ShouldBeEqualTo(0);
			}

			[Test][Retry(2)]
			public void Given_a_defendant_that_has_service_type_CitationByPublication__Should_not_return_that_defendant()
			{
				var defendants = new List<Defendant>();
				var defendant = new Defendant
				{
					DefendantType = SuitDefendantType.Individual,
					ServiceType = ServiceType.CitationByPublication
				};
				defendant.Answers.Add(new Answer());
				defendants.Add(defendant);
				var result = DocumentType.GetDefendantsForMilitaryServiceAffidavit(defendants).ToList();
				result.Count.ShouldBeEqualTo(0);
			}

			[Test][Retry(2)]
			public void Given_a_defendant_that_has_service_type_NoService__Should_not_return_that_defendant()
			{
				var defendants = new List<Defendant>();
				var defendant = new Defendant
				{
					DefendantType = SuitDefendantType.Individual,
					ServiceType = ServiceType.NoService
				};
				defendant.Answers.Add(new Answer());
				defendants.Add(defendant);
				var result = DocumentType.GetDefendantsForMilitaryServiceAffidavit(defendants).ToList();
				result.Count.ShouldBeEqualTo(0);
			}

			[Test][Retry(2)]
			public void Given_a_defendant_that_has_service_type_other_than_NoService_or_CitationBy__Should_return_that_defendant()
			{
				var defendants = new List<Defendant>();
				var defendant = new Defendant
				{
					DefendantType = SuitDefendantType.Individual
				};
				defendant.Answers.Add(new Answer());
				defendants.Add(defendant);
				foreach (var serviceType in ServiceType.GetAll().Where(x => x != ServiceType.NoService).Where(x => x != ServiceType.CitationByPosting).Where(x => x != ServiceType.CitationByPublication))
				{
					defendant.ServiceType = serviceType;
					var result = DocumentType.GetDefendantsForMilitaryServiceAffidavit(defendants).ToList();
					result.Count.ShouldBeEqualTo(1, "Should return defendants with service type " + serviceType.Description);
				}
			}
		}
	}
}