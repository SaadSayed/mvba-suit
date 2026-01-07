using System;
using System.Collections.Generic;
using System.Linq;

using MediatR;

using MvbaCore;
using MvbaCore.Services;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Domain.Query;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Mediator;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Uploads
{
    public class FileUploadCaseType : NamedConstant<FileUploadCaseType>
    {
        [DefaultKey]
        public static readonly FileUploadCaseType All = new FileUploadCaseType("all", "", "", null, null, null, null, null, null,
            mediator =>
            {
                var legalDocuments = mediator.GetAllLegalDocuments().Where(x => !x.Inactive);
                var list = legalDocuments
                    .Where(x => x.IsSuitCaseType && x.IsBankruptcyCaseType)
                    .Select(x => new KeyAndDescription(x.Id.ToString(), x.Name))
                    .OrderBy(x => x.Description)
                    .ToList();
                return list;
            });
        public static readonly FileUploadCaseType BankruptcyCase = new FileUploadCaseType(
            "bankruptcycase",
            "BankruptcyCase",
            Constants.FilePaths.UploadBankruptcyDocumentsDirectory,
            (repository, fileName, bankruptcyCaseId) =>
            {
                var caseEvent = repository.Get<BankruptcyCase>(bankruptcyCaseId).BankruptcyCaseHistory.FirstOrDefault(x => (x.Details ?? "").Contains(fileName));
                return caseEvent is null ? new FileCreateDetails() : new FileCreateDetails(caseEvent.CreatedBy.LoginName, caseEvent.CreateDate);
            },
            (mediator, id) =>
            {
                var @case = mediator.GetBankruptcyCase(id);
                // ReSharper disable once PossibleInvalidOperationException
                return new FileNameDetails(@case.CreateDate, @case.Id.ToString());
            },
            (mediator, controlNumber) =>
            {
                if (!int.TryParse(controlNumber, out var id))
                {
                    return null;
                }
                var @case = mediator.TryGetBankruptcyCase(id);
                if (@case is null)
                {
                    return null;
                }
                // ReSharper disable once PossibleInvalidOperationException
                return new FileNameDetails(@case.CreateDate, @case.Id.ToString());
            },
            (repository, saveService, systemService, mediator, id, fileName) =>
            {
                var @case = mediator.GetBankruptcyCase(id);
                var date = systemService.CurrentDateTime;
                var caseEvent = new BankruptcyCaseEvent
                {
                    CreatedBy = mediator.CurrentUser(),
                    EventDate = date,
                    CreateDate = date,
                    BankruptcyCase = @case,
                    Event = BankruptcyCaseEventType.FileUpload,
                    Document = DocumentType.None,
                    Details = fileName,
                    ReferenceId = null
                };
				@case.BankruptcyCaseHistory.Add(caseEvent);
	            mediator.SaveToSqlServer(caseEvent);
	            mediator.SaveToSqlServer(@case);
            },
            (repository, saveService, systemService, mediator, id, fileName) =>
            {
                var @case = mediator.GetBankruptcyCase(id);
                var date = systemService.CurrentDateTime;
                var caseEvent = new BankruptcyCaseEvent
                {
                    CreatedBy = mediator.CurrentUser(),
                    EventDate = date,
                    CreateDate = date,
                    BankruptcyCase = @case,
                    Event = BankruptcyCaseEventType.FileDelete,
                    Document = DocumentType.None,
                    Details = fileName,
                    ReferenceId = null
                };
                @case.BankruptcyCaseHistory.Add(caseEvent);
                mediator.SaveToSqlServer(caseEvent);
                mediator.SaveToSqlServer(@case);
            },
            (repository, saveService, systemService, mediator, id, oldFileName, newFileName) =>
            {
                var @case = mediator.GetBankruptcyCase(id);
                var date = systemService.CurrentDateTime;
                var caseEvent = new BankruptcyCaseEvent
                {
                    CreatedBy = mediator.CurrentUser(),
                    EventDate = date,
                    CreateDate = date,
                    BankruptcyCase = @case,
                    Event = BankruptcyCaseEventType.FileEdit,
                    Document = DocumentType.None,
                    Details = $"{oldFileName}###{newFileName}", // can break if user puts ### in their filename, should use char not allow in file descriptions like :::
                    ReferenceId = null
                };
                @case.BankruptcyCaseHistory.Add(caseEvent);
                mediator.SaveToSqlServer(caseEvent);
                mediator.SaveToSqlServer(@case);
	            return new FileCreateDetails(caseEvent.CreatedBy.LoginName, caseEvent.CreateDate);
            },
            mediator =>
            {
                var legalDocuments = mediator.GetAllLegalDocuments().Where(x => !x.Inactive);
                var list = legalDocuments
                    .Where(x => x.IsBankruptcyCaseType)
                    .Select(x => new KeyAndDescription(x.Id.ToString(), x.Name))
                    .OrderBy(x => x.Description)
                    .ToList();
                return list;
            });
        public static readonly FileUploadCaseType Sale = new FileUploadCaseType("sale", "Sale", "", null, null, null, null, null, null, null);
        public static readonly FileUploadCaseType SuitCase = new FileUploadCaseType(
            "case",
            "Case",
            Constants.FilePaths.UploadSuitDocumentsDirectory,
            (repository, fileName, caseId) =>
            {
                var caseEvent = repository.GetAll(new GetCaseEventsByCaseId(caseId)).FirstOrDefault(x => (x.Details ?? "").Contains(fileName));
                return caseEvent is null ? new FileCreateDetails() : new FileCreateDetails(caseEvent.CreatedBy.LoginName, caseEvent.CreateDate);
            },
            (mediator, id) =>
            {
                var @case = mediator.GetSuitCase(id);
                return new FileNameDetails(@case.DateCreated, @case.ControlNumber);
            },
            (mediator, controlNumber) =>
            {
                var @case = mediator.GetCaseByControlNumber(controlNumber);
                return new FileNameDetails(@case.DateCreated, @case.ControlNumber);
            },
            (repository, saveService, systemService, mediator, id, fileName) =>
            {
                var @case = mediator.GetSuitCase(id);
                var date = systemService.CurrentDateTime;
                var caseEvent = new CaseEvent
                {
                    CreatedBy = mediator.CurrentUser(),
                    EventDate = date,
                    CreateDate = date,
                    Case = @case,
                    Event = SuitCaseEventType.FileUpload,
                    Document = DocumentType.None,
                    Details = fileName,
                    ReferenceId = null
                };
                mediator.Send(new AddEventToCaseHistory.Request(@case, caseEvent)).Wait();
            },
            (repository, saveService, systemService, mediator, id, fileName) =>
            {
                var @case = mediator.GetSuitCase(id);
                var date = systemService.CurrentDateTime;
                var caseEvent = new CaseEvent
                {
                    CreatedBy = mediator.CurrentUser(),
                    EventDate = date,
                    CreateDate = date,
                    Case = @case,
                    Event = SuitCaseEventType.FileDelete,
                    Document = DocumentType.None,
                    Details = fileName,
                    ReferenceId = null
                };
                mediator.Send(new AddEventToCaseHistory.Request(@case, caseEvent)).Wait();
            },
            (repository, saveService, systemService, mediator, id, oldFileName, newFileName) =>
            {
                var @case = mediator.GetSuitCase(id);
                var date = systemService.CurrentDateTime;
                var caseEvent = new CaseEvent
                {
                    CreatedBy = mediator.CurrentUser(),
                    EventDate = date,
                    CreateDate = date,
                    Case = @case,
                    Event = SuitCaseEventType.FileEdit,
                    Document = DocumentType.None,
                    Details = $"{oldFileName}###{newFileName}",
                    ReferenceId = null
                };
                mediator.Send(new AddEventToCaseHistory.Request(@case, caseEvent)).Wait();
                return new FileCreateDetails(caseEvent.CreatedBy.LoginName, caseEvent.CreateDate);
            },
            mediator =>
            {
                var legalDocuments = mediator.GetAllLegalDocuments().Where(x => !x.Inactive);
                var list = legalDocuments
                    .Where(x => x.IsSuitCaseType)
                    .Select(x => new KeyAndDescription(x.Id.ToString(), x.Name))
                    .OrderBy(x => x.Description)
                    .ToList();
                return list;
            });

        private FileUploadCaseType(string key,
            string entityName,
            string baseDirectoryKey,
            Func<IRepository, string, int, FileCreateDetails> getFileCreateDetails,
            Func<IMediator, int, FileNameDetails> getFileNameDetails,
            Func<IMediator, string, FileNameDetails> getFileNameDetailsByControlNumber,
            Action<IRepository, ISaveService, ISystemService, IMediator, int, string> saveFileUploadCaseEvent,
            Action<IRepository, ISaveService, ISystemService, IMediator, int, string> saveFileDeleteCaseEvent,
            Func<IRepository, ISaveService, ISystemService, IMediator, int, string, string, FileCreateDetails> saveFileRenameCaseEvent,
            Func<IMediator, List<KeyAndDescription>> getFileTypes)
        {
            EntityName = entityName;
            BaseDirectoryKey = baseDirectoryKey;
            GetFileCreateDetails = getFileCreateDetails;
            GetFileNameDetails = getFileNameDetails;
            GetFileNameDetailsByControlNumber = getFileNameDetailsByControlNumber;
            SaveFileUploadCaseEvent = saveFileUploadCaseEvent;
            SaveFileDeleteCaseEvent = saveFileDeleteCaseEvent;
            SaveFileRenameCaseEvent = saveFileRenameCaseEvent;
            GetFileTypes = getFileTypes;
            Add(key, this);
        }

        public string BaseDirectoryKey { get; }
        // ReSharper disable once UnusedAutoPropertyAccessor.Global
        // ReSharper disable once MemberCanBePrivate.Global
        public string EntityName { get; }
        public Func<IRepository, string, int, FileCreateDetails> GetFileCreateDetails { get; }
        public Func<IMediator, int, FileNameDetails> GetFileNameDetails { get; }
        public Func<IMediator, string, FileNameDetails> GetFileNameDetailsByControlNumber { get; }
        public Func<IMediator, List<KeyAndDescription>> GetFileTypes { get; }
        public Action<IRepository, ISaveService, ISystemService, IMediator, int, string> SaveFileDeleteCaseEvent { get; }
        public Func<IRepository, ISaveService, ISystemService, IMediator, int, string, string, FileCreateDetails> SaveFileRenameCaseEvent { get; }
        public Action<IRepository, ISaveService, ISystemService, IMediator, int, string> SaveFileUploadCaseEvent { get; }
    }
}