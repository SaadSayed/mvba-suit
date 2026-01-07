using System;
using System.Collections.Generic;
using System.Linq;

using FluentAssert;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Web.Actions;
using SuitSystem.Core.Web.Extensions;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Core.Web.Models.JSON.DocumentGenerationModel;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers
{
	public class SubcutaneousWorkingSetGenerateNoticeOfTrialDocumentsWrapper : SubcutaneousWrapperBase
	{
		private readonly DocumentSelectorModel2 _documentSelectorModel;
		private NoticeOfTrialDocumentGenerationComponentModel _model;

		public SubcutaneousWorkingSetGenerateNoticeOfTrialDocumentsWrapper(DocumentSelectorModel2 documentSelectorModel)
		{
			_documentSelectorModel = documentSelectorModel;
		}

		public SubcutaneousWorkingSetGenerateNoticeOfTrialDocumentsWrapper GotoGenerationDetails()
		{
            var request = _documentSelectorModel.MapToRequest<GetDocumentGenerationDetailsPageModel.Request>();
            var result = SubcutaneousNoticeOfTrialDocumentGenerationControllerWrapper.Edit(request);
            _model = result.MapToRequest<NoticeOfTrialDocumentGenerationComponentModel>();
			return this;
		}

		public SubcutaneousWorkingSetGenerateNoticeOfTrialDocumentsWrapper Select(DocumentType documentType)
		{
			_documentSelectorModel.DocumentTypes.Add(documentType.Key);
			return this;
		}

		public SubcutaneousWorkingSetGenerateNoticeOfTrialDocumentsWrapper Generate()
        {
            var result = SubcutaneousNoticeOfTrialDocumentGenerationControllerWrapper.Generate(_model);
			var nonSuccessListItems = result.DocumentTypeResults
				.Where(x => !x.Alert.IsSuccess())
				.Select(x => x.Alert.Text)
				.Join("|");
			Subcutaneous.ProcessMessages();
			try
			{
				nonSuccessListItems.Length.ShouldBeEqualTo(0, nonSuccessListItems);
			}
#pragma warning disable CS0168
            catch(Exception exception)
#pragma warning restore CS0168
            {
				throw new ArgumentException("expected message type Success but was Failure with message: Failure: " + nonSuccessListItems);
			}

			return this;
		}

		public SubcutaneousWorkingSetGenerateNoticeOfTrialDocumentsWrapper Set(Action<NoticeOfTrialDocumentGenerationComponentModel> action)
		{
			action(_model);
			return this;
		}
	}
}