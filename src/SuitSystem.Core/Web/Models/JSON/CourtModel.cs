using System.Diagnostics.CodeAnalysis;

namespace SuitSystem.Core.Web.Models.JSON
{

    [SuppressMessage("ReSharper", "UnusedAutoPropertyAccessor.Global")]
    public class CourtModel
    {
        public string CourtNumber { get; set; }
        public int Id { get; set; }
    }
}