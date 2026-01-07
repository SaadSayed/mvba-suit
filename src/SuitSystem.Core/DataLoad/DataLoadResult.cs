using System.Collections.Generic;

namespace SuitSystem.Core.DataLoad
{
	public class DataLoadResult
	{
        public List<string> Errors { get; } = new List<string>();
        public int RecordsProcessed { get; set; }
	}
}