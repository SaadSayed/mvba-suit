using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Service.Mediator;

namespace SuitSystem.Core.Web.Actions.Reference.Mediator
{
    [UsedImplicitly]
    public sealed class GetUserPermissionsReact : RequestHandler<GetUserPermissionsReact.Request, PermissionReactModel>
    {
        private readonly IMediator _mediator;
        private readonly IRavenDbRepository _ravenDbRepository;

        [System.Diagnostics.DebuggerStepThrough]
        public GetUserPermissionsReact(
            IMediator mediator,
            IRavenDbRepository ravenDbRepository)
        {
            _mediator = mediator;
            _ravenDbRepository = ravenDbRepository;
        }

        private PermissionReactModel GetPermissions(User user)
        {
            var actualPermissions = ConvertToRavenUserImpersonationPermission(user);
            var ravenPermission = _ravenDbRepository.Get<RavenUserImpersonationPermission>(user.LoginName) ?? actualPermissions;

            var permission = new PermissionReactModel
            {
                // alphabetical please
                IsAdmin = ravenPermission.IsAdmin,
                ToChangeBankruptcies = ravenPermission.CanChangeBankruptcies,
                ToChangeBTotalsBuckets = ravenPermission.CanChangeBTotalsBuckets,
                ToChangeFilingStatus = ravenPermission.CanChangeFilingStatus,
                ToChangeLookupData = ravenPermission.CanChangeLookupData,
                ToChangeBankruptcyLookupData = ravenPermission.CanChangeBankruptcyLookupData,
                ToChangeOthersComments = ravenPermission.CanChangeOthersComments,
                ToDeactivateCase = ravenPermission.CanDeactivateCase,
                ToDeleteUploadedFiles = ravenPermission.CanDeleteUploadedFiles,
                ToEFile = ravenPermission.CanEFile,
                ToEditAccountTaxes = ravenPermission.CanEditAccountTaxes,
                ToImportHolds = ravenPermission.CanImportHolds,
                ToManageDataloads = ravenPermission.CanManageDataloads,
                ToRequestMassMail = ravenPermission.CanRequestMassMail,
                ToSaveTeaData = ravenPermission.CanSaveTeaData,
                ToSeeOthersEFilingsInTheMasterList = ravenPermission.CanSeeOthersEFilingsInTheMasterList,
                ToSendLastAction = ravenPermission.CanSendLastAction,
                ToUploadStampedDocuments = ravenPermission.CanUploadStampedDocuments,
                Actual = actualPermissions
            };
            permission.CanImpersonatePermissions = permission.Actual.CanImpersonatePermissions;
            return permission;
        }

        public static RavenUserImpersonationPermission ConvertToRavenUserImpersonationPermission(User user)
        {
            var ravenPermission = new RavenUserImpersonationPermission
            {
                // alphabetical please
#pragma warning disable 618
                IsAdmin = user.IsAdmin,
                CanChangeBankruptcies = user.CanChangeBankruptcies || user.IsAdmin,
                CanChangeBTotalsBuckets = user.IsAdmin,
                CanChangeFilingStatus = user.CanChangeFilingStatus || user.IsAdmin,
                CanChangeLookupData = user.CanChangeLookupData || user.IsAdmin,
                CanChangeBankruptcyLookupData = user.CanChangeBankruptcyLookupData || user.IsAdmin,
                CanChangeOthersComments = user.CanChangeOtherUserComments || user.IsAdmin,
                CanDeactivateCase = user.CanDeactivateCase || user.IsAdmin,
                CanDeleteUploadedFiles = user.CanDeleteFile || user.IsAdmin,
                CanEFile = !string.IsNullOrEmpty(user.EFileTexasEmail),
                CanEditAccountTaxes = user.CanEditAccountTaxes || user.IsAdmin,
                CanImpersonatePermissions = user.CanImpersonatePermissions || user.IsAdmin,
                CanImportHolds = user.CanImportHolds || user.IsAdmin,
                CanManageDataloads = user.CanManageDataloads || user.IsAdmin,
                CanRequestMassMail = user.CanRequestMassMail || user.IsAdmin,
                CanSaveTeaData = user.CanChangeTEAData || user.IsAdmin,
                CanSeeOthersEFilingsInTheMasterList = user.CanSeeOthersEFilingsInTheMasterList || user.IsAdmin,
                CanSendLastAction = user.CanSendLastAction || user.IsAdmin,
                CanUploadStampedDocuments = user.IsAdmin,
                LoginName = user.LoginName
            };
#pragma warning restore 618
            return ravenPermission;
        }

        protected override PermissionReactModel Handle(Request request)
        {
            return GetPermissions(request.User ?? _mediator.CurrentUser());
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<PermissionReactModel>
        {
            public Request(User user = null)
            {
                User = user;
            }

            public User User { get; }
        }
    }
}