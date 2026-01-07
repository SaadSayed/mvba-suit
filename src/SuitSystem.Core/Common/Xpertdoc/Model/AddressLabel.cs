using System;

namespace SuitSystem.Core.Common.Xpertdoc.Model
{
	[Serializable]
	public class AddressLabel
	{
        public bool AddPageBreak { get; set; } = true;

        public ContactDetails Address { get; set; }
		public string Company { get; set; }
		public bool HasCompany { get; set; }
		public bool HasInfo { get; set; }
		public bool HasName { get; set; }
		public string Info { get; set; }
		public string Name { get; set; }
		public int Id { get; set; }
	}
}