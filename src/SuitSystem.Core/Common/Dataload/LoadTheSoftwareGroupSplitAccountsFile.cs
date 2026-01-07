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
    public sealed class LoadTheSoftwareGroupSplitAccountsFile : RequestHandler<LoadTheSoftwareGroupSplitAccountsFile.Request, Dictionary<string, List<TheSoftwareGroupSplitAccountInfo>>>
    {
        private readonly IFileSystemService _fileSystemService;

        [System.Diagnostics.DebuggerStepThrough]
        public LoadTheSoftwareGroupSplitAccountsFile(
            IFileSystemService fileSystemService)
        {
            _fileSystemService = fileSystemService;
        }

        private IEnumerable<TheSoftwareGroupSplitAccountInfo> LoadSplitAccounts(string splitAccountsFilePath)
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
                    //					{ "Source", x => x.Source },
                    //					{ "Jurisdiction Code", x => x.JurisdictionKey },
                    //					{ "Their Account Number", x => x.TheirAccountNumber },
                    //					{ "Our Suffix", x => x.OurSuffix },
                    //					{ "Their Geo Number", x => x.TheirGeoNumber },
                    //					{ "Name", x => x.Name },
                    //					{ "Street", x => x.Street },
                    //					{ "City", x => x.City },
                    //					{ "State", x => x.State },
                    //					{ "ZipCode", x => x.Zip },
                    //					{ "ZipPlus", x => x.ZipPlus },
                    yield return new TheSoftwareGroupSplitAccountInfo
                    {
                        Source = csv.GetField(0),
                        JurisdictionKey = csv.GetField(1),
                        TheirAccountNumber = csv.GetField(2),
                        OurSuffix = csv.GetField(3),
                        TheirGeoNumber = csv.GetField(4),
                        Name = csv.GetField(5),
                        Street = csv.GetField(6),
                        City = csv.GetField(7),
                        State = csv.GetField(8),
                        Zip = csv.GetField(9),
                        ZipPlus = csv.GetField(10),
                    };
                }
            }
        }

        protected override Dictionary<string, List<TheSoftwareGroupSplitAccountInfo>> Handle(Request request)
        {
            return LoadSplitAccounts(request.SplitAccountsFilePath).GroupBy(x => x.TheirAccountNumber).ToDictionary(x => x.Key, x => x.ToList());
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Dictionary<string, List<TheSoftwareGroupSplitAccountInfo>>>
        {
            public Request(string splitAccountsFilePath)
            {
                SplitAccountsFilePath = splitAccountsFilePath;
            }

            public string SplitAccountsFilePath { get; }
        }
    }
}