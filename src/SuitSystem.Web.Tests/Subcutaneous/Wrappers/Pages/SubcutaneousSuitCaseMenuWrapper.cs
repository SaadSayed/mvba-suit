using FluentAssert;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers.Pages
{
    public class SubcutaneousSuitCaseMenuWrapper
    {
        public SubcutaneousWorkingSetListPageWrapper MyWorkingSets() => new SubcutaneousWorkingSetListPageWrapper();
        public SubcutaneousAddNewCaseModalWrapper CreateCase()
        {
            EnsureLegalAssistantExists();

            return new SubcutaneousAddNewCaseModalWrapper();
        }

        public static void EnsureLegalAssistantExists()
        {
            var legalAssistant = TestObjects.AnyLegalAssistant;
            legalAssistant.ShouldNotBeNull();
            legalAssistant.Id.ShouldBeGreaterThan(0);
        }

        public SubcutaneousAdvancedSuitCaseSearchPageWrapper AdvancedSearch() => new SubcutaneousAdvancedSuitCaseSearchPageWrapper();
    }
}