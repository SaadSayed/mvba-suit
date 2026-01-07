using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Reference.Mediator
{
    [UsedImplicitly]
    public sealed class UpdateAttorneyReact : RequestHandler<UpdateAttorneyReact.Request, ReactResponseModel<AttorneyReactModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public UpdateAttorneyReact(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private ReactResponseModel<AttorneyReactModel> Update(Request request)
        {
            var attorney = _mediator.TryGetAttorney(request.UserKey);
            if (attorney is null)
            {
                return new ReactResponseModel<AttorneyReactModel>
                {
                    Alert = Alert.Failure("User is not an attorney - cannot update.")
                };
            }

            attorney.Active = request.Active;
            Populate(request, attorney);

            var alert = _mediator.SaveToSqlServer(attorney);
            var model = _mediator.Send(new ConvertToAttorneyReactModel.Request(attorney)).Result;
            return new ReactResponseModel<AttorneyReactModel>(model, alert);
        }

        private void Populate(IHavePopulateAttorneyFieldsReact request, Attorney attorney)
        {
            // alphabetical
            attorney.BarNumber = request.BarNumber;
            attorney.EFileTexasGuid = request.EFileTexasGuid;
            attorney.EFileTexasServiceContactEmail = request.EFileTexasServiceContactEmail;
            attorney.EFileTexasServiceContactGuid = request.EFileTexasServiceContactGuid;
            attorney.EmailAddress = request.Email;
            attorney.Gender = Gender.GetFor(request.GenderKey);
            attorney.Initials = request.Initials;
            attorney.IsLitigationAttorney = request.IsLitigationAttorney;

            attorney.Name = User.BuildDisplayName(request.FirstName, request.MiddleName, request.LastName);
            attorney.Office = _mediator.GetOffice(request.OfficeKey); // checked
            attorney.Phone = _mediator.Send(new ConvertToPhone.Request(request.Phone)).Result;
            attorney.Signature = request.SignatureName;
            attorney.SignatureFont = request.SignatureFontLetter;
            attorney.SignatureEmail = request.SignatureEmail;
            // end alphabetical

            attorney.CourtesyTitle = attorney.Gender == Gender.Male ? "Mr." : "Ms.";
        }

        protected override ReactResponseModel<AttorneyReactModel> Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new ReactResponseModel<AttorneyReactModel>(null, alert);
            }
            return Update(request);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<ReactResponseModel<AttorneyReactModel>>, IHavePopulateAttorneyFieldsReact
        {
            public Request([NotNull] string userKey,
                [NotNull] string officeKey,
                [NotNull] string firstName,
                [CanBeNull] string middleName,
                [NotNull] string lastName,
                [CanBeNull] string signatureFontLetter,
                [CanBeNull] string eFileTexasServiceContactGuid,
                [CanBeNull] string eFileTexasGuid,
                [CanBeNull] string eFileTexasServiceContactEmail,
                bool isLitigationAttorney,
                [CanBeNull] string genderKey,
                [CanBeNull] string signatureEmail,
                [NotNull] string barNumber,
                [NotNull] string email,
                [NotNull] string initials,
                [NotNull] RequestPhoneModel phone,
                [NotNull] string signatureName,
                bool active)
            {
                UserKey = userKey;
                OfficeKey = officeKey;
                FirstName = firstName;
                MiddleName = middleName;
                LastName = lastName;
                BarNumber = barNumber;
                SignatureName = signatureName;
                Active = active;
                SignatureFontLetter = signatureFontLetter;
                Phone = phone;
                Initials = initials;
                EFileTexasServiceContactGuid = eFileTexasServiceContactGuid;
                EFileTexasGuid = eFileTexasGuid;
                EFileTexasServiceContactEmail = eFileTexasServiceContactEmail;
                IsLitigationAttorney = isLitigationAttorney;
                Email = email;
                GenderKey = genderKey;
                SignatureEmail = signatureEmail;
            }

            [TsNotNull, NotNull, ValidationRequireNonEmpty]
            public string UserKey { get; }

            [TsNotNull]
            public string OfficeKey { get; }
            [TsNotNull]
            public string FirstName { get; }
            [TsNull]
            public string MiddleName { get; }
            [TsNotNull]
            public string LastName { get; }
            [TsNotNull]
            public string BarNumber { get; }
            [TsNotNull]
            public string SignatureName { get; }
            public bool Active { get; }
            [TsNull]
            public string SignatureFontLetter { get; }
            [TsNull]
            public RequestPhoneModel Phone { get; }
            [TsNull]
            public string Initials { get; }
            [TsNotNull]
            public string Email { get; }
            [TsNull]
            public string GenderKey { get; }
            [TsNull]
            public string SignatureEmail { get; }
            [TsNull]
            public string EFileTexasServiceContactGuid { get; }
            [TsNull]
            public string EFileTexasGuid { get; }
            [TsNull]
            public string EFileTexasServiceContactEmail { get; }
            public bool IsLitigationAttorney { get; }
        }

    }
}