using System.Collections.Generic;

namespace SuitSystem.Core.Service.Statistics
{

    public class StatisticResultsModel
	{
        public IList<string> Keys { get; set; } = new List<string>();
        public IList<List<string>> Values { get; set; } = new List<List<string>>();
        public int DisplayOrderNumber { get; set; }
		public string Format { get; set; }
	}
}