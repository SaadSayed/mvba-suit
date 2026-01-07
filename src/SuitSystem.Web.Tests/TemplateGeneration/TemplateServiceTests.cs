using System;
using System.IO;
using System.Linq;

using FluentAssert;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Service;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Core.Xpertdoc.TemplateData;
using SuitSystem.Web.Tests.Subcutaneous;

namespace SuitSystem.Web.Tests.TemplateGeneration
{
	[UsedImplicitly]
	public class TemplateServiceTests
	{
		[TestFixture]
		public class When_asked_to_generate_a_file_path_for_a_bankruptcy_template : SubcutaneousIntegrationTestBase
		{
			private BankruptcyCase _case;
			private DateTime _dateTime;
			private string _filePath;
			private SelectedData _selectedData;
			private TemplateData _templateData;
			private GenerateAndSaveBankruptcyTemplate _templateService;

			[Test][Retry(2)]
			public void Given_a_valid_templateData_with_document_type()
            {
                _dateTime = new DateTime(2010, 6, 8);

                Subcutaneous.Wrappers.Subcutaneous.SetCurrentDateTime(_dateTime);
                _templateService = IoCUtility.GetInstance<GenerateAndSaveBankruptcyTemplate>();

                var repository = IoCUtility.GetInstance<IRepository>();
                _case = new BankruptcyCase
                {
                    CaseNumber = "ABCDE"
                };
                repository.Save(_case);
                _case.Participants.Add(new Participant
                {
                    ParticipantType = BankruptcyParticipantType.Debtor,
                    Name = "John Doe"
                });
                repository.Save(_case.Participants[0]);
                _templateData = new TemplateData
                {
                    CreateDate = new DateTime(2010, 5, 1),
                    CreatedBy = new User
                    {
                        LoginName = "Test"
                    }
                };
                repository.Save(_templateData.CreatedBy);
                _selectedData = new SelectedData
                {
                    DocumentType = DocumentType.ProofOfClaim
                };


                _filePath = _templateService.GetFile(_templateData, _selectedData, _case);

                var expectedPath = $"{_case.CaseNumber}-{_case.Debtors.First().Name}-{_selectedData.DocumentType.FileNameSuffix} - {_dateTime:yyyyMMdd.HHmmss}.docx";
                Path.GetFileName(_filePath).ShouldBeEqualTo(expectedPath);
			}
		}

		[TestFixture]
		public class When_asked_to_generate_a_file_path_for_a_template : SubcutaneousIntegrationTestBase
		{
			private Case _case;
			private DateTime _dateTime;
			private DocumentType _documentType;
			private string _filePath;
			private TemplateData _templateData;
			private GenerateAndSaveSuitTemplate _templateService;

			[Test][Retry(2)]
			public void Given_a_valid_templateData_with_document_type()
            {
                _dateTime = new DateTime(2010, 6, 8);
                Subcutaneous.Wrappers.Subcutaneous.SetCurrentDateTime(_dateTime);
                _templateService = IoCUtility.GetInstance<GenerateAndSaveSuitTemplate>();

                var repository = IoCUtility.GetInstance<IRepository>();
                _case = new Case
                {
                    ControlNumber = "ABCDE"
                };
                repository.Save(_case);
                _templateData = new TemplateData
                {
                    CreateDate = new DateTime(2010, 5, 1),
                    CreatedBy = new User
                    {
                        LoginName = "Test"
                    }
                };
                repository.Save(_templateData.CreatedBy);
                _documentType = DocumentType.Petition;

                _filePath = _templateService.GetFile(_templateData, _documentType, _case);
                var expectedPath = $"{_case.ControlNumber} - {_documentType.FileNameSuffix} - {_dateTime:yyyyMMdd.HHmmss}.docx";
                Path.GetFileName(_filePath).ShouldBeEqualTo(expectedPath);
            }
		}
	}
}