using System;
using System.Linq;

using MvbaCore;

using SuitSystem.Core.Common.Services;
using SuitSystem.Core.Domain;

namespace SuitSystem.Core.Service.eFileTexas
{
    public class CachedEfiletexasCaseFileType : NamedConstant<CachedEfiletexasCaseFileType>
    {
        public const string ErrorFileSuffix = CacheService.ErrorFileSuffix;
        public static readonly CachedEfiletexasCaseFileType Case = new CachedEfiletexasCaseFileType("case_", (k, c, t) => k + c.ControlNumber + "_" + t);
        public static readonly CachedEfiletexasCaseFileType CaseList = new CachedEfiletexasCaseFileType("caselist_", (k, c, t) => k + c.ControlNumber + (string.IsNullOrEmpty(c.CauseNumber) ? "" : "_" + new string(c.CauseNumber.Where(char.IsLetterOrDigit).ToArray())));
        public static readonly CachedEfiletexasCaseFileType CaseServiceInformation = new CachedEfiletexasCaseFileType("caseServiceInformation_", (k, c, t) => k + c.ControlNumber + "_" + t);
        private readonly Func<string, Case, string, string> _getFileName;

        private CachedEfiletexasCaseFileType(string key, Func<string, Case, string, string> getFileName)
        {
            _getFileName = getFileName;
            Add(key, this);
        }

        public string GetFileName(Case @case)
        {
            return _getFileName(Key, @case, @case.CaseTrackingId);
        }

        public string GetFileName(Case @case, string caseTrackingId)
        {
            return _getFileName(Key, @case, caseTrackingId);
        }
    }
}