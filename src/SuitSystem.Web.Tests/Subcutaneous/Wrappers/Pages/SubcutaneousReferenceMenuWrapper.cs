namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers.Pages
{
    public class SubcutaneousReferenceMenuWrapper
    {
        public SubcutaneousAttorneyListPageWrapper Attorneys() => new SubcutaneousAttorneyListPageWrapper();
        public SubcutaneousCountyListPageWrapper Counties() => new SubcutaneousCountyListPageWrapper();
        public SubcutaneousCoPlaintiffListPageWrapper CoPlaintiffs() => new SubcutaneousCoPlaintiffListPageWrapper();
        public SubcutaneousLegalDocumentsListPageWrapper LegalDocuments() => new SubcutaneousLegalDocumentsListPageWrapper();
        public SubcutaneousStateCourtListPageWrapper StateCourts() => new SubcutaneousStateCourtListPageWrapper();
    }
}