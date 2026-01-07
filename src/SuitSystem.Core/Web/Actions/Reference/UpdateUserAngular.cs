using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaCore.Collections;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Domain.Query;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Models;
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
    public sealed class UpdateUserAngular : RequestHandler<UpdateUserAngular.Request, AngularResponseModel<UserAngularModel>>
    {
        private readonly IMediator _mediator;
        private readonly IRepository _repository;

        [System.Diagnostics.DebuggerStepThrough]
        public UpdateUserAngular(
            IMediator mediator,
            IRepository repository)
        {
            _mediator = mediator;
            _repository = repository;
        }

        private AngularResponseModel<UserAngularModel> Update(User user, IHavePopulateUserFieldsAngular request)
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
                var office = _mediator.GetOffice(request.Office.SelectedValue.Key); // checked
                user.Office = office;
            }
            user.CourtesyTitle = request.CourtesyTitle?.SelectedValue?.Key;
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
            _mediator.Send(new ResetUserImpersonatedPermissionsAngular.Request()).Wait();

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
                        attorneyUser = new Attorney { Key = user.Key };
                    }
                }

                attorneyUser.IsLitigationAttorney = request.IsLitigationAttorney;
                attorneyUser.Active = user.Active && request.IsAttorney;
                attorneyUser.BarNumber = user.BarNumber;
                attorneyUser.EmailAddress = user.Email;
                attorneyUser.Initials = user.Initials;
                attorneyUser.LoginName = user.LoginName;
                attorneyUser.Name = user.DisplayName;
                attorneyUser.Phone = user.Phone;
                attorneyUser.Signature = user.SignatureName;
                attorneyUser.SignatureFont = user.SignatureFontLetter;
                attorneyUser.SignatureEmail = request.SignatureEmail;
                attorneyUser.Gender = Gender.GetFor(request.Gender.SelectedValue?.Key);
                attorneyUser.EFileTexasServiceContactGuid = request.EFileTexasServiceContactGuid;
                attorneyUser.EFileTexasServiceContactEmail = request.EFileTexasServiceContactEmail;
                attorneyUser.EFileTexasGuid = request.EFileTexasGuid.SelectedValue?.Key;
                attorneyUser.CourtesyTitle = attorneyUser.Gender == Gender.Male ? "Mr." : "Ms.";
                // ReSharper disable once AssignNullToNotNullAttribute
                attorneyUser.Office = user.Office;

                var attorneyNotification = _mediator.SaveToSqlServer(attorneyUser);
                notification.Add(attorneyNotification.ToNotification());
            }

            var legalAssistant = _mediator.TryGetLegalAssistant(user.Key);
            if (!(legalAssistant is null) || request.IsSuitLegalAssistant)
            {
                if (legalAssistant is null)
                {
                    legalAssistant = new LegalAssistant { Key = user.Key };
                }

                legalAssistant.Active = user.Active && request.IsSuitLegalAssistant;
                legalAssistant.LoginName = user.LoginName;
                legalAssistant.Name = user.DisplayName;
                if (!(user.Office is null))
                {
                    legalAssistant.Office = user.Office;
                }

                legalAssistant.Phone = user.Phone;
                legalAssistant.Signature = user.SignatureName;
                // ReSharper disable once AssignNullToNotNullAttribute
                legalAssistant.Office = user.Office;

                var legalAssistantNotification = _mediator.SaveToSqlServer(legalAssistant);
                notification.Add(legalAssistantNotification.ToNotification());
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

        private void UpdateDataloadNotificationJurisdictions(IHavePopulateUserFieldsAngular source, User user)
        {
            var selectedValueWithKeys = source.DataloadNotificationJurisdictions.SelectedValues ?? new List<SelectedValueWithKey>();
            var selectedDataloadNotificationJurisdictionKeys = selectedValueWithKeys.Select(x => x.Key).ToList();
            var selectedDataloadNotificationJurisdictions = selectedDataloadNotificationJurisdictionKeys.Count > 0 ? _repository.GetAll(new GetMultipleDomainEntitiesByKey<Jurisdiction>(selectedDataloadNotificationJurisdictionKeys)) : new List<Jurisdiction>();
            var collectionSynchronizer = new CollectionSynchronizer<Jurisdiction>(selectedDataloadNotificationJurisdictions, user.DataloadNotificationJurisdictions);
            collectionSynchronizer.Synchronize();
            collectionSynchronizer.Added.ForEach(user.DataloadNotificationJurisdictions.Add);
            collectionSynchronizer.Removed.ForEach(x => user.DataloadNotificationJurisdictions.Remove(x));
        }

        private void UpdateSummaryReportJurisdictions(IHavePopulateUserFieldsAngular source, User user)
        {
            var selectedValueWithKeys = source.SummaryReportJurisdictions.SelectedValues ?? new List<SelectedValueWithKey>();
            var selectedJurisdictionKeys = selectedValueWithKeys.Select(x => x.Key).ToList();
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
            ThreadExtensions.RemoveKey(nameof(MediatorExtensions.TryGetUserAndResolveAlias));

            if (!int.TryParse(request.Id, out var intId))
            {
                return new AngularResponseModel<UserAngularModel>(null, Alert.GetInvalidIdAlert(request.Id));
            }
            var user = _mediator.TryGetUserAndResolveAlias(intId, false /* may be updating the aliased user */);
            if (user is null)
            {
                return new AngularResponseModel<UserAngularModel>(null, Alert.GetIdInvalidForTypeAlert<User>(request.Id));
            }

            return Update(user, request);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<AngularResponseModel<UserAngularModel>>, IHavePopulateUserFieldsAngular
        {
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
            [TsNotNull, NotNull]
            public string Id { get; set; } = "";
        }
    }
}