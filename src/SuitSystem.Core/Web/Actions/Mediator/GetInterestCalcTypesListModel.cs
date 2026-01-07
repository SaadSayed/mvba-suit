using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
    public sealed class GetInterestCalcTypesListModel : RequestHandler<GetInterestCalcTypesListModel.Request, ReactResponseListModel<ListItem>>
    {
        private static ListItem GetItem(InterestCalcType hold)
        {
            return new ListItem(hold.Key, hold.Description);
        }

        private static IList<ListItem> Get()
        {
            var items = InterestCalcType.GetAll()
                .OrderBy(x => x.Description)
                .Select(GetItem)
                .ToArray();
            return items;
        }

        protected override ReactResponseListModel<ListItem> Handle(Request request)
        {
            return new ReactResponseListModel<ListItem>(Get(), Alert.Empty());
        }

        [TypeGen.Core.TypeAnnotations.ExportTsInterface]
        [DebuggerStepThrough]
        public sealed class Request : IRequest<ReactResponseListModel<ListItem>>
        {
        }
    }
}