using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers
{
	public class SubcutaneousCaseEditPlaintiffWrapper : SubcutaneousCaseWrapperBase
	{
		private readonly SuitCasePartyModel _partyModel;

		public SubcutaneousCaseEditPlaintiffWrapper(SuitCasePartyModel partyModel, string caseIdentifier)
			: base(caseIdentifier)
		{
			_partyModel = partyModel;
		}

		public SubcutaneousCaseEditPlaintiffWrapper Delete(string expectMessageToContain=null, bool expectSuccess = true, int expectedStatusCode = 200)
		{
			SubcutaneousIntervenorsControllerWrapper.Delete(_partyModel.Id, expectMessageToContain, expectSuccess, expectedStatusCode:expectedStatusCode);
			return this;
		}

	}
}