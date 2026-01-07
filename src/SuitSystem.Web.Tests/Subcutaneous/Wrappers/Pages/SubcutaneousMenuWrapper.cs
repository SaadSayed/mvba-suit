namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers.Pages
{
    public class SubcutaneousMenuWrapper
    {
        public SubcutaneousAccountsMenuWrapper Accounts() => new SubcutaneousAccountsMenuWrapper();
        public SubcutaneousSuitCaseMenuWrapper Case() => new SubcutaneousSuitCaseMenuWrapper();
        public SubcutaneousBankruptcyMenuWrapper Bankruptcy() => new SubcutaneousBankruptcyMenuWrapper();
        public SubcutaneousReferenceMenuWrapper Reference() => new SubcutaneousReferenceMenuWrapper();
    }
}