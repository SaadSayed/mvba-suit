using System;

namespace SuitSystem.Core.Service.Uploads
{
    public class FileCreateDetails
    {
        public FileCreateDetails()
            : this("", null)
        {
        }

        public FileCreateDetails(string createdBy, DateTime? createDate)
        {
            CreatedBy = createdBy;
            CreateDateTime = createDate;
            CreateDate = $"{createDate:g}";
        }

        public string CreateDate { get; }
        public DateTime? CreateDateTime { get; }
        public string CreatedBy { get; } // login name
		public DateTime? EventDateTime { get; set; }
	}
}