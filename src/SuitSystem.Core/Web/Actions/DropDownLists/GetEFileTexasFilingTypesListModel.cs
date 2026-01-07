using System.Diagnostics;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.DropDownLists
{
    [UsedImplicitly]
    public sealed class GetEFileTexasFilingTypesListModel : RequestHandler<GetEFileTexasFilingTypesListModel.Request, ReactResponseListModel<ListItem>>
    {
        protected override ReactResponseListModel<ListItem> Handle(Request request)
        {
            var listItems = EFileTexasFilingType.GetAll()
                .OrderBy(x => x.Description)
                .Select(x => new ListItem(x.Key, x.Description))
                .ToList();
            return new ReactResponseListModel<ListItem>(listItems, Alert.Empty());
        }

        [ExportTsInterface, TsIgnoreBase]
        [DebuggerStepThrough]
        public sealed class Request : IRequest<ReactResponseListModel<ListItem>>
        {
        }
    }
}