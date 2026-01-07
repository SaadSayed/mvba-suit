using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaCore.Services;

using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service.EnterpriseData;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Account.Mediator
{
    [UsedImplicitly]
    public sealed class GetEnterprisePropertyAccountHistoryListModel : RequestHandler<GetEnterprisePropertyAccountHistoryListModel.Request, PropertyAccountHistoryListModel>
    {
        private readonly IMediator _mediator;
        private readonly ISystemService _systemService;

        [System.Diagnostics.DebuggerStepThrough]
        public GetEnterprisePropertyAccountHistoryListModel(
            IMediator mediator,
            ISystemService systemService)
        {
            _mediator = mediator;
            _systemService = systemService;
        }

        // ReSharper disable once SuggestBaseTypeForParameter
        private PropertyAccountHistoryListModel Convert(EnterprisePropertyAccount item)
        {
            var userCache = _mediator.CreateUserCache();
            var model = new PropertyAccountHistoryListModel
            {
                Items = item.History
                    .OrderByDescending(x => x.CreateDate)
                    .Where(x => !x.DeletedDate.HasValue)
                    .Where(x => null != x.User)
                    .Select(x => _mediator.Send(new ConvertPropertyAccountHistoryToModel.Request(x, userCache)).Result)
                    .ToList(),
                DeletedItems = item.History
                    .OrderByDescending(x => x.CreateDate)
                    .Where(x => null != x.User)
                    .Where(x => x.DeletedDate.HasValue)
                    .Select(x => _mediator.Send(new ConvertPropertyAccountHistoryToModel.Request(x, userCache)).Result)
                    .ToList()
            };
            model.LastWorksheet = model.Items.OrderByDescending(x => x.CreateDate).FirstOrDefault(x => x.Description == "Worksheet downloaded");
            model.HasDeletedComments = model.DeletedItems.Any();
            model.CurrentDate = _systemService.CurrentDateTime;
            return model;
        }

        protected override PropertyAccountHistoryListModel Handle(Request request)
        {
            return Convert(request.EnterprisePropertyAccount);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<PropertyAccountHistoryListModel>
        {
            public Request(EnterprisePropertyAccount enterprisePropertyAccount)
            {
                EnterprisePropertyAccount = enterprisePropertyAccount;
            }

            public EnterprisePropertyAccount EnterprisePropertyAccount { get; }
        }
    }
}