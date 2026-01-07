using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Messaging.SuitSystem.Messages;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
    public sealed class ConvertToMessageAddress : RequestHandler<ConvertToMessageAddress.Request, Address>
    {
        private static Address Convert(Core.Domain.Address source)
        {
            return new Address
            {
                CareOf = source.CareOf,
                Street = source.Street,
                City = source.City,
                State = source.State?.Key,
                ZipCode = source.ZipCode,
                ZipPlus = source.ZipPlus
            };
        }

        protected override Address Handle(Request request)
        {
            return Convert(request.Source);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Address>
        {
            public Request(Core.Domain.Address source)
            {
                Source = source;
            }

            public Core.Domain.Address Source { get; }
        }
    }
}