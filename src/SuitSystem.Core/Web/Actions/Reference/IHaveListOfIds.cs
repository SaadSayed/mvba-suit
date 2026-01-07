using System.Collections.Generic;

namespace SuitSystem.Core.Web.Actions.Reference
{
    public interface IHaveListOfIds
    {
        IList<string> ItemIds { get; set; }
    }
}