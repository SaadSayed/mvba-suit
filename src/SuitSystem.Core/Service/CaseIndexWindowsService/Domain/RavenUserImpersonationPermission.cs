using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Messaging;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Service.CaseIndexWindowsService.Domain
{
    [ExportTsInterface, TsIgnoreBase]
    [RavenDbCollectionName("UserImpersonationPermission")]
	public class RavenUserImpersonationPermission : IHaveStringId
	{
		public bool CanChangeBankruptcies { get; set; }
		public bool CanChangeFilingStatus { get; set; }
		public bool CanEFile { get; set; }
		public bool CanChangeLookupData { get; set; }
		public bool CanChangeBankruptcyLookupData { get; set; }
		public bool CanDeactivateCase { get; set; }
		public bool CanChangeOthersComments { get; set; }
		public bool CanDeleteUploadedFiles { get; set; }
		public bool CanSaveTeaData { get; set; }
		public bool CanSeeOthersEFilingsInTheMasterList { get; set; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		public bool CanUploadStampedDocuments { get; set; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		public bool CanChangeBTotalsBuckets { get; set; }
		public bool IsAdmin { get; set; }
		public bool CanRequestMassMail { get; set; }
		public bool CanManageDataloads { get; set; }
		public bool CanImportHolds { get; set; }
		public bool CanEditAccountTaxes { get; set; }
		public bool CanSendLastAction { get; set; }
		public bool CanImpersonatePermissions { get; set; }

		public string LoginName { get; set; }
		public string Id => LoginName.ToFullyQualifiedRavenDbId<RavenUserImpersonationPermission>();
	}
}