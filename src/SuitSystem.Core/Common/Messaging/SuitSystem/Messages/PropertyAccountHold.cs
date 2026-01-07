using System;
using System.Text;

namespace SuitSystem.Core.Common.Messaging.SuitSystem.Messages
{

    public class PropertyAccountHold
	{
		public string AlteringUser { get; set; }
		public DateTime Date { get; set; }
		public string HoldKey { get; set; }
		public string Source { get; set; }

		public int Hash => ToString().GetHashCode();

		public override string ToString()
		{
			var hashString = new StringBuilder();
			hashString.Append(HoldKey);
			var source = Source;
			if (AlteringUser == Constants.DataloadUserLoginName)
			{
				if (string.IsNullOrEmpty(source))
				{
					source = "DataLoad";
				}
			}

			if (!string.IsNullOrEmpty(source))
			{
				hashString.Append(source);
			}
			return hashString.ToString();
		}
	}
}