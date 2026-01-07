using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;

using CsvHelper.Configuration;

using JetBrains.Annotations;

using MediatR;

using MvbaCore.Services;

using SuitSystem.Core.Web.Actions.Dataload;

namespace SuitSystem.Core.Common.Dataload
{
    [UsedImplicitly]
    public sealed class LoadSpindleMediaSplitAccountsFile : RequestHandler<LoadSpindleMediaSplitAccountsFile.Request, Dictionary<string, List<SpindleMediaSplitAccountInfo>>>
    {
        public static readonly string RavenSourceString = "RAVEN";
        private readonly IFileSystemService _fileSystemService;

        [System.Diagnostics.DebuggerStepThrough]
        public LoadSpindleMediaSplitAccountsFile(
            IFileSystemService fileSystemService)
        {
            _fileSystemService = fileSystemService;
        }

        private IEnumerable<SpindleMediaSplitAccountInfo> LoadSplitAccounts(string splitAccountsFilePath)
        {
            if (string.IsNullOrEmpty(splitAccountsFilePath))
            {
                yield break;
            }

            using (var stream = _fileSystemService.OpenRead(splitAccountsFilePath))
            {
                var csv = new CsvHelper.CsvReader(new StreamReader(new BufferedStream(stream, 4096)), new CsvConfiguration(CultureInfo.CurrentCulture) { HasHeaderRecord = true, InjectionOptions = InjectionOptions.None });
                while (csv.Read())
                {
                    yield return new SpindleMediaSplitAccountInfo
                    {
                        Source = csv.GetField(0),
                        JurisdictionKey = csv.GetField(1),
                        TheirAccountNumber = csv.GetField(2),
                        OurSuffix = csv.GetField(3),
                        Name1 = csv.GetField(4),
                        Street1 = csv.GetField(5),
                        City = csv.GetField(6),
                        State = csv.GetField(7),
                        Zip = csv.GetField(8),
                    };
                }
            }
        }

        protected override Dictionary<string, List<SpindleMediaSplitAccountInfo>> Handle(Request request)
        {
            return LoadSplitAccounts(request.SplitAccountsFilePath)
                .Skip(1) // header
                .Where(x=>x.Source != RavenSourceString)
                .GroupBy(x => x.TheirAccountNumber)
                .ToDictionary(x => x.Key, x => x.ToList());
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Dictionary<string, List<SpindleMediaSplitAccountInfo>>>
        {
            public Request(string splitAccountsFilePath)
            {
                SplitAccountsFilePath = splitAccountsFilePath;
            }

            public string SplitAccountsFilePath { get; }
        }
    }
}