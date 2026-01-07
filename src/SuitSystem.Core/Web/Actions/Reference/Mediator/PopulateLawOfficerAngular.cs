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
    public sealed class PopulateLawOfficerAngular : RequestHandler<PopulateLawOfficerAngular.Request, Alert>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public PopulateLawOfficerAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert Populate(IHavePopulateLawOfficerFieldsAngular source, LawOfficer lawOfficer)
        {
            if (!source.IsValid<LawOfficer>(out var alert))
            {
                return alert;
            }

            if (source.County.SelectedValue is null || source.County.SelectedValue.Id == 0)
            {
                return Alert.Failure("Please select a County.");
            }

            var (county, countyAlert) = _mediator.TryGetCountyOrAlert(source.County.SelectedValue.Id.ToString());
            if (county is null)
            {
                return countyAlert;
            }

            lawOfficer.MapFrom(source, x => x.Id, x => x.PrecinctNumber, x => x.County, x => x.LawOfficerType);

            if (lawOfficer.Id == 0)
            {
                lawOfficer.County = county;
            }


            lawOfficer.Name = source.Name;
            lawOfficer.Address = _mediator.Send(new ConvertToAddress.Request(source.Address)).Result;
            lawOfficer.Fax = _mediator.Send(new ConvertToPhone.Request(source.Fax)).Result;
            lawOfficer.Phone = _mediator.Send(new ConvertToPhone.Request(source.Phone)).Result;
            lawOfficer.DateLastUpdated = _mediator.CurrentDateTime();
            lawOfficer.Comment = source.Comment;
            lawOfficer.LastUpdatedBy = _mediator.CurrentUser();

            return Alert.Empty();
        }

        protected override Alert Handle(Request request)
        {
            return Populate(request.Source, request.LawOfficer);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            public Request(LawOfficer lawOfficer, IHavePopulateLawOfficerFieldsAngular source)
            {
                LawOfficer = lawOfficer;
                Source = source;
            }

            public LawOfficer LawOfficer { get; }
            public IHavePopulateLawOfficerFieldsAngular Source { get; }
        }
    }
}