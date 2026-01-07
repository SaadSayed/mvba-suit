using System;
using System.IO;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Service.Mediator;

namespace SuitSystem.Core.Mediator
{
    [UsedImplicitly]
    public sealed class MoveFileToDirectory : RequestHandler<MoveFileToDirectory.Request>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public MoveFileToDirectory(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        protected override void Handle(Request request)
        {
            // ReSharper disable once AssignNullToNotNullAttribute
            _mediator.Send(new CopyFile.Request(request.FullSourcePath, Path.Combine(request.DestinationDirectory, Path.GetFileName(request.FullSourcePath)), request.RemoveIfDestinationExists, true)).Wait();
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest
        {
            // ReSharper disable once MemberCanBePrivate.Global
            public readonly Func<bool> CheckIfRunning;

            public Request(string fullSourcePath, string destinationDirectory, bool removeIfDestinationExists = false, Func<bool> checkIfRunning = null)
            {
                CheckIfRunning = checkIfRunning ?? (() => true);
                FullSourcePath = fullSourcePath;
                DestinationDirectory = destinationDirectory;
                RemoveIfDestinationExists = removeIfDestinationExists;
            }

            public string FullSourcePath { get; }
            public string DestinationDirectory { get; }
            public bool RemoveIfDestinationExists { get; }
        }
    }
}