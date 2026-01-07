using System.Diagnostics;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Core.Xpertdoc.TemplateData;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
    public sealed class GetClerkOrAttorneySignatureTypesRadioButtonList : RequestHandler<GetClerkOrAttorneySignatureTypesRadioButtonList.Request, SemanticRadioButtonListModel>
    {
        // ReSharper disable once MemberCanBePrivate.Global
        public static RadioButtonListItemModel GetItem(ClerkOrAttorneySignatureType x)
        {
            if (x is null)
            {
                return new RadioButtonListItemModel();
            }

            return new RadioButtonListItemModel(x.Key, x.Description);
        }

        protected override SemanticRadioButtonListModel Handle(Request request)
        {
            return new SemanticRadioButtonListModel
            {
                SelectedKey = GetItem(request.Selected).Key,
                Values = ClerkOrAttorneySignatureType.GetAll()
                    .OrderBy(x => x.Description)
                    .Select(GetItem)
                    .ToList()
            };
        }

        [DebuggerStepThrough]
        public sealed class Request : IRequest<SemanticRadioButtonListModel>
        {
            public Request(ClerkOrAttorneySignatureType selected = null)
            {
                Selected = selected;
            }

            public ClerkOrAttorneySignatureType Selected { get; }
        }
    }
}