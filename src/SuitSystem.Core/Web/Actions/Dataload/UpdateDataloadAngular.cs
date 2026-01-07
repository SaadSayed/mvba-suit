using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Extensions;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Dataload
{
    [UsedImplicitly]
    public sealed class UpdateDataloadAngular : RequestHandler<UpdateDataloadAngular.Request, Alert>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public UpdateDataloadAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert Save(Core.Service.EnterpriseData.Dataload dataload, Request request)
        {
            var fileDate = request.DataloadFileDate.GetDate();

            var dataloadFileDate = fileDate.Date;
            var currentDate = _mediator.CurrentDate();
            if (dataloadFileDate > currentDate)
            {
                // min date checked in TryGetDateOrAlert
                return Alert.Failure("File Date year must be between " + Core.Constants.Years.MinDateYear + " and " + currentDate.Year + ".");
            }

            var dateReceived = request.DateReceived.GetDate();
            {
                if (dateReceived > currentDate)
                {
                    return Alert.Failure("Received Date year must be between " + Core.Constants.Years.MinDateYear + " and " + currentDate.Year + ".");
                }
            }

            dataload.LoadComments = request.LoadComments;
            dataload.TypeOfFile = request.TypeOfFile;
            dataload.YearsInFile = request.YearsInFile;
            dataload.Source = request.Source;
            dataload.DateReceived = dateReceived;
            dataload.FileName = request.DataloadFileName;
            dataload.FileDate = fileDate;
            dataload.PurposeOfFile = request.PurposeOfFile;
            dataload.IsManualEntry = request.IsManualEntry;
            var result = _mediator.SaveToRavenDb(dataload);
            if (!result.IsSuccess())
            {
                return Alert.Failure(result.Text);
            }

            return Alert.Success("Dataload was updated.");
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }

            var dataload = _mediator.TryGetDataload(request.DataloadEventKey);
            if (dataload is null)
            {
                return Alert.Failure("Dataload not found.");
            }
            return Save(dataload, request);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            public string DataloadEventKey { get; set; }
            [TsNotNull, NotNull, ValidationType(FieldValidationType.Date)]
            public string DataloadFileDate { get; set; } = "";
            public string DataloadFileName { get; set; }
            [TsNotNull, NotNull, ValidationType(FieldValidationType.Date)]
            public string DateReceived { get; set; } = "";
            public bool IsManualEntry { get; set; }
            public string LoadComments { get; set; }

            public string Source { get; set; }
            public string TypeOfFile { get; set; }
            public string PurposeOfFile { get; set; }
            public string YearsInFile { get; set; }
        }
    }
}