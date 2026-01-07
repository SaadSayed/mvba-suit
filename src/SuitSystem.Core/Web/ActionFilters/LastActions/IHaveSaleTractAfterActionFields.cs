using System.Collections.Generic;

namespace SuitSystem.Core.Web.ActionFilters.LastActions
{

    public interface IHaveSaleTractAfterActionFields
    {
        IList<string> ItemIds { get; }
        string Id { get; }
    }
}