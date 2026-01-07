using System.Diagnostics;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Reference.Mediator
{
    [UsedImplicitly]
    public sealed class GetLetterPhoneNumberTypesRadioButtonList : RequestHandler<GetLetterPhoneNumberTypesRadioButtonList.Request, SemanticRadioButtonListModel>
    {
        // ReSharper disable once MemberCanBePrivate.Global
        public static RadioButtonListItemModel GetItem(LetterPhoneNumberType phoneType, Jurisdiction jurisdiction)
        {
            return new RadioButtonListItemModel(phoneType.Key, $"{phoneType.Description}: {phoneType.GetPhoneNumberIfValid(jurisdiction)}");
        }

        protected override SemanticRadioButtonListModel Handle(Request request)
        {
            var model = new SemanticRadioButtonListModel
            {
                Values = LetterPhoneNumberType.GetAll()
                    .OrderBy(x => x.DisplayOrderNumber)
                    .Where(x => !(x.GetPhoneNumberIfValid(request.Jurisdiction) is null))
                    .Select(x => GetItem(x, request.Jurisdiction))
                    .ToList(),
                SelectedKey = LetterPhoneNumberType.GetAll()
                    .FirstOrDefault(x => !(x.GetPhoneNumberIfValid(request.Jurisdiction) is null) && !string.IsNullOrEmpty(request.SelectedPhoneNumber)
                        ? x.GetPhoneNumberIfValid(request.Jurisdiction) == request.SelectedPhoneNumber
                        : x.Key == request.Jurisdiction.DefaultLetterPhoneNumberType?.Key)
                    ?.Key
            };
            return model;
        }

        [DebuggerStepThrough]
        public sealed class Request : IRequest<SemanticRadioButtonListModel>
        {
            public Request(string selectedPhoneNumber, Jurisdiction jurisdiction)
            {
                SelectedPhoneNumber = selectedPhoneNumber;
                Jurisdiction = jurisdiction;
            }

            public string SelectedPhoneNumber { get; }
            public Jurisdiction Jurisdiction { get; }
        }
    }
}