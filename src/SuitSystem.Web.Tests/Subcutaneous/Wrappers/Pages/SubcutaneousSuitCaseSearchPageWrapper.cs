namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers.Pages
{
    public class SubcutaneousSuitCaseSearchPageWrapper
    {
        public SubcutaneousSuitCaseNewPageWrapper CreateNewCase()
        {
            return Start.OnHomePage()
                .Menu()
                .Case().CreateCase()
                .AddSuit_click_Create_Case();
        }
    }
}