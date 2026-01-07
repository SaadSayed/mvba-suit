using SuitSystem.Core.Domain;

namespace SuitSystem.Core.Service
{
    public class SearchList
    {
        public County County { get; set; }
        public int? Month { get; set; }
        public int? Year { get; set; }
    }
}