using System.Diagnostics;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Reference.Mediator
{
    [UsedImplicitly]
    public sealed class ConvertToClerkModel : RequestHandler<ConvertToClerkModel.Request, ClerkModel>
    {
        private readonly IMediator _mediator;

        [DebuggerStepThrough]
        public ConvertToClerkModel(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private ClerkModel Convert(Clerk source = null)
        {
            var clerkModel = new ClerkModel
            {
                Address = _mediator.Send(new ConvertToReactUsAddressModel.Request(source?.Address)).Result,
                DateLastUpdated = source?.DateLastUpdated.ToIso8601String() ?? "",
                LastUpdatedBy = new KeyAndDescriptionReactModel(source?.LastUpdatedBy)
            };
            if (!(source is null))
            {
                clerkModel.Id = source.Id.ToString();
                clerkModel.County = new KeyAndDescriptionReactModel(source.County);
                clerkModel.ClerkType = new KeyAndDescriptionReactModel(source.ClerkType);
                clerkModel.CourtesyTitleType = new KeyAndDescriptionReactModel(source.CourtesyTitle);
                clerkModel.Name = source.Name;
                clerkModel.CanDownloadLabel = source.Address.CanPrintLabel();
                clerkModel.Phone = _mediator.Send(new ConvertToReactPhoneModel.Request(source.Phone)).Result;
                clerkModel.Fax = _mediator.Send(new ConvertToReactPhoneModel.Request(source.Fax)).Result;
            }

            return clerkModel;
        }

        protected override ClerkModel Handle(Request request)
        {
            return Convert(request.Source);
        }

        [DebuggerStepThrough]
        public sealed class Request : IRequest<ClerkModel>
        {
            public Request([CanBeNull] Clerk source = null)
            {
                Source = source;
            }

            [CanBeNull]
            public Clerk Source { get; }
        }
    }
}