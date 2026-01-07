using System;
using System.Collections.Generic;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions
{
    [UsedImplicitly]
    public sealed class GenerateEFilingCsvAngular : RequestHandler<GenerateEFilingCsvAngular.Request, Alert>
    {
        public const int MaxItems = 10000;
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GenerateEFilingCsvAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert Generate(EFileTexasFilingRequestModel requestModel)
        {
            if (requestModel.FilingCount < 1 && (requestModel.SelectedFilings is null || requestModel.SelectedFilings.Count == 0))
            {
                return Alert.Failure("Please enter a number greater than 0");
            }

            if (requestModel.FilingCount > MaxItems)
            {
                return Alert.Failure("Please enter a number less than " + MaxItems);
            }

            var filings = GetFilings(requestModel);
            var alert = _mediator.Send(new WriteEfilingCsv.Request(filings)).Result;
            return alert;
        }

        private IReadOnlyList<EFileTexasDocumentFilingModel> GetFilings(EFileTexasFilingRequestModel requestModel)
        {
            requestModel.PageNumber = 0;
            if (requestModel.FilingCount > 0)
            {
                requestModel.PageSize = Math.Min(MaxItems, requestModel.FilingCount);
            }
            else if (!(requestModel.SelectedFilings is null) && requestModel.SelectedFilings.Count > 0)
            {
                requestModel.PageSize = requestModel.SelectedFilings.Count;
            }

            var result = _mediator.Send(new SearchEFileTexasFilingsAngular.Request(requestModel)).Result;
            return result.List;
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }
            return Generate(request.RequestModel);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            public Request(EFileTexasFilingRequestModel requestModel)
            {
                RequestModel = requestModel;
            }

            [TsNotNull, NotNull]
            public EFileTexasFilingRequestModel RequestModel { get; }
        }
    }
}