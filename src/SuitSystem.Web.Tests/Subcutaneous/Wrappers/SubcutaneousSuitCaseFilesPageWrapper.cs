using System;
using System.Collections.Generic;

using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers
{
    public class SubcutaneousSuitCaseFilesPageWrapper
    {
        private readonly FileUploadAngularModel _model;

        public SubcutaneousSuitCaseFilesPageWrapper(FileUploadAngularModel model)
        {
            _model = model;
        }

        public SubcutaneousSuitCaseUploadFilePageWrapper New() => new SubcutaneousSuitCaseUploadFilePageWrapper(_model);

        public SubcutaneousSuitCaseFilesPageWrapper Do(params Action<IList<FileAngularModel>>[] actions)
        {
            foreach (var action in actions)
            {
                action(_model.Files);
            }

            return this;
        }

    }
}