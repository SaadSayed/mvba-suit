using System.Collections.Generic;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service.YearTotalsReport;
using SuitSystem.Core.Xpertdoc.TemplateData;

namespace SuitSystem.Core.Service.BTotalsReport
{
    [UsedImplicitly]
    public sealed class ConvertToBTotalsTemplateData : RequestHandler<ConvertToBTotalsTemplateData.Request, BTotalsTemplateData>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public ConvertToBTotalsTemplateData(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private BTotalsTemplateData Convert(IEnumerable<YearTotalClient> source, BTotalsFormData formData)
        {
            var templateData = new BTotalsTemplateData
            {
                ClientName = formData.ClientName,
                CompanyName = SystemDefaults.CompanyName,
                CurrentDate = _mediator.CurrentDateTime(),
                PageData = _mediator.Send(new ConvertToYearTotalsPageDataList.Request(source)).Result,
                SelectedSubjurisdictions = formData.SelectedSubjurisdictions,
                DataLoadFileDate = formData.DataLoadFileDate?.ToString("d") ?? "Unknown",
                Holds = formData.HoldsByPriority.Join(", "),
                InsolventType = formData.InsolventType,
                SelectedPropertyAccountTypes = formData.SelectedPropertyAccountTypes
            };
            return templateData;
        }

        protected override BTotalsTemplateData Handle(Request request)
        {
            return Convert(request.Source, request.FormData);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<BTotalsTemplateData>
        {
            public Request([NotNull] IEnumerable<YearTotalClient> source, [NotNull] BTotalsFormData formData)
            {
                Source = source;
                FormData = formData;
            }

            public IEnumerable<YearTotalClient> Source { get; }
            public BTotalsFormData FormData { get; }
        }
    }
}