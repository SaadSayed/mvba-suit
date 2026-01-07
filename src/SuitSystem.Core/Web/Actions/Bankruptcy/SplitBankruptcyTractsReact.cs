using System;
using System.Collections.Generic;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Bankruptcy.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Bankruptcy
{
    [UsedImplicitly]
    public sealed class SplitBankruptcyTractsReact : RequestHandler<SplitBankruptcyTractsReact.Request, ReactResponseListModel<TractPropertyAccountListItemReactModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public SplitBankruptcyTractsReact(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private ReactResponseListModel<TractPropertyAccountListItemReactModel> Split(BankruptcyTract bankruptcyTract, ICollection<int> bankruptcyPropertyAccountIds)
        {
            var (item, alert) = _mediator.Send(new SplitBankruptcyTractReact.Request(bankruptcyTract, bankruptcyPropertyAccountIds)).Result;
            if (alert.IsSuccess())
            {
                return new ReactResponseListModel<TractPropertyAccountListItemReactModel>(item, Alert.Success("Bankruptcy Tract was successfully split."));
            }

            return new ReactResponseListModel<TractPropertyAccountListItemReactModel>
            {
                Alert = alert
            };
        }

        protected override ReactResponseListModel<TractPropertyAccountListItemReactModel> Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new ReactResponseListModel<TractPropertyAccountListItemReactModel>
                {
                    Alert = alert
                };
            }

            var bankruptcyTract = _mediator.GetBankruptcyTract(request.Id); // checked

            var bankruptcyPropertyAccountIds = new List<int>();
            foreach (var id in request.ItemIds)
            {
                var bankruptcyPropertyAccount = _mediator.GetBankruptcyPropertyAccount(id); // checked
                bankruptcyPropertyAccountIds.Add(bankruptcyPropertyAccount.Id);
            }

            return Split(bankruptcyTract, bankruptcyPropertyAccountIds);
        }

        [System.Diagnostics.DebuggerStepThrough]
        [ExportTsInterface, TsIgnoreBase]
        public sealed class Request : IRequest<ReactResponseListModel<TractPropertyAccountListItemReactModel>>
        {
            [TsNotNull, NotNull, ValidationType(typeof(BankruptcyPropertyAccount))]
            // ReSharper disable once CollectionNeverUpdated.Global
            public IList<string> ItemIds { get; set; } = new List<string>();
            [TsNotNull, NotNull, ValidationType(typeof(BankruptcyTract))]
            public string Id { get; set; } = "";
        }
    }
}