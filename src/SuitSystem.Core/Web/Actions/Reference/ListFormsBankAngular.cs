using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Service.eFileTexas.MessageHandlers;
using SuitSystem.Core.Web.Actions.Reference.Mediator;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class ListFormsBankAngular : RequestHandler<ListFormsBankAngular.Request, ListModel<ListFormBankItemModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public ListFormsBankAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private ListModel<ListFormBankItemModel> List(bool showInactive)
        {
            IEnumerable<RavenForm> formBanks = _mediator.GetAllForms();

            formBanks = showInactive ? formBanks.Where(x => x.Inactive) : formBanks.Where(x => !x.Inactive);
            var userCache = _mediator.CreateUserCache();

            var items = formBanks
                .OrderBy(x => x.Name)
                .Select(x => GetListFormBankItemModel(x, userCache)).ToList();
            return new ListModel<ListFormBankItemModel>(items);
        }

        private ListFormBankItemModel GetListFormBankItemModel(RavenForm x, UserCache userCache)
        {
            var attorney = _mediator.GetAttorney(x.Attorney);
            var createdByUser = userCache.Get(x.CreatedBy);
            User updatedByUser = null;
            if (x.UpdatedBy > 0)
            {
                updatedByUser = userCache.Get(x.UpdatedBy);
            }

            var itemModel = new ListFormBankItemModel
            {
                Id = x.FormId,
                Name = x.Name,
                Description = x.Description,
                Attorney = attorney.Name,
                Inactive = x.Inactive,
                HasFile = !string.IsNullOrEmpty(x.FileName),
                EntityType = nameof(RavenForm),
                FileName = x.FileName,
                Url = _mediator.Send(new GetFormBankFile.Request(x.FormId, x.FileName)).Result,
                LastUpdated = updatedByUser is null ? $"{createdByUser.DisplayName} ({x.CreateDate:g})" : $"{updatedByUser.DisplayName} ({x.UpdateDate:g})"
            };
            return itemModel;
        }

        protected override ListModel<ListFormBankItemModel> Handle(Request request)
        {
            return List(request.ShowInactive);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<ListModel<ListFormBankItemModel>>
        {
            public Request(bool showInactive = false)
            {
                ShowInactive = showInactive;
            }

            public bool ShowInactive { get; }
        }
    }
}