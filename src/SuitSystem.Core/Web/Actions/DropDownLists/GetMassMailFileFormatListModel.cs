using System.Diagnostics;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Service.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.DropDownLists
{
    [UsedImplicitly]
    public sealed class GetMassMailFileFormatListModel : RequestHandler<GetMassMailFileFormatListModel.Request, ListModel>
    {
        protected override ListModel Handle(Request request)
        {
            var listItems = MassMailFileFormat.GetAll()
                .OrderBy(x => x.Description)
                .Select(x => new ListItem(x.Key, x.Description));
            return new ListModel(listItems);
        }

        [ExportTsInterface, TsIgnoreBase]
        [DebuggerStepThrough]
        public sealed class Request : IRequest<ListModel>
        {
        }
    }
}