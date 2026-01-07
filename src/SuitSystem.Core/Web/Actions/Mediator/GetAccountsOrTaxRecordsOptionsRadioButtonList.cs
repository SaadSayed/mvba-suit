using System.Diagnostics;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Core.Xpertdoc.TemplateData;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
    public sealed class GetAccountsOrTaxRecordsOptionsRadioButtonList : RequestHandler<GetAccountsOrTaxRecordsOptionsRadioButtonList.Request, SemanticRadioButtonListModel>
    {
        // ReSharper disable once MemberCanBePrivate.Global
        public static RadioButtonListItemModel GetItem(AccountsOrTaxRecords x)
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
                Values = AccountsOrTaxRecords.GetAll()
                    .OrderBy(x => x.DisplayOrderNumber)
                    .Select(GetItem)
                    .ToList()
            };
        }

        [DebuggerStepThrough]
        public sealed class Request : IRequest<SemanticRadioButtonListModel>
        {
            public Request(AccountsOrTaxRecords selected = null)
            {
                Selected = selected;
            }

            public AccountsOrTaxRecords Selected { get; }
        }
    }

    [UsedImplicitly]
    public sealed class GetClerkOrAttorneySignatureTypesDropDownList : RequestHandler<GetClerkOrAttorneySignatureTypesDropDownList.Request, SemanticDropDownListModel>
    {
        // ReSharper disable once MemberCanBePrivate.Global
        public static DropDownListItemModel GetItem(ClerkOrAttorneySignatureType x)
        {
            if (x is null)
            {
                return new DropDownListItemModel();
            }

            return new DropDownListItemModel(x.Key, x.Description);
        }

        protected override SemanticDropDownListModel Handle(Request request)
        {
            return new SemanticDropDownListModel
            {
                SelectedValue = GetItem(request.Selected),
                Values = ClerkOrAttorneySignatureType.GetAll()
                    .OrderBy(x => x.Description)
                    .Select(GetItem)
                    .ToList()
            };
        }

        [DebuggerStepThrough]
        public sealed class Request : IRequest<SemanticDropDownListModel>
        {
            public Request(ClerkOrAttorneySignatureType selected = null)
            {
                Selected = selected;
            }

            public ClerkOrAttorneySignatureType Selected { get; }
        }
    }
}