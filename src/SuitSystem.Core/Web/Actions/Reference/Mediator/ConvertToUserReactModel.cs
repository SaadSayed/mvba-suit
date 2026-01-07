using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaMapper;

using SuitSystem.Core.Common.Dataload;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Models;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Service.eFileTexas;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Core.Utilities;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Reference.Mediator
{
    [UsedImplicitly]
    public sealed class ConvertToUserReactModel : RequestHandler<ConvertToUserReactModel.Request, UserReactModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public ConvertToUserReactModel(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private UserReactModel Convert([NotNull] User user)
        {

            var model = user.MapTo<UserReactModel>();
            var userPermissions = _mediator.Send(new GetUserPermissionsAngular.Request(user)).Result;
            model.MapFrom(userPermissions.Actual);
            model.Id = user.Id.ToString();
            model.Name = user.DisplayName;
            model.FirstName = user.FirstName;
            model.MiddleName = user.MiddleName;
            model.LastName = user.LastName;
            model.PreferredName = user.PreferredName;
            model.Initials = user.Initials;
            model.NotaryExpiration = user.NotaryExpiration.HasValue ? user.NotaryExpiration.ToIso8601String() : "";
            // ReSharper disable once ConditionIsAlwaysTrueOrFalse
            if (!(user.Office is null)) // can be null on new user only
            {
                model.Address = _mediator.Send(new ConvertToReactUsAddressModel.Request(user.Office.MailingAddress)).Result;
            }

            model.SummaryReportJurisdictions = GetActiveSummaryReportJurisdictionsForRecipientOrderedByContractSortName(user)
                .Select(x => new KeyAndDescriptionReactModel(x))
                .ToList();

            model.DataloadNotificationJurisdictions = GetActiveDataloadNotificationJurisdictionsForRecipientOrderedByContractSortName(user)
                .Select(x => new KeyAndDescriptionReactModel(x))
                .ToList();

            if (!user.CourtesyTitle.IsNullOrEmpty(true))
            {
                model.CourtesyTitle = new KeyAndDescriptionReactModel(CourtesyTitleType.GetFor(user.CourtesyTitle));
            }

            model.Office = new KeyAndDescriptionReactModel(user.Office);

            model.Phone = _mediator.Send(new ConvertToReactPhoneModel.Request(user.Phone)).Result;
            var legalAssistant = _mediator.TryGetLegalAssistant(user.Key);
            model.IsSuitLegalAssistant = !(legalAssistant is null) && legalAssistant.Active;
            model.IsLitigationLegalAssistant = user.IsLitigationLegalAssistant;

            var attorney = _mediator.TryGetAttorneyResolveAlias(user.Key);

            if (!(attorney is null))
            {
                model.SignatureName = attorney.Signature;
                model.SignatureEmail = attorney.SignatureEmail ?? "";
                model.IsAttorney = attorney.Active;
                model.IsLitigationAttorney = model.IsAttorney && attorney.IsLitigationAttorney;
                model.EFileTexasServiceContactEmail = attorney.EFileTexasServiceContactEmail ?? "";
                model.EFileTexasServiceContactGuid = attorney.EFileTexasServiceContactGuid ?? "";

                var firmAttorneys = _mediator.Send(new GetEFileTexasFirmAttorneys.Request()).Result;
                var attorneys = firmAttorneys.Item2.IsValid ? firmAttorneys.Item1.ToList() : new List<EFileTexasAttorneyModel>();

                var selectedAttorney = attorneys.FirstOrDefault(x => x.Id == attorney.EFileTexasGuid);
                model.EFileTexasGuid = selectedAttorney is null ? new KeyAndDescriptionReactModel() : new KeyAndDescriptionReactModel(selectedAttorney.Id, ConvertToAttorneyReactModel.GetDisplayName(selectedAttorney));
                model.AttorneyId = attorney.Id.ToString();
                model.Gender = new KeyAndDescriptionReactModel(attorney.Gender);
            }

            model.OriginalLoginName = model.LoginName;
            model.EFileTexasPassword = _mediator.Send(new DecodeUserPassword.Request(user, user.EFileTexasPassword)).Result;

            var images = _mediator.Send(new GetFileList.Request(Path.Combine(PathUtility.SuitSystemWeb, @"Content\UserImages"), "*.jpg")).Result;
            model.HasImage = images.Any(x => x.Contains(user.LoginName));
            model.ImagePath = model.HasImage ? $"../../Content/UserImages/{user.LoginName}.jpg" : "";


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

        protected override UserReactModel Handle(Request request)
        {
            return Convert(request.User);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<UserReactModel>
        {
            public Request([NotNull] User user)
            {
                User = user;
            }

            [NotNull]
            public User User { get; }
        }
    }
}