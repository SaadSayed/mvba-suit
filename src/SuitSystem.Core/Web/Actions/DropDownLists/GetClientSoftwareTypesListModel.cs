using System.Diagnostics;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Dataload;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.DropDownLists
{
    [UsedImplicitly]
    public sealed class GetClientSoftwareTypesListModel : RequestHandler<GetClientSoftwareTypesListModel.Request, ReactResponseListModel<KeyAndDescriptionReactModel>>
    {
        protected override ReactResponseListModel<KeyAndDescriptionReactModel> Handle(Request request)
        {
            var values = ClientSoftwareType.GetAll()
                .OrderBy(x=>x.Description)
                .Select(x => new KeyAndDescriptionReactModel(x))
                .ToList();
            return new ReactResponseListModel<KeyAndDescriptionReactModel>(values, Alert.Empty());
        }

        [ExportTsInterface, TsIgnoreBase]
        [DebuggerStepThrough]
        public sealed class Request : IRequest<ReactResponseListModel<KeyAndDescriptionReactModel>>
        {
        }
    }
}