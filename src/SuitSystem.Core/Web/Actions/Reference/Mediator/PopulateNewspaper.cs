using System;

using JetBrains.Annotations;

using MediatR;

using MvbaMapper;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Mediator;

namespace SuitSystem.Core.Web.Actions.Reference.Mediator
{
    [UsedImplicitly]
    public sealed class PopulateNewspaper : RequestHandler<PopulateNewspaper.Request, Alert>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public PopulateNewspaper(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert Populate(IHavePopulateNewspaperFields source, Newspaper newspaper)
        {
            if (!source.IsValid<Newspaper>(out var alert))
            {
                return alert;
            }

            newspaper.MapFrom(source, x => x.Id, x=> x.County);

            {
                var (county, countyAlert) = _mediator.TryGetCountyOrAlert(source.County);
                if (county is null)
                {
                    return countyAlert;
                }

                newspaper.County = county;
            }

            newspaper.Address = _mediator.Send(new ConvertToAddress.Request(source.Address)).Result;
            newspaper.Fax = _mediator.Send(new ConvertToPhone.Request(source.Fax)).Result;
            newspaper.Phone = _mediator.Send(new ConvertToPhone.Request(source.Phone)).Result;
            newspaper.Inactive = false;
            newspaper.Comment = source.Comment;
            newspaper.ContactName = source.ContactName;
            newspaper.Email = source.Email;
            newspaper.PublicationDay = source.PublicationDay;

            return Alert.Empty();
        }

        protected override Alert Handle(Request request)
        {
            return Populate(request.Source, request.Newspaper);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            public Request(IHavePopulateNewspaperFields source, Newspaper newspaper)
            {
                Source = source;
                Newspaper = newspaper;
            }

            public IHavePopulateNewspaperFields Source { get; }
            public Newspaper Newspaper { get; }
        }
    }
}