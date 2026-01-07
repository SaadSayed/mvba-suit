using System.Diagnostics;

using JetBrains.Annotations;

using MediatR;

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
    public sealed class UpdateClerk : RequestHandler<UpdateClerk.Request, ReactResponseModel<ClerkModel>>
    {
        private readonly IMediator _mediator;

        [DebuggerStepThrough]
        public UpdateClerk(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private ReactResponseModel<ClerkModel> Update(Clerk clerk, IHavePopulateClerkFields request)
        {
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

            var clerk = _mediator.GetClerk(request.Id); // checked

            return Update(clerk, request);
        }

        [ExportTsInterface, TsIgnoreBase]
        [DebuggerStepThrough]
        public sealed class Request : IRequest<ReactResponseModel<ClerkModel>>, IHavePopulateClerkFields
        {
            [TsNull]
            public RequestUsAddressModel Address { get; set; }
            [TsNull]
            public string CourtesyTitleTypeKey { get; set; }
            [TsNull]
            public RequestPhoneModel Fax { get; set; }
            [TsNotNull, NotNull, ValidationType(typeof(Clerk))]
            public string Id { get; set; } = "";
            [TsNull]
            public RequestPhoneModel Phone { get; set; }
            [TsNotNull]
            public string Name { get; set; } = "";
        }
    }
}