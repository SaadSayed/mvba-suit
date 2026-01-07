using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Extensions;

namespace SuitSystem.Core.Web.Service
{
    public interface IHistoryUrlBuilder
    {
        string GetHistoryEventUrl(string partialUrl, int id, string text);
    }

    [UsedImplicitly]
    public class HistoryUrlBuilder : IHistoryUrlBuilder
    {
        private readonly IMediator _mediator;

        public HistoryUrlBuilder(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        public string GetHistoryEventUrl(string partialUrl, int id, string text)
        {
            var angularUrl = "";
            switch (partialUrl)
            {
                case "BankruptcyCase/Details":
                case "BankruptcyCase/Details/":
                    angularUrl = $"#/bankruptcy/{id}";
                    break;
                case "Case/Details":
                case "Case/Details/":
                    angularUrl = $"#/suitCase/{id}";
                    break;
                case "Defendant/Edit":
                case "Defendant/Edit/":
                    angularUrl = $"#/defendant/{id}";
                    break;
                case "Tract/Edit":
                case "Tract/Edit/":
                    var tract = _mediator.GetTract(id);
                    angularUrl = "#/tract/"+tract.Case.ControlNumber+"/"+tract.Id+"/edit";
                    break;
            }

            return $"<a href=\"/{angularUrl}\">{text}</a>";
        }
    }
}