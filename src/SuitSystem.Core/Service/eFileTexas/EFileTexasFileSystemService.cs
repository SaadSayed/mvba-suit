using System;
using System.IO;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service.Mediator;

namespace SuitSystem.Core.Service.eFileTexas
{
    public interface IEFileTexasFileSystemService
    {
        DirectoryStructure GetDirectoryStructureForEnvelope(Case @case, string baseDirectoryKey);
        DirectoryStructure GetDirectoryStructureForFiling(Case @case, string eFileTexasEnvelope, string baseDirectoryKey);
        string GetFileName(EFileTexasDocument eFileTexasDocument);
        string GetFilingDirectory(EFileTexasDocumentFiling eFileTexasDocumentFiling, Case @case, string baseDirectoryKey);
        string GetFilingEnvelopeDirectory(EFileTexasCaseFilingEnvelope eFileTexasCaseFilingEnvelope, string baseDirectoryKey);
        string GetFullFilePath(EFileTexasDocument eFileTexasDocument, Case @case, string baseDirectoryKey);
        DirectoryStructure GetDirectoryStructure(Case @case, string baseDirectoryKey, string caseDirectory, string directoryPrefix);
        string GetCaseDirectory(Case @case, string baseDirectoryKey, string caseDirectory);
    }

    [UsedImplicitly]
    public class EFileTexasFileSystemService : IEFileTexasFileSystemService
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public EFileTexasFileSystemService(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        public DirectoryStructure GetDirectoryStructureForFiling(Case @case, string eFileTexasEnvelope, string baseDirectoryKey)
        {
            return GetDirectoryStructure(@case, baseDirectoryKey, Path.Combine(@case.ControlNumber, eFileTexasEnvelope), "Filing_");
        }

        public string GetFilingEnvelopeDirectory(EFileTexasCaseFilingEnvelope eFileTexasCaseFilingEnvelope, string baseDirectoryKey)
        {
            var @case = eFileTexasCaseFilingEnvelope.Case;
            var directoryStructure = _mediator.Send(new GetDirectoryStructureForFile.Request(@case.ControlNumber, @case.DateCreated)).Result;
            var storageDirectory = _mediator.Send(new GetStorageDirectory.Request(baseDirectoryKey, directoryStructure)).Result;
            return Path.Combine(storageDirectory, @case.ControlNumber, eFileTexasCaseFilingEnvelope.EnvelopeName);
        }

        public string GetFullFilePath(EFileTexasDocument eFileTexasDocument, Case @case, string baseDirectoryKey)
        {
            return Path.Combine(GetFilingDirectory(eFileTexasDocument.EFileTexasDocumentFiling, @case, baseDirectoryKey), GetFileName(eFileTexasDocument));
        }

        public string GetFilingDirectory(EFileTexasDocumentFiling eFileTexasDocumentFiling, Case @case, string baseDirectoryKey)
        {
            var directoryStructure = _mediator.Send(new GetDirectoryStructureForFile.Request(@case.ControlNumber, @case.DateCreated)).Result;
            var storageDirectory = _mediator.Send(new GetStorageDirectory.Request(baseDirectoryKey, directoryStructure)).Result;
            var filingDirectory = Path.Combine(storageDirectory, @case.ControlNumber, eFileTexasDocumentFiling.EFileTexasCaseFilingEnvelope.EnvelopeName, eFileTexasDocumentFiling.FilingName);
            _mediator.Send(new CreateDirectory.Request(filingDirectory)).Wait();
            return filingDirectory;
        }

        public string GetFileName(EFileTexasDocument eFileTexasDocument)
        {
            return $"{eFileTexasDocument.EFileTexasDocumentType.Key}.{eFileTexasDocument.LegalDocument.BaseFileName}.{eFileTexasDocument.FileName}";
        }

        public DirectoryStructure GetDirectoryStructureForEnvelope(Case @case, string baseDirectoryKey)
        {
            return GetDirectoryStructure(@case, baseDirectoryKey, @case.ControlNumber, "FilingEnvelop_");
        }

        public DirectoryStructure GetDirectoryStructure(Case @case, string baseDirectoryKey, string caseDirectory, string directoryPrefix)
        {
            var directory = GetCaseDirectory(@case, baseDirectoryKey, caseDirectory);
            if (!Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }

            var directoryCountForDirectoryPrefix = Directory.GetDirectories(directory, $"{directoryPrefix}*");
            var maxNumber = 1;
            if (directoryCountForDirectoryPrefix.Length > 0)
            {
                maxNumber = directoryCountForDirectoryPrefix.Max(x =>
                {
                    var directoryName = x.Split(new[] { Path.DirectorySeparatorChar }, StringSplitOptions.RemoveEmptyEntries).LastOrDefault();
                    return directoryName?.Split('_')[1].ToInt32() ?? maxNumber;
                }) + 1;
            }

            var directoryStructure = new DirectoryStructure
            {
                FilingName = $"{directoryPrefix}{maxNumber}"
            };
            directoryStructure.FilePath = Path.Combine(directory, directoryStructure.FilingName);
            if (!Directory.Exists(directoryStructure.FilePath))
            {
                Directory.CreateDirectory(directoryStructure.FilePath);
            }

            return directoryStructure;
        }

        public string GetCaseDirectory(Case @case, string baseDirectoryKey, string caseDirectory)
        {
            var baseDirectory = _mediator.GetApplicationConfigurationSetting(baseDirectoryKey);
            var directoryStructureForFile = _mediator.Send(new GetDirectoryStructureForFile.Request(@case.ControlNumber, @case.DateCreated)).Result;
            var absolutePathToCaseFiles = Path.Combine(baseDirectory, directoryStructureForFile);
            var directory = Path.Combine(absolutePathToCaseFiles, caseDirectory);
            return directory;
        }
    }

    public class DirectoryStructure
    {
        public string FilePath { get; set; }
        public string FilingName { get; set; }
    }
}