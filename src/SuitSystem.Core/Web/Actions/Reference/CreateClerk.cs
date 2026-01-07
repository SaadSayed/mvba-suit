using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Domain.Query;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Web.Actions.Reference.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class CreateClerk : RequestHandler<CreateClerk.Request, ReactResponseModel<ClerkModel>>
    {
        private readonly IMediator _mediator;
        private readonly IRepository _repository;

        [System.Diagnostics.DebuggerStepThrough]
        public CreateClerk(
            IMediator mediator,
            IRepository repository)
        {
            _mediator = mediator;
            _repository = repository;
        }

        private ReactResponseModel<ClerkModel> Save(County county, ClerkType clerkType, IHavePopulateClerkFields request)
        {
            var clerks = _repository.GetAll(new GetActiveClerksByCountyAndType(county, clerkType));
            if (clerks.Any()) // duplicate
            {
                return new ReactResponseModel<ClerkModel>(null, Alert.Failure($"There is already a {clerkType.Description} for {county.Name}"));
            }

            var clerk = new Clerk
            {
                County = county,
                ClerkType = clerkType
            };

            var populateAlert = _mediator.Send(new PopulateClerk.Request(request, clerk)).Result;
            if (!populateAlert.IsSuccess())
            {
                return new ReactResponseModel<ClerkModel>(null, populateAlert);
            }

            var alert = _mediator.SaveToSqlServer(clerk);
            alert = alert.BuildAlert<Clerk>(Operation.Save);
            if (!alert.IsSuccess())
            {
                return new ReactResponseModel<ClerkModel>(null, alert);
            }

            var converted = _mediator.Send(new ConvertToClerkModel.Request(clerk)).Result;
            return new ReactResponseModel<ClerkModel>(converted, alert);
        }

        protected override ReactResponseModel<ClerkModel> Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new ReactResponseModel<ClerkModel>(null, alert);
            }
            var county = _mediator.GetCounty(request.CountyKey); // checked
            var clerkType = ClerkType.GetFor(request.ClerkTypeKey); // checked

            return Save(county, clerkType, request);
        }

        [ExportTsInterface, TsIgnoreBase]
        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<ReactResponseModel<ClerkModel>>, IHavePopulateClerkFields
        {
            [TsNull]
            public RequestUsAddressModel Address { get; set; }
            [TsNotNull, NotNull, ValidationType(typeof(ClerkType))]
            public string ClerkTypeKey { get; set; } = "";
            [TsNotNull, NotNull, ValidationType(typeof(County), FieldValidationType.DomainTypeKey)]
            public string CountyKey { get; set; } = "";
            [TsNull]
            public string CourtesyTitleTypeKey { get; set; }
            [TsNull]
            public RequestPhoneModel Fax { get; set; }
            [TsNull]
            public RequestPhoneModel Phone { get; set; }
            [TsNotNull]
            public string Name { get; set; } = "";
        }
    }
}