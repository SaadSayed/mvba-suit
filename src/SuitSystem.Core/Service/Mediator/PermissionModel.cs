using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Service.Mediator
{
    [ExportTsInterface, TsIgnoreBase]
    public class PermissionModel : IHaveAlert
	{
		public bool ToChangeBankruptcies { get; set; }
		public bool ToChangeFilingStatus { get; set; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		public bool ToEFile { get; set; }
		public bool ToChangeLookupData { get; set; }
		public bool ToChangeBankruptcyLookupData { get; set; }
		public bool ToDeactivateCase { get; set; }
		public bool ToChangeOthersComments { get; set; }
		public bool ToDeleteUploadedFiles { get; set; }
		public bool ToSaveTeaData { get; set; }
		public bool ToSeeOthersEFilingsInTheMasterList { get; set; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		public bool ToUploadStampedDocuments { get; set; }
		public bool ToChangeBTotalsBuckets { get; set; }
		public bool IsAdmin { get; set; }
		public bool ToRequestMassMail { get; set; }
		public bool ToManageDataloads { get; set; }
		public bool ToImportHolds { get; set; }
		public bool ToEditAccountTaxes { get; set; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		public bool ToSendLastAction { get; set; }
		public RavenUserImpersonationPermission Actual { get; set; }
		public Alert Alert { get; set; } = Alert.Success("");
        public bool CanImpersonatePermissions { get; set; }
	}

    [ExportTsInterface, TsIgnoreBase]
    public class PermissionReactModel
	{
		public bool ToChangeBankruptcies { get; set; }
		public bool ToChangeFilingStatus { get; set; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		public bool ToEFile { get; set; }
		public bool ToChangeLookupData { get; set; }
		public bool ToChangeBankruptcyLookupData { get; set; }
		public bool ToDeactivateCase { get; set; }
		public bool ToChangeOthersComments { get; set; }
		public bool ToDeleteUploadedFiles { get; set; }
		public bool ToSaveTeaData { get; set; }
		public bool ToSeeOthersEFilingsInTheMasterList { get; set; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		public bool ToUploadStampedDocuments { get; set; }
		public bool ToChangeBTotalsBuckets { get; set; }
		public bool IsAdmin { get; set; }
		public bool ToRequestMassMail { get; set; }
		public bool ToManageDataloads { get; set; }
		public bool ToImportHolds { get; set; }
		public bool ToEditAccountTaxes { get; set; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		public bool ToSendLastAction { get; set; }
		public RavenUserImpersonationPermission Actual { get; set; }
        public bool CanImpersonatePermissions { get; set; }
	}
}