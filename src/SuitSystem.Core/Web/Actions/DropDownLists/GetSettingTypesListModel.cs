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
    public sealed class GetSettingTypesListModel : RequestHandler<GetSettingTypesListModel.Request, ListModel>
    {
        protected override ListModel Handle(Request request)
        {
            var listItems = SettingType.GetAll()
                .OrderBy(x => x.DisplayOrderNumber)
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