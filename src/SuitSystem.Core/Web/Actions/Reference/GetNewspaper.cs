using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Reference.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class GetNewspaper : RequestHandler<GetNewspaper.Request, ReactResponseModel<NewspaperModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetNewspaper(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private ReactResponseModel<NewspaperModel> Edit(Newspaper newspaper)
        {
            var model = _mediator.Send(new ConvertToNewspaperModel.Request(newspaper)).Result;
            return new ReactResponseModel<NewspaperModel>(model, Alert.Success(""));
        }

        protected override ReactResponseModel<NewspaperModel> Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new ReactResponseModel<NewspaperModel>(null, alert);
            }

            var newspaper = _mediator.GetNewspaper(request.Id); // checked

            return Edit(newspaper);
        }

        [ExportTsInterface, TsIgnoreBase]
        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<ReactResponseModel<NewspaperModel>>
        {
            public Request([NotNull] string id)
            {
                Id = id;
            }

            [TsNotNull, NotNull, ValidationType(typeof(Newspaper))]
            public string Id { get; }
        }
    }
}