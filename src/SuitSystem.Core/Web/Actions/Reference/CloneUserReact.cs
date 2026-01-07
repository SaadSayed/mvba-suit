using System;
using System.Collections.Generic;

using JetBrains.Annotations;

using MediatR;

using MvbaMapper;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Reference.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class CloneUserReact : RequestHandler<CloneUserReact.Request, ReactResponseModel<UserReactModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public CloneUserReact(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private ReactResponseModel<UserReactModel> Clone(User user, Request userModel)
        {
            // user login changed, automatically create a new user then alias this one.  Make no other changes to this one.
            var request = userModel.MapTo<CreateUserReact.Request>();

            var newUserModel = _mediator.Send(request).Result;
            if (!newUserModel.Alert.IsSuccess())
            {
                return new ReactResponseModel<UserReactModel>
                {
                    Alert = newUserModel.Alert
                };
            }

            user.Alias = userModel.LoginName;
            user.Active = false;

            var alert = _mediator.SaveToSqlServer(user);
            if (!alert.IsSuccess())
            {
                return new ReactResponseModel<UserReactModel>(null, alert.BuildAlert<User>(Operation.Save));
            }

            if (request.IsSuitLegalAssistant)
            {
                var legalAssistant = _mediator.TryGetLegalAssistant(user.Key);
                if (!(legalAssistant is null))
                {
                    legalAssistant.Active = false;
                    legalAssistant.Alias = userModel.LoginName;
                    _mediator.SaveToSqlServer(legalAssistant); // result not checked
                }
            }

            ThreadExtensions.RemoveKey(nameof(MediatorExtensions.TryGetUserAndResolveAlias));
            // ReSharper disable once PossibleNullReferenceException
            var newUser = _mediator.GetUserAndResolveAlias(newUserModel.Item.Id.ToInt32());
            var model = _mediator.Send(new ConvertToUserReactModel.Request(newUser)).Result;

            return new ReactResponseModel<UserReactModel>(model, alert.BuildAlert<User>(Operation.Save));
        }

        protected override ReactResponseModel<UserReactModel> Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new ReactResponseModel<UserReactModel>
                {
                    Alert = alert
                };
            }
            ThreadExtensions.RemoveKey(nameof(MediatorExtensions.TryGetUserAndResolveAlias));
            if (!int.TryParse(request.Id, out var intId))
            {
                return new ReactResponseModel<UserReactModel>
                {
                    Alert = Alert.GetInvalidIdAlert(request.Id)
                };
            }
            var user = _mediator.GetUserAndResolveAlias(intId, false /* may be updating the aliased user */);
            return Clone(user, request);
        }

        [ExportTsInterface, TsIgnoreBase]
        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<ReactResponseModel<UserReactModel>>, IHavePopulateUserFieldsReact
        {
            [TsNotNull, NotNull]
            public string Id { get; set; } = "";
            [TsNotNull, NotNull, ValidationRequireNonEmpty]
            public string OriginalLoginName { get; set; } = "";

            public bool Active { get; set; }
            [TsNotNull]
            public string OfficeKey { get; set; } = "";
            [TsNull]
            public string CourtesyTitleKey { get; set; }
            [TsNotNull]
            public string LoginName { get; set; } = "";
            [TsNull]
            public string Email { get; set; }
            [TsNull]
            public string EFileTexasPassword { get; set; }
            [TsNull]
            public string EFileTexasEmail { get; set; }
            [TsNull]
            public string SignatureEmail { get; set; }
            public bool IsAttorney { get; set; }
            public bool IsSuitLegalAssistant { get; set; }
            public bool IsLitigationLegalAssistant { get; set; }
            public bool CanChangeBankruptcies { get; set; }
            public bool CanChangeFilingStatus { get; set; }
            public bool CanChangeLookupData { get; set; }
            public bool CanChangeBankruptcyLookupData { get; set; }
            public bool CanDeleteFile { get; set; }
            public bool CanRequestMassMail { get; set; }
            public bool CanChangeOtherUserComments { get; set; }
            public bool CanSendLastAction { get; set; }
            public bool CanManageDataloads { get; set; }
            public bool CanImportHolds { get; set; }
            public bool CanSeeOthersEFilingsInTheMasterList { get; set; }
            public bool CanChangeTEAData { get; set; }
            [TsNotNull]
            public string FirstName { get; set; } = "";
            [TsNotNull]
            public string LastName { get; set; } = "";
            [TsNull]
            public string MiddleName { get; set; }
            [TsNull]
            public string NameSuffix { get; set; }
            [TsNull]
            public string Title { get; set; }
            [TsNull]
            public string BarNumber { get; set; }
            [TsNull]
            public string NotaryExpiration { get; set; }
            [TsNull]
            public string SignatureName { get; set; }
            [TsNull]
            public string SignatureFontLetter { get; set; }
            [TsNull]
            public RequestPhoneModel Phone { get; set; }
            [TsNull]
            public string PreferredName { get; set; }
            [TsNull]
            public string Initials { get; set; }
            public bool IsAdmin { get; set; }
            [TsNull]
            public IList<string> DataloadNotificationJurisdictionKeys { get; set; }
            [TsNull]
            public string GenderKey { get; set; }
            [TsNull]
            public string EFileTexasServiceContactGuid { get; set; }
            [TsNull]
            public string EFileTexasGuid { get; set; }
            [TsNull]
            public string EFileTexasServiceContactEmail { get; set; }
            public bool CanDeactivateCase { get; set; }
            public bool CanEditAccountTaxes { get; set; }
            [TsNull]
            public IList<string> SummaryReportJurisdictionKeys { get; set; }
            public bool CanImpersonatePermissions { get; set; }
            public bool CanViewLitigation { get; set; }
            public bool CanChangeLitigation { get; set; }
            public bool IsLitigationAttorney { get; set; }
        }
    }
}