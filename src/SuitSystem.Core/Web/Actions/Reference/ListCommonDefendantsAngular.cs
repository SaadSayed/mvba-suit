using System.IO;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Reference.Mediator;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Core.Xpertdoc.Extensions.Domain;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class ListCommonDefendantsAngular : RequestHandler<ListCommonDefendantsAngular.Request, ListModel<CommonDefendantListItemModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public ListCommonDefendantsAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        protected override ListModel<CommonDefendantListItemModel> Handle(Request request)
        {
            var defendants = _mediator.GetAllCommonDefendants()
                .OrderBy(x => x.Description)
                .Select(GetCommonDefendantListItemModel)
                .ToList();
            return new ListModel<CommonDefendantListItemModel>(defendants);
        }

        private CommonDefendantListItemModel GetCommonDefendantListItemModel(CommonDefendant x)
        {
            return new CommonDefendantListItemModel
            {
                Id = x.Id.ToString(),
                Name = x.Name,
                Description = x.Description,
                Information = x.Information,
                Alias = x.Alias,
                ServiceAddress = x.ServiceAddress?.FormatUsingCommaSeparator() ?? "",
                ServiceParty = $"{x.ServiceParty} - {x.ServicePartyType.Description}",
                MailingAddress = string.IsNullOrEmpty(x.MailingAddress?.FormatUsingCommaSeparator()) ? "" : $"Mailing Address: {x.MailingAddress.FormatUsingCommaSeparator()}",
                SpecialInstructions = x.SpecialInstructions is null ? "" : $"Special Instructions: {x.SpecialInstructions}",
                Phone = x.Phone?.ToString() ?? "",
                Files = x.CommonDefendantFiles.Where(y => y.IsPublic).Select(y => GetEntityFileModel(y, x)).ToList(),
                HasFiles = x.CommonDefendantFiles.Any(y => y.IsPublic)
            };
        }

        // ReSharper disable once SuggestBaseTypeForParameter
        private EntityFileModel GetEntityFileModel(CommonDefendantFile y, CommonDefendant x)
        {
            var fileName = Path.GetFileNameWithoutExtension(y.FileName);
            return new EntityFileModel
            {
                Id = y.Id,
                FileName = y.FileName,
                Url = _mediator.Send(new GetEntityFile.Request(x.Id.ToString(), y.Id.ToString(), Core.Constants.FilePaths.UploadCommonDefendantDocumentsDirectory, fileName)).Result,
                Description = y.Description,
                EntityId = x.Id.ToString(),
                EntityType = nameof(CommonDefendant)
            };
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<ListModel<CommonDefendantListItemModel>>
        {
        }
    }
}