using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaMapper;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Models;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Service.eFileTexas;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Core.Web.Actions.Reference.Mediator;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
    public sealed class ConvertToUserAngularModel : RequestHandler<ConvertToUserAngularModel.Request, UserAngularModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public ConvertToUserAngularModel(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private UserAngularModel Convert([NotNull] User user, bool resolveAliasFirst)
        {
            if (resolveAliasFirst &&
                !user.Alias.IsNullOrEmpty(true))
            {
                var userLoginName = user.LoginName;
                user = _mediator.TryGetUserAndResolveAlias(userLoginName);
                if (user is null)
                {
                    return new UserAngularModel
                    {
                        Alert = Alert.Failure("Failed to find user (" + userLoginName + ") in the database.", 500)
                    };
                }
            }

            var model = user.MapTo<UserAngularModel>();
            model.Id = user.Id.ToString();
            model.Name = user.DisplayName;
            model.FirstName = user.FirstName;
            model.MiddleName = user.MiddleName;
            model.LastName = user.LastName;
            model.PreferredName = user.PreferredName;
            model.Initials = user.Initials;
            // ReSharper disable once ConditionIsAlwaysTrueOrFalse
            if (!(user.Office is null)) // can be null on new user only
            {
                model.Address = _mediator.Send(new ConvertToAngularUsAddressModel.Request(user.Office.MailingAddress)).Result;
            }

            model.Gender = new SemanticDropDownListModel
            {
                Values = Gender.GetAll().Select(GetGenderDropDownList.GetItem).ToList(),
            };

            var allActiveJurisdictions = _mediator.GetJurisdictionsForTaxCollectionThatAreActiveOrderedByContractSortName().Select(x => GetJurisdictionsForTaxCollectionThatAreActiveDropDownList.GetItem(x)).ToList();

            model.SummaryReportJurisdictions = new MultiSelectModel
            {
                Values = allActiveJurisdictions,
                SelectedValues = GetActiveSummaryReportJurisdictionsForRecipientOrderedByContractSortName(user).Select(x => GetJurisdictionsForTaxCollectionThatAreActiveDropDownList.GetItem(x)).ToList()
            };
            model.DataloadNotificationJurisdictions = new MultiSelectModel
            {
                Values = allActiveJurisdictions,
                SelectedValues = GetActiveDataloadNotificationJurisdictionsForRecipientOrderedByContractSortName(user).Select(x => GetJurisdictionsForTaxCollectionThatAreActiveDropDownList.GetItem(x)).ToList()
            };

            model.CourtesyTitle = _mediator.Send(new GetCourtesyTitleTypesDropDownList.Request()).Result;
            if (!user.CourtesyTitle.IsNullOrEmpty(true))
            {
                model.CourtesyTitle.SelectedValue = model.CourtesyTitle.Values.First(x => x.Key == user.CourtesyTitle || x.Value == user.CourtesyTitle);
            }

            model.Office = _mediator.Send(new GetOfficesDropDownList.Request(user.Office)).Result;

            model.Phone = _mediator.Send(new ConvertToAngularPhoneModel.Request(user.Phone)).Result;
            var legalAssistant = _mediator.TryGetLegalAssistant(user.Key);
            model.IsSuitLegalAssistant = !(legalAssistant is null) && legalAssistant.Active;
            model.IsLitigationLegalAssistant = user.IsLitigationLegalAssistant;

            var attorney = _mediator.TryGetAttorneyResolveAlias(user.Key);
            model.EFileTexasGuid = new DropDownListModel();

            if (!(attorney is null))
            {
                model.SignatureName = attorney.Signature;
                model.SignatureEmail = attorney.SignatureEmail;
                model.IsAttorney = attorney.Active;
                model.IsLitigationAttorney = model.IsAttorney && attorney.IsLitigationAttorney;
                model.EFileTexasServiceContactEmail = attorney.EFileTexasServiceContactEmail;
                model.EFileTexasServiceContactGuid = attorney.EFileTexasServiceContactGuid;

                var firmAttorneys = _mediator.Send(new GetEFileTexasFirmAttorneys.Request()).Result;
                var attorneys = firmAttorneys.Item2.IsValid ? firmAttorneys.Item1.ToList() : new List<EFileTexasAttorneyModel>();

                var selectedAttorney = attorneys.FirstOrDefault(x => x.Id == attorney.EFileTexasGuid);
                model.EFileTexasGuid.Values = attorneys.Select(x => new KeyValue(x.Id, ConvertToAttorneyAngularModel.GetDisplayName(x))).ToList();
                model.EFileTexasGuid.SelectedValue = selectedAttorney is null ? null : new KeyValue(selectedAttorney.Id, ConvertToAttorneyAngularModel.GetDisplayName(selectedAttorney));
                model.AttorneyId = attorney.Id.ToString();
                model.Gender.SelectedValue = new DropDownListItemModel(attorney.Gender.Key, attorney.Gender.Description);
            }

            model.OriginalLoginName = model.LoginName;
            model.EFileTexasPassword = _mediator.Send(new DecodeUserPassword.Request(user, user.EFileTexasPassword)).Result;

            return model;
        }

        private IEnumerable<Jurisdiction> GetActiveDataloadNotificationJurisdictionsForRecipientOrderedByContractSortName(User user)
        {
            var dataloadNotificationJurisdictions = user.DataloadNotificationJurisdictions.Select(x => x.Id).ToHashSet();
            return _mediator.Send(new GetJurisdictionsForTaxCollectionThatAreActiveOrderedByContractSortName.Request()).Result
                .Where(x => dataloadNotificationJurisdictions.Contains(x.Id));
        }

        private IEnumerable<Jurisdiction> GetActiveSummaryReportJurisdictionsForRecipientOrderedByContractSortName(User user)
        {
            var summaryReportJurisdictions = user.SummaryReportJurisdictions.Select(x => x.Id).ToHashSet();
            var jurisdictions = _mediator.Send(new GetJurisdictionsForTaxCollectionThatAreActiveOrderedByContractSortName.Request()).Result
                .Where(x => summaryReportJurisdictions.Contains(x.Id))
                .ToList();
            return jurisdictions;
        }

        protected override UserAngularModel Handle(Request request)
        {
            return Convert(request.User, request.ResolveAliasFirst);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<UserAngularModel>
        {
            public Request([NotNull] User user, bool resolveAliasFirst = true)
            {
                User = user;
                ResolveAliasFirst = resolveAliasFirst;
            }

            [NotNull]
            public User User { get; }
            public bool ResolveAliasFirst { get; }
        }
    }
}