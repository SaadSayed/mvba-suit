using System;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service.Uploads;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Suit.Mediator
{
    [UsedImplicitly]
    public sealed class CaseEventToEventDescriptionModel : RequestHandler<CaseEventToEventDescriptionModel.Request, EventDescriptionModelForAngular>
    {
        public const string Rollup = "rollup";
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public CaseEventToEventDescriptionModel(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private EventDescriptionModelForAngular BuildDescription(CaseEvent caseEvent)
        {
            if (string.IsNullOrEmpty(caseEvent.Details) && !caseEvent.Event.RollUp)
            {
                return new EventDescriptionModelForAngular(caseEvent.Event.GetCaseEventDescription(caseEvent.Document, null, SuitType.Suit, null));
            }

            if (caseEvent.Document != DocumentType.None)
            {
                if (string.IsNullOrEmpty(caseEvent.Details))
                {
                    return new EventDescriptionModelForAngular(caseEvent.Event.GetCaseEventDescription(caseEvent.Document, null, SuitType.Suit, null));
                }

                if (caseEvent.Document == DocumentType.Citation ||
                    caseEvent.Document == DocumentType.CitationByPosting ||
                    caseEvent.Document == DocumentType.CitationByPublication)
                {
                    var description = $"{caseEvent.Event.GetCaseEventDescription(caseEvent.Document, null, SuitType.Suit, null)} for {caseEvent.Details}";
                    // ReSharper disable once PossibleInvalidOperationException
                    if (caseEvent.ReferenceId is null || _mediator.TryGetCitation(caseEvent.ReferenceId.Value) is null)
                    {
                        return new EventDescriptionModelForAngular(description);
                    }

                    return new EventDescriptionModelForAngular(Core.Constants.Routes.CitationEdit(caseEvent.Case.Id, caseEvent.ReferenceId.Value), description);
                }

                if (caseEvent.Document == DocumentType.NoticeOfSale || caseEvent.Document == DocumentType.NoticeOfSaleCoverLetter ||
                    caseEvent.Document == DocumentType.BidSheet || caseEvent.Document == DocumentType.SheriffsReturn)
                {
                    return new EventDescriptionModelForAngular(Core.Constants.Routes.SaleEdit(caseEvent.ReferenceId.ToString()), $"{caseEvent.Event.GetCaseEventDescription(caseEvent.Document, null, SuitType.Suit, null)} for {caseEvent.Details}");
                }

                if (caseEvent.Document == DocumentType.SheriffsDeed)
                {
                    if (caseEvent.ReferenceId.HasValue)
                    {
                        var saleTract = _mediator.TryGetSaleTract(caseEvent.ReferenceId.Value);
                        return saleTract is null
                            ? new EventDescriptionModelForAngular($"{caseEvent.Event.GetCaseEventDescription(caseEvent.Document, null, SuitType.Suit, null)} for {caseEvent.Details}")
                            : new EventDescriptionModelForAngular(Core.Constants.Routes.SaleTractEdit(saleTract.Sale.Id, saleTract.Id), $"{caseEvent.Event.GetCaseEventDescription(caseEvent.Document, null, SuitType.Suit, null)} for {caseEvent.Details}");
                    }
                }

                return new EventDescriptionModelForAngular($"{caseEvent.Event.GetCaseEventDescription(caseEvent.Document, null, SuitType.Suit, null)} for {caseEvent.Details}");
            }

            if (caseEvent.Event == SuitCaseEventType.TractDismissed ||
                caseEvent.Event == SuitCaseEventType.TractReleased ||
                caseEvent.Event == SuitCaseEventType.TractAddedToCase ||
                caseEvent.Event == SuitCaseEventType.TractDeactivatedInCase ||
                caseEvent.Event == SuitCaseEventType.TractReactivatedInCase)
            {
                return caseEvent.ReferenceId.HasValue
                    ? new EventDescriptionModelForAngular(Core.Constants.Routes.TractEditFromHistory(caseEvent.Case.Id, caseEvent.ReferenceId.Value), $"{caseEvent.Event.GetCaseEventDescription(caseEvent.Document, null, SuitType.Suit, null)}: {caseEvent.Details}")
                    : new EventDescriptionModelForAngular($"{caseEvent.Event.GetCaseEventDescription(caseEvent.Document, null, SuitType.Suit, null)}: {caseEvent.Details}");
            }

            if (caseEvent.Event == SuitCaseEventType.TractRemovedFromCase)
            {
                return new EventDescriptionModelForAngular($"{caseEvent.Event.GetCaseEventDescription(caseEvent.Document, null, caseEvent.Case.SuitType, null)}: {caseEvent.Details}");
            }

            if (caseEvent.Event == SuitCaseEventType.DefendantDismissed ||
                caseEvent.Event == SuitCaseEventType.DefendantReleased)
            {
                return caseEvent.ReferenceId.HasValue
                    ? new EventDescriptionModelForAngular(Core.Constants.Routes.DefendantEditFromHistory(caseEvent.Case.Id, caseEvent.ReferenceId.Value), $"{caseEvent.Event.GetCaseEventDescription(caseEvent.Document, null, SuitType.Suit, null)}: {caseEvent.Details}")
                    : new EventDescriptionModelForAngular($"{caseEvent.Event.GetCaseEventDescription(caseEvent.Document, null, SuitType.Suit, null)}: {caseEvent.Details}");
            }

            if (caseEvent.Event == SuitCaseEventType.BankruptciesSearched)
            {
                if (string.IsNullOrEmpty(caseEvent.Details))
                {
                    return new EventDescriptionModelForAngular("Searched Bankruptcy");
                }

                var names = caseEvent.Details.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries).OrderBy(x => x).ToArray();
                var namesToUse = string.Join("\n", names.Take(10).ToArray());
                var nameCount = names.Length > 10 ? "\nand " + (names.Length - 10) + " more." : "";
                return new EventDescriptionModelForAngular("Searched Bankruptcy for:\n" + namesToUse + nameCount);
            }

            if (caseEvent.Event == SuitCaseEventType.Comment)
            {
                return GetComment(caseEvent);
            }

            if (caseEvent.Event == SuitCaseEventType.DefendantComment)
            {
                string defendantName = "Unknown";
                if (!(caseEvent.ReferenceId is null))
                {
                    var defendant = _mediator.TryGetDefendant(caseEvent.ReferenceId.Value);
                    if (!(defendant is null) && !string.IsNullOrEmpty(defendant.Name))
                    {
                        defendantName = defendant.Name;
                    }
                }

                return new EventDescriptionModelForAngular(Core.Constants.Routes.DefendantEditFromHistory(caseEvent.Case.Id, caseEvent.ReferenceId ?? 0), $"{defendantName}: {caseEvent.Details}")
                {
                    IsComment = CanChangeComment(caseEvent)
                };
            }

            if (caseEvent.Event == SuitCaseEventType.BankruptcyAdded || caseEvent.Event == SuitCaseEventType.BankruptcyRemoved)
            {
                return caseEvent.ReferenceId.HasValue
                    ? new EventDescriptionModelForAngular(Core.Constants.Routes.BankruptcyDetails(caseEvent.ReferenceId.Value), $"{caseEvent.Event.GetCaseEventDescription(caseEvent.Document, null, SuitType.Suit, null)} #{caseEvent.Details}")
                    : new EventDescriptionModelForAngular($"{caseEvent.Event.GetCaseEventDescription(caseEvent.Document, null, SuitType.Suit, null)} #{caseEvent.Details}");
            }

            if (caseEvent.Event == SuitCaseEventType.AddedToSetting || caseEvent.Event == SuitCaseEventType.RemovedFromSetting || caseEvent.Event == SuitCaseEventType.ReinstatedInSetting
                || caseEvent.Event == SuitCaseEventType.WithdrawnFromSetting || (caseEvent.Document == DocumentType.SetList && !(caseEvent.ReferenceId is null)))
            {
                return caseEvent.ReferenceId.HasValue
                    ? new EventDescriptionModelForAngular(Core.Constants.Routes.SettingEdit(caseEvent.ReferenceId.Value), $"{caseEvent.Event.GetCaseEventDescription(caseEvent.Document, null, caseEvent.Case.SuitType, null)}: {caseEvent.Details}")
                    : new EventDescriptionModelForAngular($"{caseEvent.Event.GetCaseEventDescription(caseEvent.Document, null, caseEvent.Case.SuitType, null)}: {caseEvent.Details}");
            }

            if (caseEvent.Event == SuitCaseEventType.TractAddedToSale || caseEvent.Event == SuitCaseEventType.TractReactivatedInSale || caseEvent.Event == SuitCaseEventType.TractSoldInSale
                || caseEvent.Event == SuitCaseEventType.TractSalePending || caseEvent.Event == SuitCaseEventType.TractBidInTrustInSale || caseEvent.Event == SuitCaseEventType.TractWithdrawnFromSale)
            {
                if (!caseEvent.ReferenceId.HasValue)
                {
                    return null; // will not be displayed
                }

                var saleTract = _mediator.TryGetSaleTract(caseEvent.ReferenceId.Value);
                if (saleTract is null)
                {
                    return null; // will not be displayed
                }

                var caseEventDescription = caseEvent.Event.GetCaseEventDescription(caseEvent.Document, null, caseEvent.Case.SuitType, null);
                caseEventDescription = string.Format(caseEventDescription.Replace("Tract ","Tract {0} "), saleTract.Tract.AccountNumber);
                return new EventDescriptionModelForAngular(Core.Constants.Routes.SaleTractEdit(saleTract.Sale.Id, saleTract.Id), $"{caseEventDescription}: {caseEvent.Details}");

            }

            if (caseEvent.Event == SuitCaseEventType.TractRemovedFromSale)
            {
                if (!caseEvent.ReferenceId.HasValue)
                {
                    return null; // will not be displayed
                }
                var sale = _mediator.TryGetSale(caseEvent.ReferenceId.Value);
                if (sale is null)
                {
                    return null; // will not be displayed
                }

                return new EventDescriptionModelForAngular(Core.Constants.Routes.SaleEdit(caseEvent.ReferenceId.Value), caseEvent.Details);
            }

            if (caseEvent.Event == SuitCaseEventType.FileUpload || caseEvent.Event == SuitCaseEventType.FileDelete)
            {
                if (caseEvent.Details is null)
                {
                    return new EventDescriptionModelForAngular($"{caseEvent.Event.GetCaseEventDescription(caseEvent.Document, null, SuitType.Suit, null)} - File may have been deleted!");
                }

                var fileDetails = _mediator.Send(new GetFileDetails.Request(caseEvent.Details, FileUploadCaseType.SuitCase, caseEvent.Case.Id)).Result;
                return new EventDescriptionModelForAngular($"{caseEvent.Event.GetCaseEventDescription(caseEvent.Document, null, SuitType.Suit, null)} - {fileDetails.name}{(fileDetails.stamped ? "(S)" : "")} ({fileDetails.fileType})");
            }

            if (caseEvent.Event == SuitCaseEventType.FileEdit && !(caseEvent.Details is null))
            {
                var files = caseEvent.Details.Split(new[] { "###" }, StringSplitOptions.None);
                var oldFileDetails = _mediator.Send(new GetFileDetails.Request(files[0], FileUploadCaseType.SuitCase, caseEvent.Case.Id)).Result;
                var oldFileName = $"{oldFileDetails.name}{(oldFileDetails.stamped ? "(S)" : "")} ({oldFileDetails.fileType})";

                var newFileDetails = _mediator.Send(new GetFileDetails.Request(files[1], FileUploadCaseType.SuitCase, caseEvent.Case.Id)).Result;
                var newFileName = $"{newFileDetails.name}{(newFileDetails.stamped ? "(S)" : "")} ({newFileDetails.fileType})";
                return new EventDescriptionModelForAngular(null, $"{caseEvent.Event.GetCaseEventDescription(caseEvent.Document, null, SuitType.Suit, null)} - {oldFileName} - {newFileName}");
            }

            if (string.IsNullOrEmpty(caseEvent.Details))
            {
                return new EventDescriptionModelForAngular(caseEvent.Event.GetCaseEventDescription(caseEvent.Document, null, SuitType.Suit, null));
            }

            if (!string.IsNullOrEmpty(caseEvent.Details))
            {
                return caseEvent.LastActionMessage == Rollup ? new EventDescriptionModelForAngular(caseEvent.Event.GetCaseEventDescription(caseEvent.Document, null, SuitType.Suit, null)) : new EventDescriptionModelForAngular(caseEvent.Details);
            }

            return caseEvent.LastActionMessage == Rollup ? new EventDescriptionModelForAngular(caseEvent.Event.GetCaseEventDescription(caseEvent.Document, null, SuitType.Suit, null)) : new EventDescriptionModelForAngular($"{caseEvent.Event.GetCaseEventDescription(caseEvent.Document, null, SuitType.Suit, null)}:  {caseEvent.Details}");
        }

        private EventDescriptionModelForAngular GetComment(CaseEvent caseEvent)
        {
            if (CanChangeComment(caseEvent))
            {
                return new EventDescriptionModelForAngular(caseEvent.Id.ToString(), $"Comment: {caseEvent.Details}")
                {
                    IsComment = true
                };
            }

            return new EventDescriptionModelForAngular($"Comment: {caseEvent.Details}");
        }

        private bool CanChangeComment(CaseEvent caseEvent)
        {
            return _mediator.Send(new CurrentUserCanChangeCommentCreatedBy.Request(caseEvent.CreatedBy)).Result;
        }

        protected override EventDescriptionModelForAngular Handle(Request request)
        {
            return BuildDescription(request.CaseEvent);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<EventDescriptionModelForAngular>
        {
            public Request(CaseEvent caseEvent)
            {
                CaseEvent = caseEvent;
            }

            public CaseEvent CaseEvent { get; }
        }
    }
}