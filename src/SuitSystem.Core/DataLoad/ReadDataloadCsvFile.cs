using System.Collections.Generic;
using System.IO;
using System.Linq;

using EtlGate;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Dataload;
using SuitSystem.Core.Extensions;

namespace SuitSystem.Core.DataLoad
{
    [UsedImplicitly]
    public sealed class ReadDataloadCsvFile : RequestHandler<ReadDataloadCsvFile.Request, DataLoadResult>
    {
        public static readonly string ErrorHasADifferentJurisdictionCode = "has a different Jurisdiction Code.";
        public static readonly string ErrorNoRecordsInDataLoadFile = "There are no records in the data_load file.";

        private readonly ICsvReader _csvReader;
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public ReadDataloadCsvFile(
            ICsvReader csvReader,
            IMediator mediator)
        {
            _csvReader = csvReader;
            _mediator = mediator;
        }

        public DataLoadResult ReadFrom(Stream stream)
        {
            var result = new DataLoadResult();
            var rows = _csvReader.ReadFrom(stream, FileType.EnterpriseDataloadCsvLineEnding + "\r\n", true);
            var jurisdictionCode = "";

            var lookups = new ValidationLookups
            {
                SubjurisdictionCodes = _mediator.GetAllSubjurisdictions().Select(x => x.SubjurisdictionCode).ToHashSet()
            };

            foreach (var row in rows)
            {
                var record = new DataLoadRecord(row);

                result.RecordsProcessed++;

                var errors = record.GetErrors(lookups);
                foreach (var error in errors)
                {
                    result.Errors.Add("Row " + result.RecordsProcessed + " error: " + error);
                }

                var recordJurisdictionCode = record.TryGetValue(DataLoadRecord.FieldNumber.JurisdictionCode);
                if (recordJurisdictionCode.Length > 0)
                {
                    if (jurisdictionCode.Length > 0)
                    {
                        if (recordJurisdictionCode != jurisdictionCode)
                        {
                            result.Errors.Add("Row " + result.RecordsProcessed + " " + ErrorHasADifferentJurisdictionCode);
                        }
                    }
                    else
                    {
                        jurisdictionCode = recordJurisdictionCode;
                    }
                }
            }

            if (result.RecordsProcessed == 0)
            {
                result.Errors.Add(ErrorNoRecordsInDataLoadFile);
            }

            return result;
        }

        protected override DataLoadResult Handle(Request request)
        {
            return ReadFrom(request.Stream);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<DataLoadResult>
        {
            public Request(Stream stream)
            {
                Stream = stream;
            }

            public Stream Stream { get; }
        }
    }

    public class ValidationLookups
    {
        public HashSet<string> SubjurisdictionCodes { get; set; }
    }
}