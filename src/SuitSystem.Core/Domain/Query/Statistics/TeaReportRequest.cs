using System.Collections.Generic;

namespace SuitSystem.Core.Domain.Query.Statistics
{
	public class TeaReportRequest
	{
        public IList<County> Counties { get; } = new List<County>();
        public IList<SchoolDistrict> SchoolDistricts { get; } = new List<SchoolDistrict>();
        public int? Year { get; set; }
	}
}