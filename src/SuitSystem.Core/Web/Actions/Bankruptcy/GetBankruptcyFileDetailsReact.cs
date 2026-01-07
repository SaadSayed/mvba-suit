using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Bankruptcy
{
    [UsedImplicitly]
    public sealed class GetBankruptcyFileDetailsReact : RequestHandler<GetBankruptcyFileDetailsReact.Request, ReactResponseModel<FileReactModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetBankruptcyFileDetailsReact(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private ReactResponseModel<FileReactModel> Get(string bankruptcyCaseId, string urlSafeKey)
        {
            var files = _mediator.Send(new ListBankruptcyFilesReact.Request(bankruptcyCaseId)).Result;
            var file = files.Items.FirstOrDefault(x => x.Key == urlSafeKey);
            if (file is null)
            {
                return new ReactResponseModel<FileReactModel>(null, Alert.Failure("Could not find the file with that key and bankruptcy case id."));
            }

            return new ReactResponseModel<FileReactModel>(file, Alert.Empty());
        }

        protected override ReactResponseModel<FileReactModel> Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new ReactResponseModel<FileReactModel>
                {
                    Alert = alert
                };
            }

            return Get(request.BankruptcyCaseId, request.Key);
        }

        [System.Diagnostics.DebuggerStepThrough]
        [ExportTsInterface, TsIgnoreBase]
        public sealed class Request : IRequest<ReactResponseModel<FileReactModel>>
        {
            [TsNotNull, ValidationRequireNonEmpty, NotNull]
            // ReSharper disable once AssignNullToNotNullAttribute
            public string Key { get; set; } = null;
            [TsNotNull, NotNull, ValidationType(typeof(BankruptcyCase))]
            // ReSharper disable once AssignNullToNotNullAttribute
            public string BankruptcyCaseId { get; set; } = null;
        }
    }
}