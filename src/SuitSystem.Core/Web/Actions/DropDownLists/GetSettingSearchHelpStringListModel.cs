using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.DropDownLists
{
    [UsedImplicitly]
    public sealed class GetSettingSearchHelpStringListModel : RequestHandler<GetSettingSearchHelpStringListModel.Request, StringListModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetSettingSearchHelpStringListModel(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private StringListModel Get()
        {
            var settings = _mediator.GetAllSettings().ToList();
            var settingCounties = settings.Select(x => x.County.Name).Distinct();
            var settingYears = settings.Select(x => x.SettingDate.Year.ToString()).Distinct();
            var settingMonthsAndYears = settings.Select(x => $"{x.SettingDate:MMMM} {x.SettingDate.Year}").Distinct();
            var settingSearchTermsWithMonthAndYear = settings.Select(x => x.SearchTermWithYearAndMonth).Distinct();
            var settingSearchTermsWithYear = settings.Select(x => x.SearchTermWithYear).Distinct();
            var searchTerms = settingCounties.Concat(settingYears).Concat(settingMonthsAndYears).Concat(settingSearchTermsWithYear).Concat(settingSearchTermsWithMonthAndYear);
            return new StringListModel(searchTerms);
        }

        protected override StringListModel Handle(Request request)
        {
            return Get();
        }

        [ExportTsInterface, TsIgnoreBase]
        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<StringListModel>
        {
        }
    }
}