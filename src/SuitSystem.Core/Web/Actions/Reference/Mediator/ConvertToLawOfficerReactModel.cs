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
    public sealed class ConvertToLawOfficerReactModel : RequestHandler<ConvertToLawOfficerReactModel.Request, LawOfficerReactModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public ConvertToLawOfficerReactModel(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private LawOfficerReactModel Convert(LawOfficer source)
        {
            var lawOfficerModel = new LawOfficerReactModel
            {
                Id = source.Id.ToString(),
                Address = _mediator.Send(new ConvertToReactUsAddressModel.Request(source.Address)).Result,
                CanDownloadLabel = source.Address.CanPrintLabel(),
                County = new KeyAndDescriptionReactModel(source.County),
                DateLastUpdated = source.DateLastUpdated is null ? "" : source.DateLastUpdated.Value.ToIso8601String(),
                Fax = _mediator.Send(new ConvertToReactPhoneModel.Request(source.Fax)).Result,
                LastUpdatedBy = new KeyAndDescriptionReactModel(source.LastUpdatedBy),
                LawOfficerType = new KeyAndDescriptionReactModel(source.LawOfficerType),
                Phone = _mediator.Send(new ConvertToReactPhoneModel.Request(source.Phone)).Result,
                PrecinctNumber = source.PrecinctNumber.HasValue ? source.PrecinctNumber.ToString() : "",
                Name = source.Name,
                Comment = source.Comment??"",
                ContactName = source.ContactName ?? "",
                DeputyName = source.DeputyName ?? "",
                IsServiceOfficer = source.IsServiceOfficer
            };

            return lawOfficerModel;
        }

        protected override LawOfficerReactModel Handle(Request request)
        {
            return Convert(request.Source);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<LawOfficerReactModel>
        {
            public Request([CanBeNull] LawOfficer source = null)
            {
                Source = source;
            }

            [CanBeNull]
            public LawOfficer Source { get; }
        }
    }
}