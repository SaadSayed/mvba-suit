using System;

using FluentAssert;

using SuitSystem.Core.Web.Actions.Suit;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers
{
	public class SubcutaneousCaseHistoryWrapper : SubcutaneousCaseWrapperBase
	{
		private readonly EntityHistoryModel _model;

		public SubcutaneousCaseHistoryWrapper(EntityHistoryModel model, string caseIdentifier)
			: base(caseIdentifier)
		{
			_model = model;
		}

		public SubcutaneousCaseHistoryWrapper SaveComments()
		{
			var request = new CreateCaseHistoryCommentAngular.Request
            {
				EntityId = _model.EntityId.ToString(),
				Comment = _model.Comment
			};
			var alert = SubcutaneousCaseHistoryControllerWrapper.SaveComment(request);
			alert.IsSuccess();
			alert.Text.ShouldContain("Comment was successfully saved.");
			return this;
		}

		public SubcutaneousCaseHistoryWrapper Set(Action<EntityHistoryModel> action)
		{
			action(_model);
			return this;
		}
	}
}