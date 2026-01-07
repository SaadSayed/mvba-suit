using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Reference.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class UpdateAttorneyAngular : RequestHandler<UpdateAttorneyAngular.Request, AngularResponseModel<AttorneyAngularModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public UpdateAttorneyAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private AngularResponseModel<AttorneyAngularModel> Update(Attorney attorney, IHavePopulateAttorneyFields request)
        {
            attorney.BarNumber = request.BarNumber;
            attorney.Gender = Gender.GetFor(request.GenderKey);
            attorney.EmailAddress = request.Email ?? "";
            attorney.SignatureEmail = request.SignatureEmail;
            attorney.IsLitigationAttorney = request.IsLitigationAttorney;

            attorney.EFileTexasGuid = request.EFileTexasGuidKey;
            attorney.EFileTexasServiceContactGuid = request.EFileTexasServiceContactGuid;
            attorney.EFileTexasServiceContactEmail = request.EFileTexasServiceContactEmail;

            var alert = _mediator.SaveToSqlServer(attorney);
            if (alert.IsSuccess())
            {
                var user = _mediator.TryGetUserAndResolveAlias(attorney.LoginName);
                if (!(user is null))
                {
                    _mediator.SaveToSqlServer(user);
                }
            }

            alert = alert.BuildAlert<Attorney>(Operation.Save);
            var model = _mediator.Send(new ConvertToAttorneyAngularModel.Request(attorney)).Result;
            return new AngularResponseModel<AttorneyAngularModel>(model, alert);
        }

        protected override AngularResponseModel<AttorneyAngularModel> Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new AngularResponseModel<AttorneyAngularModel>(null, alert);
            }

            var attorney = _mediator.GetAttorney(request.Id); // checked

            return Update(attorney, request);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<AngularResponseModel<AttorneyAngularModel>>, IHavePopulateAttorneyFields
        {
            [TsNotNull, NotNull, ValidationType(typeof(Attorney), FieldValidationType.DomainTypeId)]
            public string Id { get; set; } = "";
            [TsNotNull]
            public string BarNumber { get; set; } = "";
            [TsNotNull]
            public string GenderKey { get; set; } = "";
            [TsNull]
            public string Email { get; set; }
            [TsNull]
            public string SignatureEmail { get; set; }
            public bool IsLitigationAttorney { get; set; }
            [TsNull]
            public string EFileTexasGuidKey { get; set; }
            [TsNull]
            public string EFileTexasServiceContactGuid { get; set; }
            [TsNull]
            public string EFileTexasServiceContactEmail { get; set; }
        }
    }

    public interface IHavePopulateAttorneyFields
    {
        [NotNull, ValidationRequireNonEmpty]
        string BarNumber { get; set; }
        [NotNull, ValidationType(typeof(Gender))]
        string GenderKey { get; set; }
        [CanBeNull, ValidationType(FieldValidationType.Email), ValidationReplaceEmptyStringWithNull]
        string Email { get; set; }
        [CanBeNull, ValidationType(FieldValidationType.Email), ValidationReplaceEmptyStringWithNull]
        string SignatureEmail { get; set; }
        bool IsLitigationAttorney { get; set; }
        [CanBeNull]
        string EFileTexasGuidKey { get; set; }
        [CanBeNull]
        string EFileTexasServiceContactGuid { get; set; }
        [CanBeNull, ValidationType(FieldValidationType.Email), ValidationReplaceEmptyStringWithNull]
        string EFileTexasServiceContactEmail { get; set; }
    }
}