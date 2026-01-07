using System;
using System.Collections.Generic;

using JetBrains.Annotations;

using MediatR;

using MvbaCore.Collections;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.Query;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Actions.Reference.Mediator;
using SuitSystem.Core.Web.Extensions;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class UpdateUserReact : RequestHandler<UpdateUserReact.Request, ReactResponseModel<UserReactModel>>
    {
        private readonly IMediator _mediator;
        private readonly IRepository _repository;

        [System.Diagnostics.DebuggerStepThrough]
        public UpdateUserReact(
            IMediator mediator,
            IRepository repository)
        {
            _mediator = mediator;
            _repository = repository;
        }

        private ReactResponseModel<UserReactModel> Update(User user, IHavePopulateUserFieldsReact request)
        {
            if (!string.IsNullOrEmpty(request.EFileTexasEmail))
            {
                _mediator.GetCacheService().ClearCachedFiles("user_" + (user.EFileTexasEmail ?? "").Replace('@', '_'));
                if (request.EFileTexasEmail != user.EFileTexasEmail)
                {
                    _mediator.GetCacheService().ClearCachedFiles("user_" + (request.EFileTexasEmail ?? "").Replace('@', '_'));
                }
            }

            {
                // ReSharper disable once PossibleNullReferenceException
                var office = _mediator.GetOffice(request.OfficeKey); // checked
                user.Office = office;
            }
            user.CourtesyTitle = request.CourtesyTitleKey; // checked
            user.Active = request.Active;
            user.FirstName = request.FirstName;
            user.MiddleName = request.MiddleName;
            user.LastName = request.LastName;
            user.NameSuffix = request.NameSuffix;
            user.Title = request.Title;
            user.BarNumber = request.BarNumber;

            user.NotaryExpiration = null;
            if (!string.IsNullOrEmpty(request.NotaryExpiration))
            {
                // ReSharper disable once AssignNullToNotNullAttribute
                var date = request.NotaryExpiration.GetDate(); // checked
                user.NotaryExpiration = date;
            }
            user.SignatureName = request.SignatureName;
            user.SignatureFontLetter = request.SignatureFontLetter;
            user.Phone = _mediator.Send(new ConvertToPhone.Request(request.Phone)).Result;
            user.PreferredName = request.PreferredName;
            user.Initials = request.Initials;
//			user.LoginName = userModel.LoginName;  breaks links to this user, don't change it, create a new one
            user.Email = request.Email;
            user.EFileTexasPassword = _mediator.Send(new EncodeUserPassword.Request(user, request.EFileTexasPassword)).Result;
            user.EFileTexasEmail = request.EFileTexasEmail;
            user.IsLitigationLegalAssistant = request.IsLitigationLegalAssistant;

            CreateUserAngular.CopyUserPermissions(user, request);
            _mediator.Send(new ResetUserImpersonatedPermissionsReact.Request()).Wait();

            if (user != _mediator.CurrentUser())
            {
#pragma warning disable 618
                user.IsAdmin = request.IsAdmin && _mediator.CurrentUserPermissions().Actual.IsAdmin;
#pragma warning restore 618
            }

            UpdateDataloadNotificationJurisdictions(request, user);
            UpdateSummaryReportJurisdictions(request, user);

            var notification = _mediator.SaveToSqlServer(user).ToNotification();
            var efilingApi = _mediator.GetEFilingApi();
            _mediator.Send(new AuthenticateEFileTexasUser.Request(user, efilingApi)).Wait();

            var attorneyUser = _mediator.TryGetAttorney(user.Key);
            if (!(attorneyUser is null) || request.IsAttorney)
            {
                if (attorneyUser is null)
                {
                    var aliasUser = _mediator.TryGetUserByAlias(user.Key);
                    if (!(aliasUser is null))
                    {
                        attorneyUser = _mediator.TryGetAttorney(aliasUser.Key);
                    }

                    if (attorneyUser is null)
                    {
                        // changed an existing user into an attorney
                        var updateAttorneyResult = _mediator.Send(new CreateAttorneyReact.Request(null,
                            user.Key,
                            user.LoginName,
                            request.OfficeKey,
                            request.FirstName,
                            request.MiddleName,
                            request.LastName,
                            request.SignatureFontLetter,
                            request.EFileTexasServiceContactGuid,
                            request.EFileTexasGuid,
                            request.EFileTexasServiceContactEmail,
                            request.IsLitigationAttorney,
                            request.GenderKey,
                            request.SignatureEmail,
                            // ReSharper disable AssignNullToNotNullAttribute
                            request.BarNumber,
                            request.Email,
                            request.Initials,
                            request.Phone,
                            request.SignatureName)).Result;

                        if (!updateAttorneyResult.Alert.IsSuccess())
                        {
                            notification.Add(updateAttorneyResult.Alert.ToNotification());
                        }
                    }
                }

                if (!(attorneyUser is null))
                {
                    var updateAttorneyResult = _mediator.Send(new UpdateAttorneyReact.Request(attorneyUser.Key,
                        request.OfficeKey,
                        request.FirstName,
                        request.MiddleName,
                        request.LastName,
                        request.SignatureFontLetter,
                        request.EFileTexasServiceContactGuid,
                        request.EFileTexasGuid,
                        request.EFileTexasServiceContactEmail,
                        request.IsLitigationAttorney,
                        request.GenderKey,
                        request.SignatureEmail,
                        // ReSharper disable AssignNullToNotNullAttribute
                        request.BarNumber,
                        request.Email,
                        request.Initials,
                        request.Phone,
                        request.SignatureName,
                        // ReSharper restore AssignNullToNotNullAttribute
                        user.Active && request.IsAttorney)).Result;

                    if (!updateAttorneyResult.Alert.IsSuccess())
                    {
                        notification.Add(updateAttorneyResult.Alert.ToNotification());
                    }
                }
            }

            var legalAssistant = _mediator.TryGetLegalAssistant(user.Key);
            if (!(legalAssistant is null) || request.IsSuitLegalAssistant)
            {
                if (legalAssistant is null)
                {
                    var createLegalAssistantResult = _mediator.Send(new CreateLegalAssistantReact.Request(
                        null,
                        user.Key,
                        user.LoginName,
                        request.OfficeKey,
                        User.BuildDisplayName(request.FirstName, request.MiddleName, request.LastName),
                        request.Phone,
                        request.SignatureName)).Result;

                    if (!createLegalAssistantResult.Alert.IsSuccess())
                    {
                        notification.Add(createLegalAssistantResult.Alert.ToNotification());
                    }
                }
                else
                {
                    var updateLegalAssistantResult = _mediator.Send(new UpdateLegalAssistantReact.Request(
                        user.Key,
                        request.OfficeKey,
                        User.BuildDisplayName(request.FirstName, request.MiddleName, request.LastName),
                        request.Phone,
                        request.SignatureName,
                        user.Active && request.IsSuitLegalAssistant)).Result;

                    if (!updateLegalAssistantResult.Alert.IsSuccess())
                    {
                        notification.Add(updateLegalAssistantResult.Alert.ToNotification());
                    }
                }
            }

            var alert = notification.BuildAlert<User>(Operation.Save);

            if (!user.Alias.IsNullOrEmpty(true))
            {
                var userLoginName = user.LoginName;
                user = _mediator.TryGetUserAndResolveAlias(userLoginName);
                if (user is null)
                {
                    return new ReactResponseModel<UserReactModel>
                    {
                        Alert = Alert.Failure("Failed to find user (" + userLoginName + ") in the database.", 500)
                    };
                }
            }

            var model = _mediator.Send(new ConvertToUserReactModel.Request(user)).Result;
            return new ReactResponseModel<UserReactModel>(model, alert);
        }

        private void UpdateDataloadNotificationJurisdictions(IHavePopulateUserFieldsReact source, User user)
        {
            var selectedDataloadNotificationJurisdictionKeys = source.DataloadNotificationJurisdictionKeys ?? new List<string>();
            var selectedDataloadNotificationJurisdictions = selectedDataloadNotificationJurisdictionKeys.Count > 0 ? _repository.GetAll(new GetMultipleDomainEntitiesByKey<Jurisdiction>(selectedDataloadNotificationJurisdictionKeys)) : new List<Jurisdiction>();
            var collectionSynchronizer = new CollectionSynchronizer<Jurisdiction>(selectedDataloadNotificationJurisdictions, user.DataloadNotificationJurisdictions);
            collectionSynchronizer.Synchronize();
            collectionSynchronizer.Added.ForEach(user.DataloadNotificationJurisdictions.Add);
            collectionSynchronizer.Removed.ForEach(x => user.DataloadNotificationJurisdictions.Remove(x));
        }

        private void UpdateSummaryReportJurisdictions(IHavePopulateUserFieldsReact source, User user)
        {
            var selectedJurisdictionKeys = source.SummaryReportJurisdictionKeys ?? new List<string>();
            var selectedJurisdictions = selectedJurisdictionKeys.Count > 0 ? _repository.GetAll(new GetMultipleDomainEntitiesByKey<Jurisdiction>(selectedJurisdictionKeys)) : new List<Jurisdiction>();
            var collectionSynchronizer = new CollectionSynchronizer<Jurisdiction>(selectedJurisdictions, user.SummaryReportJurisdictions);
            collectionSynchronizer.Synchronize();
            collectionSynchronizer.Added.ForEach(user.SummaryReportJurisdictions.Add);
            collectionSynchronizer.Removed.ForEach(x => user.SummaryReportJurisdictions.Remove(x));
        }

        protected override ReactResponseModel<UserReactModel> Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new ReactResponseModel<UserReactModel>(null, alert);
            }
            ThreadExtensions.RemoveKey(nameof(MediatorExtensions.TryGetUserAndResolveAlias));

            if (!int.TryParse(request.Id, out var intId))
            {
                return new ReactResponseModel<UserReactModel>(null, Alert.GetInvalidIdAlert(request.Id));
            }
            var user = _mediator.TryGetUserAndResolveAlias(intId, false /* may be updating the aliased user */);
            if (user is null)
            {
                return new ReactResponseModel<UserReactModel>(null, Alert.GetIdInvalidForTypeAlert<User>(request.Id));
            }

            return Update(user, request);
        }

        [ExportTsInterface, TsIgnoreBase]
        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<ReactResponseModel<UserReactModel>>, IHavePopulateUserFieldsReact
        {
            [TsNull]
            public string EFileTexasEmail { get; set; }
            [TsNotNull]
            public string OfficeKey { get; set; } = "";
            [TsNull]
            public string CourtesyTitleKey { get; set; }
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
            public RequestPhoneModel Phone { get; set; }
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
            public string GenderKey { get; set; }
            [TsNull]
            public string SignatureEmail { get; set; }
            [TsNull]
            public string EFileTexasServiceContactGuid { get; set; }
            [TsNull]
            public string EFileTexasGuid { get; set; }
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
            [TsNull]
            public IList<string> DataloadNotificationJurisdictionKeys { get; set; }
            [TsNull]
            public IList<string> SummaryReportJurisdictionKeys { get; set; }
            public bool IsLitigationAttorney { get; set; }
            [TsNotNull, NotNull]
            public string Id { get; set; } = "";
        }
    }
}