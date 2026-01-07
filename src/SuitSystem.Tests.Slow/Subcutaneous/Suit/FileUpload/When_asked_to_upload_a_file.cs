using System;
using System.IO;
using System.Linq;
using System.Reflection;

using FluentAssert;

using MvbaCore.Services;

using NUnit.Framework;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Pages;

namespace SuitSystem.Tests.Slow.Subcutaneous.Suit.FileUpload
{
    [TestFixture]
    public class When_asked_to_upload_a_file : SubcutaneousIntegrationTestBase
    {
        private const string TestFileName = "test";
        private string _path;
        private string _testFile;

        protected override void Before_Each_Test()
        {
            base.Before_Each_Test();

            var partialPath = $".\\{TestFileName}.pdf";
            // ReSharper disable once AssignNullToNotNullAttribute
            _testFile = Path.Combine(Path.GetDirectoryName(new Uri(Assembly.GetExecutingAssembly().CodeBase).AbsolutePath), partialPath);

            _path = new FileInfo(_testFile).FullName;
            var fileSystemService = IoCUtility.GetInstance<IFileSystemService>();
            fileSystemService.Writefile(_path,"this is a test");
        }

        [Test][Retry(2)]
        public void Should_be_able_to_upload_a_stamped_file()
        {
            // ensure we have legal documents for the file type
            var documentType = DocumentType.Disclaimer;
            var legalDocument = TestObjects.GetOrCreateLegalDocument(documentType);
            legalDocument.IsSuitCaseType = true;

            TestObjects.GetOrCreateCounty("Anderson");

            // UploadSuitDocumentAction
            Start.OnHomePage()
                .Menu()
                .Case()
                .CreateCase().AddSuit_click_Create_Case().FillMinimalFieldsWithCounty("Anderson").Save()
                .ReturnToCaseDetail()
                .Files()
                .New()
                // upload stamped file
                .SelectFile(_path)
                .SetFileType(documentType)
                .SetDescription("Disc")
                .SetStamped(true)
                .Save()
                .Do(x=>x.Count.ShouldBeEqualTo(1))
                .Do(x=>x.First().FileDescription.ShouldBeEqualTo("Disc"))
                .Do(x=>x.First().Stamped.ShouldBeTrue())
                ;
        }

        [Test][Retry(2)]
        public void Should_be_able_to_upload_a_non_stamped_file()
        {
            // ensure we have legal documents for the file type
            var documentType = DocumentType.Disclaimer;
            var legalDocument = TestObjects.GetOrCreateLegalDocument(documentType);
            legalDocument.IsSuitCaseType = true;

            TestObjects.GetOrCreateCounty("Anderson");

            // UploadSuitDocumentAction
            Start.OnHomePage()
                .Menu()
                .Case()
                .CreateCase().AddSuit_click_Create_Case().FillMinimalFieldsWithCounty("Anderson").Save()
                .ReturnToCaseDetail()
                .Files()
                .New()
                // upload stamped file
                .SelectFile(_path)
                .SetFileType(documentType)
                .SetDescription("Disc2")
                .SetStamped(false)
                .Save()
                .Do(x=>x.Count.ShouldBeEqualTo(1))
                .Do(x=>x.First().FileDescription.ShouldBeEqualTo("Disc2"))
                .Do(x=>x.First().Stamped.ShouldBeFalse())
                ;
        }

        [Test][Retry(2)]
        public void Should_be_able_to_upload_a_non_stamped_file_when_a_stamped_file_exists()
        {
            // ensure we have legal documents for the file type
            var documentType = DocumentType.Disclaimer;
            var legalDocument = TestObjects.GetOrCreateLegalDocument(documentType);
            legalDocument.IsSuitCaseType = true;

            TestObjects.GetOrCreateCounty("Anderson");

            // UploadSuitDocumentAction
            Start.OnHomePage()
                .Menu()
                .Case()
                .CreateCase().AddSuit_click_Create_Case().FillMinimalFieldsWithCounty("Anderson").Save()
                .ReturnToCaseDetail()
                .Files()
                .New()
                // upload stamped file
                .SelectFile(_path)
                .SetFileType(documentType)
                .SetDescription("Older")
                .SetStamped(true)
                .Save()
                .New()
                // upload non-stamped file
                .SelectFile(_path)
                .SetFileType(documentType)
                .SetDescription("Newer")
                .SetStamped(false)
                .Save()
                // verify stamped states
                .Do(x => x.Count.ShouldBeEqualTo(2))
                .Do(x => x.Single(y=>y.FileDescription == "Newer").Stamped.ShouldBeFalse())
                .Do(x => x.Single(y=>y.FileDescription == "Older").Stamped.ShouldBeTrue())
                ;
        }

    }
}
