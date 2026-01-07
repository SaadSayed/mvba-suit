using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.Converters.DropDownLists;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Reference.Mediator
{
    [UsedImplicitly]
    public sealed class ConvertToCommonCoPlaintiffModel : RequestHandler<ConvertToCommonCoPlaintiffModel.Request, CommonCoPlaintiffModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public ConvertToCommonCoPlaintiffModel(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private CommonCoPlaintiffModel Convert(CommonCoPlaintiff source)
        {
            var coPlaintiffModel = new CommonCoPlaintiffModel();
            coPlaintiffModel.Address = _mediator.Send(new ConvertToReactUsAddressModel.Request(source?.Address)).Result;
            coPlaintiffModel.ScheduleDisplay = new KeyAndDescriptionReactModel(ScheduleDisplayType.ShowInTotal);
            if (!(source is null))
            {
                coPlaintiffModel.CanDownloadLabel = source.Address.CanPrintLabel();
                coPlaintiffModel.Id = source.Id.ToString();
                coPlaintiffModel.Name = source.Name;
                coPlaintiffModel.CanDownloadLabel = source.Address.CanPrintLabel();
                coPlaintiffModel.CountyIds = source.Counties.OrderBy(x => x.Name).Select(x => x.Key).ToList();
                coPlaintiffModel.ContactPersonName = source.ContactPersonName ?? "";
                coPlaintiffModel.ContactPersonTitle = source.ContactPersonTitle ?? "";
                coPlaintiffModel.CoPlaintiffType = CoPlaintiffTypesDropDownList.GetListItem(source.CoPlaintiffType);
                coPlaintiffModel.IncludeInJudgment = source.IncludeInJudgment;
                coPlaintiffModel.IncludeInLetters = source.IncludeInLetters;
                coPlaintiffModel.IncludeInPetition = source.IncludeInPetition;
                coPlaintiffModel.PetitionLanguage = source.PetitionLanguage;
                coPlaintiffModel.JudgmentLanguage = source.JudgmentLanguage;
                coPlaintiffModel.ScheduleDisplay = new KeyAndDescriptionReactModel(source.ScheduleDisplayType);

                coPlaintiffModel.AmountTypes = source.AmountTypes
                    .Select(x => _mediator.Send(new ConvertToCommonCoPlaintiffAmountTypeModel.Request(x)).Result)
                    .ToList();
            }

            return coPlaintiffModel;
        }

        protected override CommonCoPlaintiffModel Handle(Request request)
        {
            return Convert(request.Source);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<CommonCoPlaintiffModel>
        {
            public Request([CanBeNull] CommonCoPlaintiff source = null)
            {
                Source = source;
            }

            [CanBeNull]
            public CommonCoPlaintiff Source { get; }
        }
    }
}