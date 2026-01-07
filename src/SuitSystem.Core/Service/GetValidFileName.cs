using System.IO;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Extensions;

namespace SuitSystem.Core.Service
{
    [UsedImplicitly]
    public sealed class GetValidFileName : RequestHandler<GetValidFileName.Request, string>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetValidFileName(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        public static string CleanFileName([NotNull] string fileName)
        {
            var invalidFileNameChars = Path.GetInvalidFileNameChars().ToHashSet();
            var result = new string(fileName.Where(x => !invalidFileNameChars.Contains(x)).ToArray());
            return result;
        }

        private string Get([NotNull] string fileName, string fileExtensionWithoutDot, bool requestAppendDateTime)
        {
            var result = CleanFileName(fileName);
            if (requestAppendDateTime)
            {
                result += "." + _mediator.CurrentDateTime().ToString("yyyyMMdd.HHmmss");
            }

            return result + "." + fileExtensionWithoutDot;
        }

        protected override string Handle(Request request)
        {
            return Get(request.FileName, request.FileExtensionWithoutDot, request.AppendDateTime);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<string>
        {
            public Request(string fileName, string fileExtensionWithoutDot, bool appendDateTime = true)
            {
                FileName = fileName;
                FileExtensionWithoutDot = fileExtensionWithoutDot;
                AppendDateTime = appendDateTime;
            }

            public string FileName { get; }
            public string FileExtensionWithoutDot { get; }
            public bool AppendDateTime { get; }
        }
    }
}