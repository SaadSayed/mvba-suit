using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class ListHolds : RequestHandler<ListHolds.Request, ReactResponseListModel<HoldListItem>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public ListHolds(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private ReactResponseListModel<HoldListItem> GetHolds()
        {
            var holds = _mediator.GetAllHolds()
                .OrderBy(x => x.Priority)
                .Select(GetModel)
                .ToList();
            return new ReactResponseListModel<HoldListItem>(holds, Alert.Empty());
        }

        private static HoldListItem GetModel(Hold x)
        {
            return new HoldListItem
            {
                Id = x.Id.ToString(),
                Name = x.Name,
                Priority = x.Priority
            };
        }

        protected override ReactResponseListModel<HoldListItem> Handle(Request request)
        {
            return GetHolds();
        }

        [ExportTsInterface, TsIgnoreBase]
        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<ReactResponseListModel<HoldListItem>>
        {
        }
    }

    [ExportTsInterface]
    public class HoldListItem
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public int Priority { get; set; }
    }
}