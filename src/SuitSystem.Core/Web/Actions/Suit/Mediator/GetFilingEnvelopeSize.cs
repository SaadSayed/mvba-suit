using System.IO;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Service.eFileTexas;

namespace SuitSystem.Core.Web.Actions.Suit.Mediator
{
    [UsedImplicitly]
    public sealed class GetFilingEnvelopeSize : RequestHandler<GetFilingEnvelopeSize.Request, decimal>
    {
        private const string BaseDirectoryKey = "SuitSystem.UploadTexFilingsDirectory";

        private readonly IEFileTexasFileSystemService _eFileTexasFileSystemService;

        [System.Diagnostics.DebuggerStepThrough]
        public GetFilingEnvelopeSize(
            IEFileTexasFileSystemService eFileTexasFileSystemService)
        {
            _eFileTexasFileSystemService = eFileTexasFileSystemService;
        }

        private decimal Exec(EFileTexasCaseFilingEnvelope eFileTexasCaseFilingEnvelope)
        {
            var directoryStructure = _eFileTexasFileSystemService.GetCaseDirectory(eFileTexasCaseFilingEnvelope.Case, BaseDirectoryKey, eFileTexasCaseFilingEnvelope.Case.ControlNumber);
            var filingEnvelop = Path.Combine(directoryStructure, eFileTexasCaseFilingEnvelope.EnvelopeName);
            try
            {
                // todo make this use IFileSystemService
                var files = Directory.GetFiles(filingEnvelop, "*.pdf", SearchOption.AllDirectories);
                return files.Select(x => new FileInfo(x)).Sum(x => x.Length);
            }
            catch
            {
                return 0;
            }
        }

        protected override decimal Handle(Request request)
        {
            return Exec(request.EFileTexasCaseFilingEnvelope);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<decimal>
        {
            public Request(EFileTexasCaseFilingEnvelope eFileTexasCaseFilingEnvelope)
            {
                EFileTexasCaseFilingEnvelope = eFileTexasCaseFilingEnvelope;
            }

            public EFileTexasCaseFilingEnvelope EFileTexasCaseFilingEnvelope { get; }
        }
    }
}