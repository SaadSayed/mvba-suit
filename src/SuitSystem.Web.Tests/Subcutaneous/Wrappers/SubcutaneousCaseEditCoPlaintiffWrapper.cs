using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers
{
	public class SubcutaneousCaseEditCoPlaintiffWrapper : SubcutaneousCaseWrapperBase
	{
		private readonly SuitCoPlaintiffModel _suitCoPlaintiffModel;

		public SubcutaneousCaseEditCoPlaintiffWrapper(SuitCoPlaintiffModel suitCoPlaintiffModel, string caseIdentifier)
			: base(caseIdentifier)
		{
			_suitCoPlaintiffModel = suitCoPlaintiffModel;
		}

		public SubcutaneousCaseEditCoPlaintiffWrapper Delete(string expectedMessage, bool expectSuccess=true, int expectedStatusCode = 200)
		{
			SubcutaneousSuitCoPlaintiffsControllerWrapper.Delete(_suitCoPlaintiffModel.Id.ToString(), expectedMessage, expectSuccess, expectedStatusCode);

			return this;
		}

	}
}