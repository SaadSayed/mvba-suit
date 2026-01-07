using System.Diagnostics;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.DropDownLists
{
    [UsedImplicitly]
    public sealed class GetCountriesListModel : RequestHandler<GetCountriesListModel.Request, ReactResponseListModel<ListItem>>
    {
        protected override ReactResponseListModel<ListItem> Handle(Request request)
        {
            var listItems = Country.GetAll()
                .OrderBy(x => x.DisplayOrderNumber)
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