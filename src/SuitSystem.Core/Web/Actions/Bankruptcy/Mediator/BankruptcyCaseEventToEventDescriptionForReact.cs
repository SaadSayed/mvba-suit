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

namespace SuitSystem.Core.Web.Actions.Bankruptcy.Mediator
{
    [UsedImplicitly]
    public sealed class BankruptcyCaseEventToEventDescriptionForReact : RequestHandler<BankruptcyCaseEventToEventDescriptionForReact.Request, EventDescriptionModelForReact>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public BankruptcyCaseEventToEventDescriptionForReact(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private EventDescriptionModelForReact BuildDescription(BankruptcyCaseEvent bankruptcyCaseEvent)
        {
            if (string.IsNullOrEmpty(bankruptcyCaseEvent.Details) && !bankruptcyCaseEvent.Event.RollUp)
            {
                return new EventDescriptionModelForReact(bankruptcyCaseEvent.Event.GetBankruptcyCaseEventDescription(bankruptcyCaseEvent));
            }

            if (bankruptcyCaseEvent.Event == BankruptcyCaseEventType.DocumentCreated)
            {
                var bankruptcyCaseEventDescription = bankruptcyCaseEvent.Event.GetBankruptcyCaseEventDescription(bankruptcyCaseEvent);

                if (bankruptcyCaseEvent.Document == DocumentType.ProofOfClaim || bankruptcyCaseEvent.Document == DocumentType.AdminExpenseClaim)
                {
                    var description = $"{bankruptcyCaseEventDescription} for {(bankruptcyCaseEvent.BankruptcyClaims.FirstOrDefault() is null ? "" : bankruptcyCaseEvent.BankruptcyClaims.First().Claimant.Name)}";
                    return new EventDescriptionModelForReact(description);
                }

                if (bankruptcyCaseEvent.Document == DocumentType.NoticeOfAppearance)
                {
                    var description = $"{bankruptcyCaseEventDescription} for {bankruptcyCaseEvent.Details}";
                    return new EventDescriptionModelForReact(description);
                }

                if (bankruptcyCaseEvent.Document.Category == DocumentCategory.BankruptcyClientLetters ||
                    bankruptcyCaseEvent.Document.Category == DocumentCategory.BankruptcyObjectionsAndMotions)
                {
                    return new EventDescriptionModelForReact($"{bankruptcyCaseEventDescription} for {bankruptcyCaseEvent.Details}");
                }

                return new EventDescriptionModelForReact(bankruptcyCaseEventDescription);
            }

            if (bankruptcyCaseEvent.Event == BankruptcyCaseEventType.PropertyAdded || bankruptcyCaseEvent.Event == BankruptcyCaseEventType.PropertyRemoved || bankruptcyCaseEvent.Event == BankruptcyCaseEventType.PropertyDeactivated || bankruptcyCaseEvent.Event == BankruptcyCaseEventType.PropertyReactivated
                || bankruptcyCaseEvent.Event == BankruptcyCaseEventType.TractAdded || bankruptcyCaseEvent.Event == BankruptcyCaseEventType.TractRemoved || bankruptcyCaseEvent.Event == BankruptcyCaseEventType.TractDeactivated || bankruptcyCaseEvent.Event == BankruptcyCaseEventType.TractReactivated)
            {
                return new EventDescriptionModelForReact(bankruptcyCaseEvent.Event.GetBankruptcyCaseEventDescription(bankruptcyCaseEvent));
            }

            if (bankruptcyCaseEvent.Event == BankruptcyCaseEventType.ChapterChanged || bankruptcyCaseEvent.Event == BankruptcyCaseEventType.StatusChanged)
            {
                return new EventDescriptionModelForReact(bankruptcyCaseEvent.Details);
            }

            if (bankruptcyCaseEvent.Event == BankruptcyCaseEventType.Comment || bankruptcyCaseEvent.Event == BankruptcyCaseEventType.ClaimantEvent)
            {
                return GetComment(bankruptcyCaseEvent);
            }

            if (bankruptcyCaseEvent.Event == BankruptcyCaseEventType.SuitsSearched)
            {
                if (string.IsNullOrEmpty(bankruptcyCaseEvent.Details))
                {
                    return new EventDescriptionModelForReact("Searched Suit");
                }

                var names = bankruptcyCaseEvent.Details.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries).OrderBy(x => x).ToArray();
                var namesToUse = string.Join("\n", names.Take(10).ToArray());
                var nameCount = names.Length > 10 ? "\nand " + (names.Length - 10) + " more." : "";
                return new EventDescriptionModelForReact("Searched Suit for:\n" + namesToUse + nameCount);
            }

            if (bankruptcyCaseEvent.Event == BankruptcyCaseEventType.SuitFlagged || bankruptcyCaseEvent.Event == BankruptcyCaseEventType.SuitFlagRemoved)
            {
                return bankruptcyCaseEvent.ReferenceId.HasValue
                    ? new EventDescriptionModelForReact("CaseId", bankruptcyCaseEvent.ReferenceId.Value.ToString(), $"{bankruptcyCaseEvent.Event.GetBankruptcyCaseEventDescription(bankruptcyCaseEvent)} #{bankruptcyCaseEvent.Details}")
                    : new EventDescriptionModelForReact($"{bankruptcyCaseEvent.Event.GetBankruptcyCaseEventDescription(bankruptcyCaseEvent)} #{bankruptcyCaseEvent.Details}");
            }

            if (bankruptcyCaseEvent.Event == BankruptcyCaseEventType.FileUpload || bankruptcyCaseEvent.Event == BankruptcyCaseEventType.FileDelete)
            {
                var fileDetails = _mediator.Send(new GetFileDetails.Request(bankruptcyCaseEvent.Details, FileUploadCaseType.BankruptcyCase, bankruptcyCaseEvent.BankruptcyCase.Id)).Result;
                return new EventDescriptionModelForReact($"{bankruptcyCaseEvent.Event.GetBankruptcyCaseEventDescription(bankruptcyCaseEvent)} - {fileDetails.name} ({fileDetails.fileType})");
            }

            if (bankruptcyCaseEvent.Event == BankruptcyCaseEventType.FileEdit)
            {
                if (string.IsNullOrEmpty(bankruptcyCaseEvent.Details))
                {
                    return new EventDescriptionModelForReact("File");
                }
                var files = bankruptcyCaseEvent.Details.Split(new[] { "###" }, StringSplitOptions.None);
                var oldFileDetails = _mediator.Send(new GetFileDetails.Request(files[0], FileUploadCaseType.SuitCase, bankruptcyCaseEvent.BankruptcyCase.Id)).Result;
                var oldFileName = $"{oldFileDetails.name} ({oldFileDetails.fileType})";
                var newFileDetails = _mediator.Send(new GetFileDetails.Request(files[1], FileUploadCaseType.SuitCase, bankruptcyCaseEvent.BankruptcyCase.Id)).Result;
                var newFileName = $"{newFileDetails.name} ({newFileDetails.fileType})";
                return new EventDescriptionModelForReact($"{bankruptcyCaseEvent.Event.GetBankruptcyCaseEventDescription(bankruptcyCaseEvent)} - {oldFileName} - {newFileName}");
            }

            return new EventDescriptionModelForReact(bankruptcyCaseEvent.Event.Description);
        }

