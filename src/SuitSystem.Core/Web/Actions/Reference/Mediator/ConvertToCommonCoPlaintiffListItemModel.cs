using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.Converters.DropDownLists;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Reference.Mediator
{
    [UsedImplicitly]
    public sealed class ConvertToCommonCoPlaintiffListItemModel : RequestHandler<ConvertToCommonCoPlaintiffListItemModel.Request, CommonCoPlaintiffListItemModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public ConvertToCommonCoPlaintiffListItemModel(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private CommonCoPlaintiffListItemModel Convert(CommonCoPlaintiff source)
        {
            var coPlaintiffListItemModel = new CommonCoPlaintiffListItemModel
            {
                Id = source.Id.ToString(),
                Name = source.Name,
                CoPlaintiffType = CoPlaintiffTypesDropDownList.GetListItem(source.CoPlaintiffType),
                ContactPersonName = source.ContactPersonName is null ? "" : source.ContactPersonName + (string.IsNullOrEmpty(source.ContactPersonTitle) ? "" : ", " + source.ContactPersonTitle),
                Address = _mediator.Send(new ConvertToReactUsAddressModel.Request(source.Address)).Result,
                CountyIds = source.Counties.OrderBy(x => x.Name).Select(x => x.Key).ToList()
            };
            return coPlaintiffListItemModel;
        }

        protected override CommonCoPlaintiffListItemModel Handle(Request request)
        {
            return Convert(request.Source);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<CommonCoPlaintiffListItemModel>
        {
            public Request([NotNull] CommonCoPlaintiff source)
            {
                Source = source;
            }

            [NotNull]
            public CommonCoPlaintiff Source { get; }
        }
    }
}