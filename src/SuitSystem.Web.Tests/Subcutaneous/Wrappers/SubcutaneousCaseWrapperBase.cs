namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers
{
	public abstract class SubcutaneousCaseWrapperBase : SubcutaneousWrapperBase
	{
        public readonly string CaseIdentifier;

		protected SubcutaneousCaseWrapperBase(string identifier)
		{
            CaseIdentifier = identifier;
		}

		public SubcutaneousSuitCaseDetailPageWrapper ReturnToCase()
		{
            return new SubcutaneousSuitCaseDetailPageWrapper(CaseIdentifier);
        }
	}
}