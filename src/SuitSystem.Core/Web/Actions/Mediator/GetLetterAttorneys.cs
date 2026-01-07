using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Service;
using SuitSystem.Core.Web.Models.JSON.DocumentGenerationModel;
using SuitSystem.Core.Xpertdoc.Extensions.Domain;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
    public sealed class GetLetterAttorneys : RequestHandler<GetLetterAttorneys.Request, List<LetterAttorneyModel>>
    {
        private static List<LetterAttorneyModel> Get(IEnumerable<CaseAttorney> attorneys)
        {
            return attorneys
                .Where(x => x.Attorney != null) // *** do not replace != with is check here
                .Select(GetLetterAttorneyModel)
                .ToList();
        }

        private static LetterAttorneyModel GetLetterAttorneyModel(CaseAttorney x)
        {
            return new LetterAttorneyModel
            {
                Key = x.CreateKey().ToString(),
                Name = x.Attorney.Name,
                Address = x.Attorney.Address?.FormatUsingCommaSeparator() ?? "",
                CauseNumber = x.Case.GetCaseNumber()
            };
        }

        protected override List<LetterAttorneyModel> Handle(Request request)
        {
            return Get(request.Attorneys);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<List<LetterAttorneyModel>>
        {
            public Request(IEnumerable<CaseAttorney> attorneys)
            {
                Attorneys = attorneys;
            }

            public IEnumerable<CaseAttorney> Attorneys { get; }
        }
    }
}