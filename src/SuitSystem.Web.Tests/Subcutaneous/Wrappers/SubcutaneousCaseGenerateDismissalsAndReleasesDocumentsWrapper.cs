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
	public class SubcutaneousCaseGenerateDismissalsAndReleasesDocumentsWrapper : SubcutaneousCaseWrapperBase
	{
		private readonly DocumentSelectorModel2 _documentSelectorModel;
		private DocumentGenerationRequestModel _requestModel;

		public SubcutaneousCaseGenerateDismissalsAndReleasesDocumentsWrapper(string caseIdentifier, DocumentSelectorModel2 documentSelectorModel)
			: base(caseIdentifier)
		{
			_documentSelectorModel = documentSelectorModel;
		}

		public SubcutaneousCaseGenerateDismissalsAndReleasesDocumentsWrapper GotoGenerationDetails()
		{
            var request = _documentSelectorModel.MapToRequest<GetDocumentGenerationDetailsPageModel.Request>();
            var editResult = SubcutaneousDismissalAndReleaseDocumentGenerationControllerWrapper.Edit(request);
            _requestModel = editResult.MapToRequest<DocumentGenerationRequestModel>();
			return this;
		}

		public SubcutaneousCaseGenerateDismissalsAndReleasesDocumentsWrapper Select(DocumentType documentType)
		{
			_documentSelectorModel.DocumentTypes.Add(documentType.Key);
			if (documentType == DocumentType.ReleaseOfLisPendens)
			{
				_documentSelectorModel.IsReleaseOfLisPendens = true;
			}
			return this;
		}

		public SubcutaneousCaseGenerateDismissalsAndReleasesDocumentsWrapper Generate(string expectedMessage = null, bool expectSuccess = true)
		{
			var result = SubcutaneousDismissalAndReleaseDocumentGenerationControllerWrapper.Generate(_requestModel, expectedMessage, expectSuccess);
			var nonSuccessListItems = result.DocumentTypeResults
				.Where(x => !x.Alert.IsSuccess())
				.Select(x => x.Alert.Text)
				.Join("|");
			Subcutaneous.ProcessMessages();
			try
			{
				nonSuccessListItems.Length.ShouldBeEqualTo(0, nonSuccessListItems);
			}
			catch
			{
				throw new ArgumentException("expected message type Success but was Failure with message: Failure: " + nonSuccessListItems);
			}
			return this;
		}

		public SubcutaneousCaseGenerateDismissalsAndReleasesDocumentsWrapper Set(Action<DocumentGenerationRequestModel> action)
		{
			action(_requestModel);
			return this;
		}

		public SubcutaneousCaseGenerateDismissalsAndReleasesDocumentsWrapper DismissDefendantById(int defendantId)
		{
            // ReSharper disable once AssignNullToNotNullAttribute
            var defendant = _requestModel.DefendantsToDismissOrRelease.FirstOrDefault(x => x.Id == defendantId);
            if (!(defendant is null))
            {
                defendant.Selected = true;
            }

            return this;
		}

		public SubcutaneousCaseGenerateDismissalsAndReleasesDocumentsWrapper DismissTractById(string tractId)
		{
            var tract = _requestModel.TractsToDismissOrRelease.FirstOrDefault(x => x.Id == tractId.ToInt32());
            if (!(tract is null))
            {
                tract.Selected = true;
            }

            return this;
		}
	}
}