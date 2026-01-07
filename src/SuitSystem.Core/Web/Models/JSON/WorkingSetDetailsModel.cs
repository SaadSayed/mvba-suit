using JetBrains.Annotations;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class WorkingSetDetailsModel : IHaveWorkingSetName, IHaveWorkingSetId
    {
        public bool IsInMyWorkingSet { get; set; }
        public string WorkingSetType { get; set; }
        public int Id { get; set; }
        public string WorkingSetName { get; set; }
    }

    public class WorkingSetDetailsComponentModel : IAmValidatable
    {
        public bool IsInMyWorkingSet { get; set; }
        [TsNotNull, NotNull]
        public string Id { get; set; } = "";
        [TsNotNull, NotNull]
        public string WorkingSetName { get; set; } = "";
    }

    public class WorkingSetNameModel : IHaveWorkingSetName
    {
        [TsNull]
        public string WorkingSetName { get; set; }
    }

    public interface IHaveWorkingSetName
    {
        [CanBeNull]
        string WorkingSetName { get; }
    }

    public class WorkingSetIdModel : IHaveWorkingSetId
    {
        public int Id { get; set; }
    }

    public interface IHaveWorkingSetId
    {
        int Id { get; }
    }
}