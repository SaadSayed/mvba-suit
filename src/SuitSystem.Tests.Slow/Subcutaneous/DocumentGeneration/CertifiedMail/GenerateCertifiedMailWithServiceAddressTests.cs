using System;

using NUnit.Framework;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Actions.Suit.Mediator;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Core.Web.Models.JSON.DocumentGenerationModel;
using SuitSystem.Core.Web.TemplateGeneration.TemplateGenerationSteps;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Processes;

namespace SuitSystem.Tests.Slow.Subcutaneous.DocumentGeneration.CertifiedMail
{
	[TestFixture]
	public class GenerateCertifiedMailWithServiceAddressTests : SubcutaneousIntegrationTestWithRepositoryAndFileSystemResetBeforeEachTest
	{
		[Test][Retry(2)]
		public void Can_generate_if_there_are_active_defendants_selected()
		{
			Web.Tests.Subcutaneous.Wrappers.Subcutaneous.SetCurrentDateTime(new DateTime(2012, 11, 1));

			DefendantAngularModel defendantModel1 = null;
			DefendantAngularModel defendantModel2 = null;
			var county =TestObjects.AnyCounty;

			Web.Tests.Subcutaneous.Wrappers.Subcutaneous
				.NewSuit()
				.Set(x => x.County.SelectedValue = GetCountiesDropDownList.GetItem(county))
				.Save()
                .ReturnToCase()
				.NewTract()
				.Save()
				.NewPropertyAccount()
				.Save()
				.ReturnToCase()
				.NewDefendant()
				.Set(x => x.Alias = "AKA Bob Lee")
				.Save()
				.GetModel(m => defendantModel1 = m)
				.ReturnToCase()
				.NewDefendant()
				.Set(x => x.Alias = "AKA Mary Lee")
				.Save()
				.GetModel(m => defendantModel2 = m)
				.ReturnToCase()
				.AddAnswer()
				.Set(x => x.AnswerDefendants.Add(new KeyValue(defendantModel1.Id, defendantModel1.Name, true)))
				.Set(x => x.AnswerType = new SemanticDropDownListModel
				{
					SelectedValue = GetAnswerTypesDropDownList.GetItem(AnswerType.AdLitem)
                })
				.Set(x => x.Attorney.Name = "Bob")
				.Set(x => x.Attorney.BarNumber = "Bob123")
				.Save()
				.ReturnToCase()
				.GotoGenerateDocuments()
				.SelectCertifiedMail()
				.Select(DocumentType.CertifiedMailCardWithServiceAddress)
				.GotoGenerationDetails()
				.Set(x => x.Defendants.Add(new LetterDefendantModel
				{
					Id = defendantModel1.Id,
					Selected = true
				}))
				.Set(x => x.Defendants.Add(new LetterDefendantModel
				{
					Id = defendantModel2.Id,
					Selected = true
				}))
				.Generate();

			ITestFileSystemExtensions.VerifyDataMessageContentWhereMultipleMessagesExist("Subcutaneous/DocumentGeneration/TestData/certified_mail_card_with_service_address.json", DocumentType.CertifiedMailCardWithServiceAddress);
		}
		
		[Test][Retry(2)]
		public void Can_generate_certificate_of_service_along_with_mail_card_if_certificate_of_service_is_selected_with_active_defendants()
		{
			Web.Tests.Subcutaneous.Wrappers.Subcutaneous.SetCurrentDateTime(new DateTime(2012, 11, 1));

			DefendantAngularModel defendantModel1 = null;
			DefendantAngularModel defendantModel2 = null;
			var county =TestObjects.AnyCounty;

			Web.Tests.Subcutaneous.Wrappers.Subcutaneous
				.NewSuit()
				.Set(x => x.County.SelectedValue = GetCountiesDropDownList.GetItem(county))
				.Save()
                .ReturnToCase()
				.NewTract()
				.Save()
				.NewPropertyAccount()
				.Save()
				.ReturnToCase()
				.NewDefendant()
				.Set(x => x.Alias = "AKA Bob Lee")
				.Save()
				.GetModel(m => defendantModel1 = m)
				.ReturnToCase()
				.NewDefendant()
				.Set(x => x.Alias = "AKA Mary Lee")
				.Save()
				.GetModel(m => defendantModel2 = m)
				.ReturnToCase()
				.AddAnswer()
				.Set(x => x.AnswerDefendants.Add(new KeyValue(defendantModel1.Id, defendantModel1.Name, true)))
				.Set(x => x.AnswerType = new SemanticDropDownListModel
				{
					SelectedValue = GetAnswerTypesDropDownList.GetItem(AnswerType.AdLitem)
                })
				.Set(x => x.Attorney.Name = "Bob")
				.Set(x => x.Attorney.BarNumber = "Bob123")
				.Save()
				.ReturnToCase()
				.GotoGenerateDocuments()
				.SelectCertifiedMail()
				.Select(DocumentType.CertifiedMailCardWithServiceAddress)
				.GotoGenerationDetails()
				.Set(x => x.Defendants.Add(new LetterDefendantModel
				{
					Id = defendantModel1.Id,
					Selected = true
				}))
				.Set(x => x.Defendants.Add(new LetterDefendantModel
				{
					Id = defendantModel2.Id,
					Selected = true
				}))
				.Set(x => x.GenerateCertificateOfService = true)
				.Generate();

			ITestFileSystemExtensions.VerifyDataMessageContentWhereMultipleMessagesExist("Subcutaneous/DocumentGeneration/TestData/certified_mail_card_with_service_address.json", DocumentType.CertifiedMailCardWithServiceAddress);
			ITestFileSystemExtensions.VerifyDataMessageContentWhereMultipleMessagesExist("Subcutaneous/DocumentGeneration/TestData/certificate_of_service_with_service_address.json", DocumentType.CertificateOfServiceWithServiceAddress);
		}

		[Test][Retry(2)]
		public void Can_not_generate_if_there_are_active_defendants_but_no_defendants_are_selected()
		{
			Exception expectedException = null;
			try
			{
				var county =TestObjects.AnyCounty;
				Web.Tests.Subcutaneous.Wrappers.Subcutaneous
					.NewSuit()
					.Set(x => x.County.SelectedValue = GetCountiesDropDownList.GetItem(county))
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
					.GotoGenerateDocuments()
					.SelectCertifiedMail()
					.Select(DocumentType.CertifiedMailCardWithServiceAddress)
					.GotoGenerationDetails()
					.Generate();
			}
			catch (Exception exception)
			{
				expectedException = exception;
			}

            Assert.That(expectedException?.Message, Is.EqualTo("expected message type Success but was Failure with message: Failure: " + VerifyThatDefendantsOrAttorneysWereSelected.Message));
		}
	}
}