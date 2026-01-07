namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers
{
	public abstract class SubcutaneousBankruptcyCaseWrapperBase : SubcutaneousWrapperBase
	{
		protected readonly SubcutaneousBankruptcyCaseWrapper BankruptcyCaseWrapper;

		protected SubcutaneousBankruptcyCaseWrapperBase(SubcutaneousBankruptcyCaseWrapper caseWrapper)
		{
			BankruptcyCaseWrapper = caseWrapper;
		}

		public SubcutaneousBankruptcyCaseWrapper ReturnToCase()
		{
			return BankruptcyCaseWrapper;
		}
	}
}