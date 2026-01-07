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
    public sealed class ConvertToNewspaperModel : RequestHandler<ConvertToNewspaperModel.Request, NewspaperModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public ConvertToNewspaperModel(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private NewspaperModel Convert(Newspaper source = null)
        {
            var newspaperModel = new NewspaperModel
            {
                Address = _mediator.Send(new ConvertToReactUsAddressModel.Request(source?.Address)).Result,
            };
            if (!(source is null))
            {
                newspaperModel.Id = source.Id.ToString();
                // ReSharper disable once AssignNullToNotNullAttribute
                newspaperModel.County = new KeyAndDescriptionReactModel(source.County);
                newspaperModel.Name = source.Name;
                newspaperModel.ContactName = source.ContactName ?? "";
                newspaperModel.Phone = _mediator.Send(new ConvertToReactPhoneModel.Request(source.Phone)).Result;
                newspaperModel.CanDownloadLabel = source.Address.CanPrintLabel();
                newspaperModel.Fax = _mediator.Send(new ConvertToReactPhoneModel.Request(source.Fax)).Result;
                newspaperModel.Email = source.Email ?? "";
                newspaperModel.Comment = source.Comment ?? "";
                newspaperModel.PublicationDay = source.PublicationDay ?? "";
            }

            return newspaperModel;
        }

        protected override NewspaperModel Handle(Request request)
        {
            return Convert(request.Source);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<NewspaperModel>
        {
            public Request([CanBeNull] Newspaper source = null)
            {
                Source = source;
            }

            [CanBeNull]
            public Newspaper Source { get; }
        }
    }
}