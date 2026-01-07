using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaCore;
using MvbaCore.Collections;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Domain.Query;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Actions.Reference.Mediator;
using SuitSystem.Core.Web.Extensions;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

using IEnumerableTExtensions = System.Collections.Generic.IEnumerableTExtensions;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class CreateUserAngular : RequestHandler<CreateUserAngular.Request, AngularResponseModel<UserAngularModel>>
    {
        private readonly IMediator _mediator;
        private readonly IRepository _repository;

        [System.Diagnostics.DebuggerStepThrough]
        public CreateUserAngular(
            IMediator mediator,
            IRepository repository)
        {
            _mediator = mediator;
            _repository = repository;
        }

        private AngularResponseModel<UserAngularModel> Save(Request request)
        {
            var userKey = User.CreateKey(request.LoginName);
            if (userKey is null)
            {
                return new AngularResponseModel<UserAngularModel>
                {
                    Alert = Notification.ErrorFor("LoginName is required").BuildAlert<User>(Operation.Save)
                };
            }

            var userCache = _mediator.CreateUserCache(false);
            var user = userCache.TryGet(userKey);
            if (!(user is null))
            {
                return new AngularResponseModel<UserAngularModel> { Alert = Alert.Failure(user.DisplayName + " already has login " + userKey) };
            }

            user = new User { Key = userKey, Active = true };

            if (!IEnumerableTExtensions.IsNullOrEmpty(request.EFileTexasEmail))
            {
                _mediator.GetCacheService().ClearCachedFiles("user_" + (user.EFileTexasEmail ?? "").Replace('@', '_'));
                if (request.EFileTexasEmail != user.EFileTexasEmail)
                {
                    _mediator.GetCacheService().ClearCachedFiles("user_" + (request.EFileTexasEmail ?? "").Replace('@', '_'));
                }
            }

            {
                // ReSharper disable once PossibleNullReferenceException
                var office = _mediator.GetOffice(request.Office.SelectedValue.Key); // checked
                user.Office = office;
            }

            user.CourtesyTitle = request.CourtesyTitle?.SelectedValue?.Key;
            user.FirstName = request.FirstName;
            user.MiddleName = request.MiddleName;
            user.LastName = request.LastName;
            user.NameSuffix = request.NameSuffix;
            user.Title = request.Title;
            user.BarNumber = request.BarNumber;
            if (!string.IsNullOrEmpty(request.NotaryExpiration))
            {
                var (date,dateAlert) = request.NotaryExpiration.TryGetDateOrAlert("Notary Expiration");
                if (!date.HasValue)
                {
                    return new AngularResponseModel<UserAngularModel>(null, dateAlert);
                }
                user.NotaryExpiration = date;
            }

            user.SignatureName = request.SignatureName;
            user.SignatureFontLetter = request.SignatureFontLetter;
            user.Phone = _mediator.Send(new ConvertToPhone.Request(request.Phone)).Result;
            user.PreferredName = request.PreferredName;
            user.Initials = request.Initials;
            user.LoginName = request.LoginName;
            user.Email = request.Email;
            user.EFileTexasEmail = request.EFileTexasEmail;
            user.IsLitigationLegalAssistant = request.IsLitigationLegalAssistant;

            CopyUserPermissions(user, request);

            if (user != _mediator.CurrentUser())
            {
#pragma warning disable 618
                user.IsAdmin = request.IsAdmin && _mediator.CurrentUserPermissions().Actual.IsAdmin;
#pragma warning restore 618
            }

            UpdateDataloadNotificationJurisdictions(request, user);
            UpdateSummaryReportJurisdictions(request, user);

            var notification = Notification.Empty;
            notification.Add(_mediator.SaveToSqlServer(user).ToNotification());
            if (notification.IsValid && !string.IsNullOrEmpty(request.EFileTexasPassword))
            {
                // uses user id to encode password so save again
                user.EFileTexasPassword = _mediator.Send(new EncodeUserPassword.Request(user, request.EFileTexasPassword)).Result;
                notification = _mediator.SaveToSqlServer(user).ToNotification();
            }

            var efilingApi = _mediator.GetEFilingApi();
            _mediator.Send(new AuthenticateEFileTexasUser.Request(user, efilingApi)).Wait();
            if (notification.IsValid)
            {
                var clonedUser = userCache.Get(user.Id);
                if (request.IsAttorney)
                {
                    var attorneyUser = _mediator.TryGetAttorney(clonedUser.Key ?? user.Key);
                    // ReSharper disable once ConvertIfStatementToNullCoalescingExpression
                    if (attorneyUser is null)
                    {
                        attorneyUser = _mediator.TryGetAttorney(userKey) ?? new Attorney();
                    }

                    attorneyUser.IsLitigationAttorney = request.IsLitigationAttorney;
                    attorneyUser.Key = user.Key; // important when cloning user
                    attorneyUser.Active = user.Active;
                    attorneyUser.BarNumber = user.BarNumber;
                    attorneyUser.CourtesyTitle = user.CourtesyTitle;
                    attorneyUser.EmailAddress = user.Email;
                    attorneyUser.Initials = user.Initials;
                    attorneyUser.LoginName = user.LoginName;
                    attorneyUser.Name = user.DisplayName;
                    attorneyUser.Phone = user.Phone;
                    attorneyUser.Signature = user.SignatureName;
                    attorneyUser.SignatureFont = user.SignatureFontLetter;
                    attorneyUser.Gender = Gender.GetFor(request.Gender.SelectedValue?.Key);
                    attorneyUser.SignatureEmail = request.SignatureEmail;
                    attorneyUser.EFileTexasServiceContactGuid = request.EFileTexasServiceContactGuid;
                    attorneyUser.EFileTexasGuid = request.EFileTexasGuid.SelectedValue?.Key;
                    attorneyUser.EFileTexasServiceContactEmail = request.EFileTexasServiceContactEmail;
                    if (!(user.Office is null))
                    {
                        attorneyUser.Office = user.Office;
                    }

                    attorneyUser.CourtesyTitle = attorneyUser.Gender == Gender.Male ? "Mr." : "Ms.";

                    var attorneyAlert = _mediator.SaveToSqlServer(attorneyUser);
                    notification.Add(attorneyAlert.ToNotification());
                }

                if (request.IsSuitLegalAssistant)
                {
                    var legalAssistant = _mediator.TryGetLegalAssistant(clonedUser.Key ?? user.Key) ?? new LegalAssistant();
                    legalAssistant.Key = user.Key; // important when cloning user
                    legalAssistant.Active = user.Active;
                    legalAssistant.LoginName = user.LoginName;
                    legalAssistant.Name = user.DisplayName;
                    legalAssistant.Phone = user.Phone;
                    legalAssistant.Signature = user.SignatureName;
                    if (!(user.Office is null))
                    {
                        legalAssistant.Office = user.Office;
                    }

                    var legalAssistantAlert = _mediator.SaveToSqlServer(legalAssistant);
                    notification.Add(legalAssistantAlert.ToNotification());
                }
            }

            var alert = notification.BuildAlert<User>(Operation.Save);

            if (!user.Alias.IsNullOrEmpty(true))
            {
                var userLoginName = user.LoginName;
                user = _mediator.TryGetUserAndResolveAlias(userLoginName);
                if (user is null)
                {
                    return new AngularResponseModel<UserAngularModel>
                    {
                        Alert = Alert.Failure("Failed to find user (" + userLoginName + ") in the database.", 500)
                    };
                }
            }

            var model = _mediator.Send(new ConvertToUserAngularModel.Request(user)).Result;
            return new AngularResponseModel<UserAngularModel>(model, alert);
        }

        public static void CopyUserPermissions(User user, IHaveUserPermissions userModel)
        {
#pragma warning disable 618
            user.CanChangeBankruptcies = userModel.CanChangeBankruptcies;
            user.CanChangeFilingStatus = userModel.CanChangeFilingStatus;
            user.CanChangeOtherUserComments = userModel.CanChangeOtherUserComments;
            user.CanSendLastAction = userModel.CanSendLastAction;
            user.CanChangeLookupData = userModel.CanChangeLookupData;
            user.CanChangeBankruptcyLookupData = userModel.CanChangeBankruptcyLookupData;
            user.CanDeleteFile = userModel.CanDeleteFile;
            user.CanDeactivateCase = userModel.CanDeactivateCase;
            user.CanChangeTEAData = userModel.CanChangeTEAData;
            user.CanRequestMassMail = userModel.CanRequestMassMail;
            user.CanManageDataloads = userModel.CanManageDataloads;
            user.CanImportHolds = userModel.CanImportHolds;
            user.CanSeeOthersEFilingsInTheMasterList = userModel.CanSeeOthersEFilingsInTheMasterList;
            user.CanEditAccountTaxes = userModel.CanEditAccountTaxes;
            user.CanImpersonatePermissions = userModel.CanImpersonatePermissions;
#pragma warning restore 618
        }

        private void UpdateDataloadNotificationJurisdictions(IHavePopulateUserFieldsAngular source, User user)
        {
            var selectedDataloadNotificationJurisdictionKeys = source.DataloadNotificationJurisdictions.SelectedValues.Select(x => x.Key).ToList();
            var selectedDataloadNotificationJurisdictions = selectedDataloadNotificationJurisdictionKeys.Count > 0 ? _repository.GetAll(new GetMultipleDomainEntitiesByKey<Jurisdiction>(selectedDataloadNotificationJurisdictionKeys)) : new List<Jurisdiction>();
            var collectionSynchronizer = new CollectionSynchronizer<Jurisdiction>(selectedDataloadNotificationJurisdictions, user.DataloadNotificationJurisdictions);
            collectionSynchronizer.Synchronize();
            collectionSynchronizer.Added.ForEach(user.DataloadNotificationJurisdictions.Add);
            collectionSynchronizer.Removed.ForEach(x => user.DataloadNotificationJurisdictions.Remove(x));
        }

        private void UpdateSummaryReportJurisdictions(IHavePopulateUserFieldsAngular source, User user)
        {
            var selectedJurisdictionKeys = source.SummaryReportJurisdictions.SelectedValues.Select(x => x.Key).ToList();
            var selectedJurisdictions = selectedJurisdictionKeys.Count > 0 ? _repository.GetAll(new GetMultipleDomainEntitiesByKey<Jurisdiction>(selectedJurisdictionKeys)) : new List<Jurisdiction>();
            var collectionSynchronizer = new CollectionSynchronizer<Jurisdiction>(selectedJurisdictions, user.SummaryReportJurisdictions);
            collectionSynchronizer.Synchronize();
            collectionSynchronizer.Added.ForEach(user.SummaryReportJurisdictions.Add);
            collectionSynchronizer.Removed.ForEach(x => user.SummaryReportJurisdictions.Remove(x));
        }

        protected override AngularResponseModel<UserAngularModel> Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new AngularResponseModel<UserAngularModel>(null, alert);
            }
            return Save(request);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<AngularResponseModel<UserAngularModel>>, IHavePopulateUserFieldsAngular
        {
            [TsNotNull]
            public string LoginName { get; set; } = "";
            [TsNull]
            public string EFileTexasEmail { get; set; }
            [TsNotNull]
            public DropDownListRequestModelHavingSelectedValueWithKey Office { get; set; } = new DropDownListRequestModelHavingSelectedValueWithKey();
            [TsNull]
            public DropDownListRequestModelHavingSelectedValueWithKey CourtesyTitle { get; set; } = new DropDownListRequestModelHavingSelectedValueWithKey();
            public bool Active { get; set; }
            [TsNotNull]
            public string FirstName { get; set; } = "";
            [TsNull]
            public string MiddleName { get; set; }
            [TsNotNull]
            public string LastName { get; set; } = "";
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
            public AngularPhoneModel Phone { get; set; }
            [TsNull]
            public string PreferredName { get; set; }
            [TsNull]
            public string Initials { get; set; }
            [TsNull]
            public string Email { get; set; }
            [TsNull]
            public string EFileTexasPassword { get; set; }
            public bool IsLitigationLegalAssistant { get; set; }
            public bool IsAdmin { get; set; }
            public bool IsAttorney { get; set; }
            [TsNull]
            public DropDownListRequestModelHavingSelectedValueWithKey Gender { get; set; } = new DropDownListRequestModelHavingSelectedValueWithKey();
            [TsNull]
            public string SignatureEmail { get; set; }
            [TsNull]
            public string EFileTexasServiceContactGuid { get; set; }
            [TsNull]
            public DropDownListRequestModelHavingSelectedValueWithKey EFileTexasGuid { get; set; } = new DropDownListRequestModelHavingSelectedValueWithKey();
            [TsNull]
            public string EFileTexasServiceContactEmail { get; set; }
            public bool IsSuitLegalAssistant { get; set; }
            public bool CanChangeBankruptcies { get; set; }
            public bool CanChangeFilingStatus { get; set; }
            public bool CanChangeOtherUserComments { get; set; }
            public bool CanSendLastAction { get; set; }
            public bool CanChangeLookupData { get; set; }
            public bool CanChangeBankruptcyLookupData { get; set; }
            public bool CanDeleteFile { get; set; }
            public bool CanDeactivateCase { get; set; }
            public bool CanChangeTEAData { get; set; }
            public bool CanRequestMassMail { get; set; }
            public bool CanManageDataloads { get; set; }
            public bool CanImportHolds { get; set; }
            public bool CanSeeOthersEFilingsInTheMasterList { get; set; }
            public bool CanEditAccountTaxes { get; set; }
            public bool CanImpersonatePermissions { get; set; }
            public bool CanViewLitigation { get; set; }
            public bool CanChangeLitigation { get; set; }
            [TsNotNull]
            public MultiSelectRequestModelHavingSelectedValuesWithKey DataloadNotificationJurisdictions { get; set; } = new MultiSelectRequestModelHavingSelectedValuesWithKey();
            [TsNotNull]
            public MultiSelectRequestModelHavingSelectedValuesWithKey SummaryReportJurisdictions { get; set; } = new MultiSelectRequestModelHavingSelectedValuesWithKey();
            public bool IsLitigationAttorney { get; set; }
        }
    }
}