using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
    public sealed class GetBatchName : RequestHandler<GetBatchName.Request, string>
    {
        private static string GetBatchId(string batchName)
        {
            var cleanBatchName = GetValidFileName.CleanFileName(batchName);
            if (cleanBatchName.Length > 30)
            {
                cleanBatchName = cleanBatchName.Substring(0, 30);
            }

            return cleanBatchName.ToIdFormattedString();
        }

        protected override string Handle(Request request)
        {
            return GetBatchId(request.BatchName);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<string>
        {
            public Request([NotNull] string batchName)
            {
                BatchName = batchName;
            }

            public string BatchName { get; }
        }
    }
}