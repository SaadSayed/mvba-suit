using System;

using MvbaCore;

namespace SuitSystem.Core.Domain.NamedConstants
{
	public class MassMailRunType : NamedConstant<MassMailRunType>
	{
		public static readonly MassMailRunType Run = new MassMailRunType("run", "Run", 0);
		public static readonly MassMailRunType AddOn = new MassMailRunType("add on", "Add-on", 2);
		public static readonly MassMailRunType Test = new MassMailRunType("test", "Test", 3);

		private MassMailRunType(string key, string description, int displayOrderNumber)
        {
            Description = description;
			DisplayOrderNumber = displayOrderNumber;
			Add(key, this);
		}

        public string Description { get; }

        public int DisplayOrderNumber { get; }

        public new static MassMailRunType GetFor(string key)
        {
            if (key.IndexOf("run", StringComparison.CurrentCultureIgnoreCase) != -1)
            {
                return Run;
            }

            if (key.IndexOf("add", StringComparison.CurrentCultureIgnoreCase) != -1)
            {
                return AddOn;
            }

            return Test;
        }
	}
}