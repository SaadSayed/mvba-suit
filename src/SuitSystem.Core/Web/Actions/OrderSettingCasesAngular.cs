using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Suit;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions
{
    [UsedImplicitly]
    public sealed class OrderSettingCasesAngular : RequestHandler<OrderSettingCasesAngular.Request, Alert>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public OrderSettingCasesAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert Order(Setting setting, SortOrder sortOrder)
        {
            var displayOrderModel = new DisplayOrderModel
            {
                Id = setting.Id
            };
            if (sortOrder == SortOrder.DateFiled)
            {
                displayOrderModel.SortOrder = setting.Cases.OrderBy(x => x.Case.DateFiledWithFallBackDateCreated).ThenBy(x => x.Case.CauseNumberWithFallBackControlNumber).Select(x => x.Id).ToList();
            }
            else if (sortOrder == SortOrder.CauseNumber)
            {
                displayOrderModel.SortOrder = setting.Cases.OrderBy(x => x.Case.CauseNumberWithFallBackControlNumber).Select(x => x.Id).ToList();
            }

            setting.Cases.NormalizeDisplayOrderNumbers();
            for (var i = 0; i < displayOrderModel.SortOrder.Count; i++)
            {
                var settingCase = setting.Cases.FirstOrDefault(y => y.Id == displayOrderModel.SortOrder[i]);
                if (!(settingCase is null))
                {
                    settingCase.DisplayOrderNumber = i + 1;
                }
            }

            var alert = _mediator.SaveToSqlServer(setting);
            return alert.IsSuccess() ? Alert.Success("Cases were successfully ordered") : alert;
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }

            var setting = _mediator.GetSetting(request.Id); // checked
            var sortOrder = SortOrder.GetFor(request.SortOrder); // checked

            return Order(setting, sortOrder);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            [TsNotNull, NotNull, ValidationType(typeof(Setting))]
            public string Id { get; set; } = "";
            [TsNotNull, NotNull, ValidationType(typeof(SortOrder))]
            public string SortOrder { get; set; } = "";
        }
    }
}