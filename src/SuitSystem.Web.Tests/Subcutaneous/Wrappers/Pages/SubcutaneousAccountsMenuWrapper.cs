namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers.Pages
{
    public class SubcutaneousAccountsMenuWrapper
    {
        public SubcutaneousBatchListPageWrapper MyBatches() => new SubcutaneousBatchListPageWrapper();

        public SubcutaneousSubstantialListAccountSearchPageWrapper SubstantialList() => new SubcutaneousSubstantialListAccountSearchPageWrapper();
    }
}