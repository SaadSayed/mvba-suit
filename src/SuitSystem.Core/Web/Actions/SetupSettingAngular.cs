using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions
{
    [UsedImplicitly]
    public sealed class SetupSettingAngular : RequestHandler<SetupSettingAngular.Request, SettingIndexModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public SetupSettingAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private SettingIndexModel Get(string query)
        {
            var model = _mediator.Send(new SetupSettingsAngular.Request()).Result;
            var searchTerms = query.Split(' ').ToList();
            var searchSettingList = new SearchSettingList(_mediator.Send(new ParseSaleOrSettingSearchTerms.Request(searchTerms)).Result);
            if (searchSettingList.County is null && searchSettingList.Year is null && searchSettingList.Month is null)
            {
                model.Alert = Alert.Failure("No results found for the search term " + query);
            }

            // ReSharper disable once PossibleNullReferenceException
            if (searchSettingList.County.Id > 0)
            {
                model.Filter.County.SelectedValue = GetCountiesDropDownList.GetItem(searchSettingList.County);
            }

            if (searchSettingList.Month.HasValue)
            {
                model.Filter.Month.SelectedValue = GetMonthsDropDownList.GetItem(searchSettingList.Month);
            }

            if (searchSettingList.Year.HasValue)
            {
                model.Filter.Year.SelectedValue = model.Filter.Year.Values.FirstOrDefault(x => x.Id == searchSettingList.Year);
            }

            return model;
        }

        protected override SettingIndexModel Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new SettingIndexModel
                {
                    Alert = alert
                };
            }
            return Get(request.Query);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<SettingIndexModel>
        {
            public Request(string query)
            {
                Query = query;
            }

            [TsNotNull, NotNull, ValidationRequireNonEmpty]
            public string Query { get; }
        }
    }
}