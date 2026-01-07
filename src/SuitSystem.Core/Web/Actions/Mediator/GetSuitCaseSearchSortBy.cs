using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Web.Actions.Suit;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
    public sealed class GetSuitCaseSearchSortBy : RequestHandler<GetSuitCaseSearchSortBy.Request, string>
    {
        private static string GetSortOrder(AdvancedSuitCaseSearchQueryModel searchModel)
        {
            var sortByTxt = searchModel.SortBy.Select(x => SuitCaseSearchSortBy.GetFor(x).Description).ToList().CombineAsEnglishSentence();
            var sortOrder = searchModel.OrderBy == OrderDirection.Ascending.Key ? "ordered by " : "ordered descending by ";
            return string.IsNullOrEmpty(sortByTxt) ? "ordered descending by " + SuitCaseSearchSortBy.FileDate.Description + " and " + SuitCaseSearchSortBy.CauseNumber.Description : sortOrder + sortByTxt;
        }

        protected override string Handle(Request request)
        {
            return GetSortOrder(request.Model);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<string>
        {
            public Request(AdvancedSuitCaseSearchQueryModel model)
            {
                Model = model;
            }

            public AdvancedSuitCaseSearchQueryModel Model { get; }
        }
    }
}