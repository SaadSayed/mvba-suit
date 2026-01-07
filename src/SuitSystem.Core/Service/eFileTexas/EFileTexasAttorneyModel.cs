using System.Diagnostics.CodeAnalysis;

namespace SuitSystem.Core.Service.eFileTexas
{
    [SuppressMessage("ReSharper", "UnusedAutoPropertyAccessor.Global")]
    public class EFileTexasAttorneyModel
    {
        public string BarNumber { get; set; }
        public string FirmId { get; set; }
        public string FirstName { get; set; }
        public string Id { get; set; }
        public string LastName { get; set; }
        public string MiddleName { get; set; }
    }
}