        private EventDescriptionModelForReact GetComment(BankruptcyCaseEvent bankruptcyCaseEvent)
        {
            if (!_mediator.Send(new CurrentUserCanChangeCommentCreatedBy.Request(bankruptcyCaseEvent.CreatedBy)).Result)
            {
                return new EventDescriptionModelForReact(bankruptcyCaseEvent.Details);
            }

            if (bankruptcyCaseEvent.Event == BankruptcyCaseEventType.ClaimantEvent && bankruptcyCaseEvent.ReferenceId.HasValue)
            {
                var claimant = _mediator.TryGetClaimant(bankruptcyCaseEvent.ReferenceId.Value);
                var name = claimant is null ? "Deleted Claimant" : claimant.Name;
                return new EventDescriptionModelForReact($"{bankruptcyCaseEvent.Event.GetBankruptcyCaseEventDescription(bankruptcyCaseEvent)}: {name}\n {bankruptcyCaseEvent.Details.NewlinesToBr()}")
                {
                    IsComment = true
                };
            }

            if (bankruptcyCaseEvent.Event == BankruptcyCaseEventType.Comment)
            {
                return new EventDescriptionModelForReact(bankruptcyCaseEvent.Details)
                {
                    IsComment = true
                };
            }

            return new EventDescriptionModelForReact($"{bankruptcyCaseEvent.Event.GetBankruptcyCaseEventDescription(bankruptcyCaseEvent)}: {bankruptcyCaseEvent.Details}")
            {
                IsComment = true
            };
        }

        protected override EventDescriptionModelForReact Handle(Request request)
        {
            return BuildDescription(request.BankruptcyCaseEvent);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<EventDescriptionModelForReact>
        {
            public Request(BankruptcyCaseEvent bankruptcyCaseEvent)
            {
                BankruptcyCaseEvent = bankruptcyCaseEvent;
            }

            public BankruptcyCaseEvent BankruptcyCaseEvent { get; }
        }
    }
}