using System;
using System.Linq;

using MvbaCore;

using SuitSystem.Core.Common.Persistence.Domain;

namespace SuitSystem.Core.Common.Constants
{
	public class Operation : NamedConstant<Operation>
	{
		public static readonly Operation AddMultipleToWorkingSet = new Operation("workingsetaddmultiple", BasicOperation.Add, "{0}s were successfully added to your working set.");
		public static readonly Operation AddToWorkingSet = new Operation("workingsetadd", BasicOperation.Add, "{0} was successfully added to your working set.");
		public static readonly Operation Deactivate = new Operation("deactivate", BasicOperation.Deactivate, "{0} was successfully de-activated.");
		public static readonly Operation Delete = new Operation("delete", BasicOperation.Delete, "{0} was successfully deleted.");
		public static readonly Operation Dismiss = new Operation("dismiss", BasicOperation.Dismiss, "{0} was successfully dismissed.");
		public static readonly Operation Reactivate = new Operation("reactivate", BasicOperation.Reactivate, "{0} was successfully re-activated.");
		public static readonly Operation RemoveFromWorkingSet = new Operation("workingsetremove", BasicOperation.Remove, "{0} was successfully removed from your working set.");
		public static readonly Operation RemoveMultipleFromWorkingSet = new Operation("workingsetremovemultiple", BasicOperation.Remove, "{0}s were successfully removed from your working set.");
		public static readonly Operation Save = new Operation("save", BasicOperation.Save, "{0} was successfully saved.");

		private Operation(string key, BasicOperation basicOperation, string message)
		{
			Add(key, this);
			BasicOperation = basicOperation;
			Message = message;
		}

		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		// ReSharper disable once MemberCanBePrivate.Global
		public BasicOperation BasicOperation { get; }
		private string Message { get; }

		public string GetMessage(Type type)
		{
			var descriptionAttributes = type.GetCustomAttributes(false).Where(x => x is DomainEntityUIDescriptionAttribute).ToList();
			if (descriptionAttributes.Any())
			{
				return string.Format(Message, descriptionAttributes.First());
			}
			return string.Format(Message, type.Name);
		}

		public string GetMessage(string typeDescription)
		{
			return string.Format(Message, typeDescription);
		}
	}
}