using System.Diagnostics;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
    public sealed class GetPropertyAccountTypesListModel : RequestHandler<GetPropertyAccountTypesListModel.Request, ListModel>
    {
        private static ListItem GetItem(PropertyAccountType x)
        {
            if (x is null)
            {
                return new ListItem();
            }

            return new ListItem(x.Key, x.Description);
        }

        private static ListModel Get()
        {
            var values = PropertyAccountType.GetAll()
                .OrderBy(x => x.DisplayOrderNumber)
                .Select(GetItem)
                .ToArray();
            return new ListModel(values);
        }

        protected override ListModel Handle(Request request)
        {
            return Get();
        }

        [TypeGen.Core.TypeAnnotations.ExportTsInterface]
        [DebuggerStepThrough]
        public sealed class Request : IRequest<ListModel>
        {
        }
    }
}