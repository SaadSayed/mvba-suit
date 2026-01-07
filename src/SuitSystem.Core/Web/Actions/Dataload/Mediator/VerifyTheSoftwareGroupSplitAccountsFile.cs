using System.IO;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaCore;

using SuitSystem.Core.Common.Dataload;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service.Mediator;

namespace SuitSystem.Core.Web.Actions.Dataload.Mediator
{
    [UsedImplicitly]
    public sealed class VerifyTheSoftwareGroupSplitAccountsFile : RequestHandler<VerifyTheSoftwareGroupSplitAccountsFile.Request, Notification>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public VerifyTheSoftwareGroupSplitAccountsFile(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Notification VerifyFile(string splitAccountsFileName)
        {
            if (!string.IsNullOrEmpty(splitAccountsFileName))
            {
                var dataloadDirectory = _mediator.Send(new GetDataloadDirectory.Request()).Result;
                var splitAccountsFilePath = Path.Combine(dataloadDirectory, splitAccountsFileName);
                if (!_mediator.FileExists(splitAccountsFilePath))
                {
                    return Notification.ErrorFor("Cannot find dataload split accounts file '" + splitAccountsFilePath + "'");
                }
                var splitAccountsLookup = _mediator.Send(new LoadTheSoftwareGroupSplitAccountsFile.Request(splitAccountsFilePath)).Result;
                foreach (var key in
                         from kvp in splitAccountsLookup
                         let duplicateSuffixes = kvp.Value.Select(x => x.OurSuffix).GroupBy(x => x).Where(x => x.Count() > 1).ToList()
                         where duplicateSuffixes.Any()
                         select kvp.Key)
                {
                    return Notification.ErrorFor("Account " + key + " in the split accounts file has multiple suffixes.");
                }
            }

            return Notification.Empty;
        }

        protected override Notification Handle(Request request)
        {
            return VerifyFile(request.SplitAccountsFileName);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Notification>
        {
            public Request(string splitAccountsFileName)
            {
                SplitAccountsFileName = splitAccountsFileName;
            }

            public string SplitAccountsFileName { get; }
        }
    }
}