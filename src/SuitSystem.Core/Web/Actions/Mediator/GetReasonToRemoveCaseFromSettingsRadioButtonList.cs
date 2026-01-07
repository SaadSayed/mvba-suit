using System.Diagnostics;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
    public sealed class GetReasonToRemoveCaseFromSettingsRadioButtonList : RequestHandler<GetReasonToRemoveCaseFromSettingsRadioButtonList.Request, SemanticRadioButtonListModel>
    {
        // ReSharper disable once MemberCanBePrivate.Global
        public static RadioButtonListItemModel GetItem(ReasonToRemoveCaseFromSetting x)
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
                Values = ReasonToRemoveCaseFromSetting.GetAll()
                    .OrderBy(x => x.DisplayOrderNumber)
                    .Select(GetItem)
                    .ToList()
            };
        }

        [DebuggerStepThrough]
        public sealed class Request : IRequest<SemanticRadioButtonListModel>
        {
            public Request(ReasonToRemoveCaseFromSetting selected = null)
            {
                Selected = selected;
            }

            public ReasonToRemoveCaseFromSetting Selected { get; }
        }
    }
}