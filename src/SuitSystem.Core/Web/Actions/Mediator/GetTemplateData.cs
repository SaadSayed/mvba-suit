using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Core.Xpertdoc.TemplateData;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
    public sealed class GetTemplateData : RequestHandler<GetTemplateData.Request, TemplateData>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetTemplateData(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private TemplateData Get(DocumentSelectorModel documentSelectorModel, Case @case = null, BankruptcyCase bankruptcyCase = null)
        {
            var templateData = _mediator.Send(new InitializeTemplateData.Request(documentSelectorModel, @case, bankruptcyCase)).Result;

            if (!(documentSelectorModel is null))
            {
                templateData.DocumentTypes = documentSelectorModel.DocumentTypes.Select(DocumentType.GetFor).ToList();
            }

            return templateData;
        }

        protected override TemplateData Handle(Request request)
        {
            return Get(request.DocumentSelectorModel, request.Case, request.BankruptcyCase);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<TemplateData>
        {
            public Request([CanBeNull] DocumentSelectorModel documentSelectorModel, Case @case = null, BankruptcyCase bankruptcyCase = null)
            {
                DocumentSelectorModel = documentSelectorModel;
                Case = @case;
                BankruptcyCase = bankruptcyCase;
            }

            [CanBeNull]
            public DocumentSelectorModel DocumentSelectorModel { get; }
            public Case Case { get; }
            public BankruptcyCase BankruptcyCase { get; }
        }
    }
}