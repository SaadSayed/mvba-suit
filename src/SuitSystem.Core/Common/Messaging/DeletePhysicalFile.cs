using System.IO;

using JetBrains.Annotations;

using MediatR;

namespace SuitSystem.Core.Common.Messaging
{
    [UsedImplicitly]
    public sealed class DeletePhysicalFile : RequestHandler<DeletePhysicalFile.Request>
    {
        private static void Delete(string filePath)
        {
            File.Delete(filePath);
        }

        protected override void Handle(Request request)
        {
            Delete(request.FilePath);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest
        {
            public Request(string filePath)
            {
                FilePath = filePath;
            }

            public string FilePath { get; }
        }
    }
}