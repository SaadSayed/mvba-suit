using System.Linq;

using FluentAssert;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Web.Actions.Suit;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers
{
    public class SubcutaneousSuitCaseUploadFilePageWrapper
    {
        private readonly FileUploadAngularModel _fileUploadModel2;
        private readonly CreateUploadedDocumentAngular.Request _model;

        public SubcutaneousSuitCaseUploadFilePageWrapper(FileUploadAngularModel fileUploadModel2)
        {
            _fileUploadModel2 = fileUploadModel2;
            _model = new CreateUploadedDocumentAngular.Request();
        }

        public SubcutaneousSuitCaseUploadFilePageWrapper SelectFile(string filePath)
        {
            _model.FileName = filePath;
            return this;
        }

        public SubcutaneousSuitCaseUploadFilePageWrapper SetFileType(DocumentType documentType)
        {
            _model.FileType = _fileUploadModel2.FileType.Values.First(x => x.Value == documentType.Description);
            return this;
        }

        public SubcutaneousSuitCaseUploadFilePageWrapper SetDescription(string description)
        {
            _model.FileDescription = description;
            return this;
        }

        public SubcutaneousSuitCaseUploadFilePageWrapper SetStamped(bool stamped)
        {
            _model.Stamped = stamped;
            return this;
        }

        public SubcutaneousSuitCaseFilesPageWrapper Save()
        {
            _model.EntityType = _fileUploadModel2.EntityType;
            _model.Id = _fileUploadModel2.Id.ToString();
            var uploadResult = SubcutaneousFilesUploadControllerWrapper.Save(_model);
            uploadResult.IsSuccess().ShouldBeTrue("Expected success but was " + uploadResult.Type + " -- " + uploadResult.Text);
            return new SubcutaneousSuitCaseFilesPageWrapper(SubcutaneousCaseControllerWrapper.ShowUploadFiles(_fileUploadModel2.Id.ToString()));
        }
    }
}