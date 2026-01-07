using JetBrains.Annotations;

using MediatR;

using MvbaMapper;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class CloneUserAngular : RequestHandler<CloneUserAngular.Request, Alert>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public CloneUserAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert Clone(User user, Request userModel)
        {
            // user login changed, automatically create a new user then alias this one.  Make no other changes to this one.
            var request = userModel.MapTo<CreateUserAngular.Request>();

            var newUser = _mediator.Send(request).Result;
            if (!newUser.Alert.IsSuccess())
            {
                return newUser.Alert;
            }

            user.Alias = userModel.LoginName;
            user.Active = false;

            var alert = _mediator.SaveToSqlServer(user);

            if (alert.IsSuccess() && request.IsSuitLegalAssistant)
            {
                var legalAssistant = _mediator.TryGetLegalAssistant(user.Key);
                if (!(legalAssistant is null))
                {
                    legalAssistant.Active = false;
                    legalAssistant.Alias = userModel.LoginName;
                    _mediator.SaveToSqlServer(legalAssistant);
                }
            }

            return alert.BuildAlert<User>(Operation.Save);
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }
            ThreadExtensions.RemoveKey(nameof(MediatorExtensions.TryGetUserAndResolveAlias));
            if (!int.TryParse(request.Id, out var intId))
            {
                return Alert.GetInvalidIdAlert(request.Id);
            }
            var user = _mediator.GetUserAndResolveAlias(intId, false /* may be updating the aliased user */);
            return Clone(user, request);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>, IHavePopulateUserFieldsAngular
        {
            [TsNull]
            public AddressRequestModel Address { get; set; } = new AddressRequestModel();
            [TsNotNull, NotNull]
            public string Id { get; set; } = "";
            [TsNotNull, NotNull, ValidationRequireNonEmpty]
            public string OriginalLoginName { get; set; } = "";

            public bool Active { get; set; }
            [TsNotNull]
            public DropDownListRequestModelHavingSelectedValueWithKey Office { get; set; } = new DropDownListRequestModelHavingSelectedValueWithKey();
            [TsNull]
            public DropDownListRequestModelHavingSelectedValueWithKey CourtesyTitle { get; set; } = new DropDownListRequestModelHavingSelectedValueWithKey();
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
            public AngularPhoneModel Phone { get; set; }
            [TsNull]
            public string PreferredName { get; set; }
            [TsNull]
            public string Initials { get; set; }
            public bool IsAdmin { get; set; }
            [TsNotNull]
            public MultiSelectRequestModelHavingSelectedValuesWithKey DataloadNotificationJurisdictions { get; set; } = new MultiSelectRequestModelHavingSelectedValuesWithKey();
            [TsNull]
            public DropDownListRequestModelHavingSelectedValueWithKey Gender { get; set; } = new DropDownListRequestModelHavingSelectedValueWithKey();
            [TsNull]
            public string EFileTexasServiceContactGuid { get; set; }
            [TsNull]
            public DropDownListRequestModelHavingSelectedValueWithKey EFileTexasGuid { get; set; } = new DropDownListRequestModelHavingSelectedValueWithKey();
            [TsNull]
            public string EFileTexasServiceContactEmail { get; set; }
            public bool CanDeactivateCase { get; set; }
            public bool CanEditAccountTaxes { get; set; }
            [TsNotNull]
            public MultiSelectRequestModelHavingSelectedValuesWithKey SummaryReportJurisdictions { get; set; } = new MultiSelectRequestModelHavingSelectedValuesWithKey();
            public bool CanImpersonatePermissions { get; set; }
            public bool CanViewLitigation { get; set; }
            public bool CanChangeLitigation { get; set; }
            public bool IsLitigationAttorney { get; set; }
        }
    }
}