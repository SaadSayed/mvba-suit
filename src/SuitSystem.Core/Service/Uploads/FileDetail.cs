using System;

using SuitSystem.Core.Domain;

namespace SuitSystem.Core.Service.Uploads
{
    public class FileDetail
    {
	    public DateTime eventDateTime { get; set; }
	    public string eventDate { get; set; }
	    public string updateDate { get; set; }
	    public string createDate { get; set; }
        public string createdBy { get; set; } // login name
        public string error { get; set; }
        public string fileType { get; set; }
        // ReSharper disable once UnusedAutoPropertyAccessor.Global
		public string fileUploadFor { get; set; }
        public string name { get; set; }
        public string nameWithoutExtension { get; set; }
        public string otherDetails { get; set; }
        // ReSharper disable once UnusedAutoPropertyAccessor.Global
		public string path { get; set; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		public int size { get; set; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		public string type { get; set; }
        public string url { get; set; }
        public bool stamped { get; set; }
        public int id { get; set; }
        public DateTime createDateTime { get; set; }
        public string updatedBy { get; set; }
        public DateTime updateDateTime { get; set; }
		public int category { get; set; }
        public string extension { get; set; }
        public string fileHash { get; set; }

        public bool FileNameContainsControlNumberOrCauseNumber(Case @case)
        {
            if (name.IndexOf(@case.ControlNumber, StringComparison.CurrentCultureIgnoreCase) != -1)
            {
                return true;
            }
            if (string.IsNullOrEmpty(@case.CauseNumber))
            {
                return false;
            }
            return name.IndexOf(@case.CauseNumber, StringComparison.InvariantCultureIgnoreCase) != -1;
        }

    }
}