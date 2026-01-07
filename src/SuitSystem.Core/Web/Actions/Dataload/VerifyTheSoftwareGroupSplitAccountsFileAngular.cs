using System.Diagnostics;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Dataload.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Dataload
{
    [UsedImplicitly]
    public sealed class VerifyTheSoftwareGroupSplitAccountsFileAngular : RequestHandler<VerifyTheSoftwareGroupSplitAccountsFileAngular.Request, Alert>
    {
        private readonly IMediator _mediator;

        [DebuggerStepThrough]
        public VerifyTheSoftwareGroupSplitAccountsFileAngular(IMediator mediator)
        {
            _mediator = mediator;
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }
            var result = _mediator.Send(new VerifyTheSoftwareGroupSplitAccountsFile.Request(request.SplitAccountsFile?.SelectedValue?.Key)).Result;
            return result.ToAlert();
        }

        [DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            public Request(DropDownListModel splitAccountsFile)
            {
                SplitAccountsFile = splitAccountsFile;
            }
            [TsNull, CanBeNull]
            public DropDownListModel SplitAccountsFile { get; }
        }
    }
}