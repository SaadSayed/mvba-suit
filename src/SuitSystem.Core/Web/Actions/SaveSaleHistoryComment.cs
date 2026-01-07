using System;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions
{
    [UsedImplicitly]
    public sealed class SaveSaleHistoryComment : RequestHandler<SaveSaleHistoryComment.Request, Alert>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public SaveSaleHistoryComment(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert UpdateComment(SaleEvent saleEvent, string requestComment)
        {
            saleEvent.Details = requestComment;
            var alert = _mediator.SaveToSqlServer(saleEvent);
            if (!alert.IsSuccess())
            {
                return alert;
            }

            return alert.ToAlert("Comment was successfully updated.");
        }

        private Alert CreateComment(Sale sale, string requestComment)
        {
            var saleEvent = new SaleEvent
            {
                Sale = sale,
                CreateDate = _mediator.CurrentDateTime(),
                CreatedBy = _mediator.CurrentUser(),
                Details = requestComment,
                Event = SaleEventType.Comment,
                EventDate = _mediator.CurrentDateTime()
            };
            _mediator.SaveToSqlServer(saleEvent);
            sale.SaleHistory.Add(saleEvent);
            var notification = _mediator.SaveToSqlServer(sale);

            return notification.ToAlert("Comment was successfully saved.");
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }

            if (request.Comment.Trim().Length == 0)
            {
                return Alert.Failure("Please enter a comment.");
            }

            var (saleEvent, _) = _mediator.TryGetSaleEventOrAlert(request.Id); // checked
            if (!(saleEvent is null))
            {
                return UpdateComment(saleEvent, request.Comment);
            }

            var (sale, _) = _mediator.TryGetSaleOrAlert(request.EntityId); // checked
            if (!(sale is null))
            {
                return CreateComment(sale, request.Comment);
            }

            return Alert.Failure("Sale Id or Sale Event Id must be provided.");
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            [TsNull, CanBeNull, ValidationType(typeof(Sale))]
            public string EntityId { get; set; }
            [TsNull, CanBeNull, ValidationType(typeof(SaleEvent)), ValidationReplaceZeroValueWithNull]
            public string Id { get; set; }
            [TsNotNull, NotNull, ValidationRequireNonEmpty]
            public string Comment { get; set; } = "";
        }
    }
}