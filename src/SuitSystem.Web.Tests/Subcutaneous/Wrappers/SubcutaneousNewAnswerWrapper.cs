using System;

using FluentAssert;

using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers
{
	public class SubcutaneousNewAnswerWrapper : SubcutaneousCaseWrapperBase
	{
		private AnswerModel _answerModel;

		public SubcutaneousNewAnswerWrapper(AnswerModel answerModel, string caseIdentifier)
			: base(caseIdentifier)
		{
			_answerModel = answerModel;
		}

		public SubcutaneousNewAnswerWrapper GetModel(Action<AnswerModel> action)
		{
			action(_answerModel);
			return this;
		}

		public SubcutaneousNewAnswerWrapper Save()
		{
            _answerModel.Id.ShouldBeEqualTo(null, "call .Update() instead of .Save() for existing");
            var savedModel = SubcutaneousAnswersControllerWrapper.Save(_answerModel);
			Subcutaneous.ProcessMessages();
			_answerModel = SubcutaneousAnswersControllerWrapper.Edit(savedModel.Id);
			return this;
		}

		public SubcutaneousNewAnswerWrapper Set(Action<AnswerModel> action)
		{
			action(_answerModel);
			return this;
		}
	}
}