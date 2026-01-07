using System;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;

namespace SuitSystem.Core.Web.Models.Converters.Suit
{
    [UsedImplicitly]
    public sealed class ConvertToSaleEvent : RequestHandler<ConvertToSaleEvent.Request, SaleEvent>
    {
        private static SaleEvent Convert(User user, DateTime createDate, Sale sale, DocumentType documentType, string @for, int? referenceId)
        {
            var saleEvent = new SaleEvent
            {
                CreatedBy = user,
                CreateDate = createDate,
                EventDate = createDate,
                Sale = sale,
                Event = SaleEventType.DocumentCreated,
                Details = @for,
                ReferenceId = referenceId,
                Document = documentType
            };
            return saleEvent;
        }

        protected override SaleEvent Handle(Request request)
        {
            return Convert(request.User, request.CreateDate, request.Sale, request.DocumentType, request.For, request.ReferenceId);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<SaleEvent>
        {
            public Request([NotNull] User user, DateTime createDate, [NotNull] Sale sale, [NotNull] DocumentType documentType, [CanBeNull] string @for = null, [CanBeNull] int? referenceId = null)
            {
                User = user;
                CreateDate = createDate;
                Sale = sale;
                DocumentType = documentType;
                For = @for;
                ReferenceId = referenceId;
            }

            [NotNull]
            public User User { get; }
            public DateTime CreateDate { get; }
            [NotNull]
            public Sale Sale { get; }
            [NotNull]
            public DocumentType DocumentType { get; }
            [CanBeNull]
            public string For { get; }
            [CanBeNull]
            public int? ReferenceId { get; }
        }
    }
}