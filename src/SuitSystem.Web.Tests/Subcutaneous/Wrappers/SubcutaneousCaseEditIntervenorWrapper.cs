using System;

using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers
{
	public class SubcutaneousCaseEditIntervenorWrapper : SubcutaneousCaseWrapperBase
	{
		private readonly SuitCasePartyModel _partyModel;

		public SubcutaneousCaseEditIntervenorWrapper(SuitCasePartyModel partyModel, string caseIdentifier)
			: base(caseIdentifier)
		{
			_partyModel = partyModel;
		}

        public SubcutaneousCaseEditIntervenorWrapper GetModel(Action<SuitCasePartyModel> action)
        {
            action(_partyModel);
            return this;
        }

        public SubcutaneousCaseEditIntervenorWrapper Delete(string expectedMessage = null, bool expectSuccess = true, int expectedStatusCode = 200)
		{
			var result = SubcutaneousIntervenorsControllerWrapper.Delete(_partyModel.Id, expectedMessage, expectSuccess, expectedStatusCode);

			WriteToConsole("result of deleting the Intervenor: " + result.Text);

			return this;
		}

	}
}