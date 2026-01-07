using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;

using CsvHelper.Configuration;

using JetBrains.Annotations;

using MediatR;

using MvbaCore.Services;

using SuitSystem.Core.Common.Messaging.SuitSystem.Messages;
using SuitSystem.Core.Extensions;

namespace SuitSystem.Core.Common.Dataload
{
    [UsedImplicitly]
    public sealed class ReadFromMapoutFile : RequestHandler<ReadFromMapoutFile.Request, IEnumerable<MapoutFileRecord>>
    {
        private readonly IFileSystemService _fileSystemService;
        private readonly IMediator _mediator;

        [DebuggerStepThrough]
        public ReadFromMapoutFile(
            IFileSystemService fileSystemService,
            IMediator mediator)
        {
            _fileSystemService = fileSystemService;
            _mediator = mediator;
        }

        private IEnumerable<MapoutFileRecord> ReadFrom(string filePath)
        {
            var deleteSource = false;
            if (filePath.EndsWith(".7z"))
            {
                var tempFile = _mediator.Send(new ExtractFileFrom7ZipArchive.Request(filePath, Path.GetFileNameWithoutExtension(filePath))).Result;

                filePath = tempFile;
                deleteSource = true;
            }

            using (var stream = _fileSystemService.OpenRead(filePath))
            {
                foreach (var item in ReadFrom(stream))
                {
                    yield return item;
                }
            }

            if (deleteSource)
            {
                _mediator.DeleteFile(filePath);
            }
        }

        public static IEnumerable<MapoutFileRecord> ReadFrom(Stream stream)
        {
            var csv = new CsvHelper.CsvReader(new StreamReader(new BufferedStream(stream, 4096)), new CsvConfiguration(CultureInfo.CurrentCulture) { HasHeaderRecord = false, InjectionOptions = InjectionOptions.None });
            var djCosmosIntermediateFileColumns = MapoutFileColumn.GetAll().ToArray();
            while (csv.Read())
            {
                var account = new MapoutFileRecord();
                foreach (var column in djCosmosIntermediateFileColumns)
                {
                    column.SetValue(account, csv.GetField(column.ColumnIndex));
                }

                yield return account;
            }
        }

        protected override IEnumerable<MapoutFileRecord> Handle(Request request)
        {
            return ReadFrom(request.FilePath);
        }

        [DebuggerStepThrough]
        public sealed class Request : IRequest<IEnumerable<MapoutFileRecord>>
        {
            public Request([NotNull] string filePath)
            {
                FilePath = filePath;
            }

            [NotNull]
            public string FilePath { get; }
        }
    }

    public class MapoutFileRecord
    {
        [CanBeNull]
        public string AccountNumber { get; set; }
        [CanBeNull]
        public string Bankruptcy { get; set; }
        public decimal BaseTax { get; set; }
        [CanBeNull]
        public string CancelIndicator { get; set; }
        [CanBeNull]
        public string Cause { get; set; }
        [CanBeNull]
        public string Comment { get; set; }
        [CanBeNull]
        public string GeoNumber { get; set; }
        [CanBeNull]
        public string HoldIndicator { get; set; }
        [CanBeNull]
        public string Id { get; set; }
        public decimal? InterestSinkingTax { get; set; }
        [CanBeNull]
        public string JudgmentDate { get; set; }
        [CanBeNull]
        public string JudgmentFromYear { get; set; }
        [CanBeNull]
        public string JudgmentToYear { get; set; }
        [CanBeNull]
        public string JurisCause { get; set; }
        [CanBeNull]
        public string JurisdictionCode { get; set; }
        public string LastPersonToUpdate { get; set; }
        public string FileDate { get; set; }
        public string Law3311Flag { get; set; }
        [CanBeNull]
        public string LegalDescription { get; set; }
        [CanBeNull]
        public LegalInfo LegalInfo { get; set; }
        [CanBeNull]
        public Address MailingAddress { get; set; }
        public decimal? MaintenanceOperationsTax { get; set; }
        public string Name1 { get; set; }
        public string Name2 { get; set; }
        public decimal? OriginalTax { get; set; }
        [CanBeNull]
        public string PaidIndicator { get; set; }
        [CanBeNull]
        public string PayoutDay { get; set; }
        [CanBeNull]
        public string PayoutMonth { get; set; }
        [CanBeNull]
        public string PayoutYear { get; set; }
        [CanBeNull]
        public string Receipt { get; set; }
        [CanBeNull]
        public string ReturnIndicator { get; set; }
        [CanBeNull]
        public string RollbackSupDate { get; set; }
        [CanBeNull]
        public string RollbackSupIndicator { get; set; }
        [CanBeNull]
        public Address SitusAddress { get; set; }
        [CanBeNull]
        public string SubjurisdictionCode { get; set; }
        [CanBeNull]
        public string SueIndicator { get; set; }
        [CanBeNull]
        public string TaxRollKey { get; set; }
        [CanBeNull]
        public string PropertyType { get; set; }
        [CanBeNull]
        public string TaxYear { get; set; }
        public Dictionary<string, string> ColumnsWithErrors { get; } = new Dictionary<string, string>();
        public string TheirSubjurisdictionCode { get; set; }
        public bool TheirSubjurisdictionCodeIsMarkedIgnore { get; set; }
        public string OriginalName1 { get; set; }
        public bool IsBpp { get; set; }

        public string AccountSequenceNumber { get; set; }
        public bool AppendSuffix { get; set; }
        [CanBeNull]
        public string ReasonNotToWrite { get; set; }

        public string NormalizedAccountNumber => AccountNumber?.Trim().ToUpper() ?? string.Empty;
        public string NormalizedGeoNumber => GeoNumber?.Trim().ToUpper() ?? string.Empty;
        public string NormalizedTaxYear => TaxYear?.Trim().ToUpper() ?? string.Empty;

    }
}