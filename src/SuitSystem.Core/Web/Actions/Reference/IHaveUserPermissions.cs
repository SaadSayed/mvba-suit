namespace SuitSystem.Core.Web.Actions.Reference
{

    public interface IHaveUserPermissions
    {
        bool CanChangeBankruptcies { get; }
        bool CanChangeFilingStatus { get; }
        bool CanChangeOtherUserComments { get; }
        bool CanSendLastAction { get; }
        bool CanChangeLookupData { get; }
        bool CanChangeBankruptcyLookupData { get; }
        bool CanDeleteFile { get; }
        bool CanDeactivateCase { get; }
        bool CanChangeTEAData { get; }
        bool CanRequestMassMail { get; }
        bool CanManageDataloads { get; }
        bool CanImportHolds { get; }
        bool CanSeeOthersEFilingsInTheMasterList { get; }
        bool CanEditAccountTaxes { get; }
        bool CanImpersonatePermissions { get; }
    }
}