namespace SuitSystem.Core.Common
{
    [TypeGen.Core.TypeAnnotations.ExportTsInterface]
    public class Message
	{
		public static readonly Message Empty = new Message(MessageType.Empty, "");

		public Message()
		{
		}

		public Message(Alert alert)
		{
			Text = alert.Text;
			switch (alert.Type)
			{
				case Alert.SuccessAlertType:
					Type = MessageType.Success;
					break;
				case Alert.ErrorAlertType:
					Type = MessageType.Failure;
					break;
				case Alert.WarningAlertType:
					Type = MessageType.Informational;
					break;
			}
		}

		public Message(MessageType type, string text)
		{
			Type = type;
			Text = text;
		}

		public string Text { get; }
		public MessageType Type { get; }

		public static Message FailureMessage(string message)
		{
			return new Message(MessageType.Failure, message);
		}

		public static Message InformationalMessage(string message)
		{
			return new Message(MessageType.Informational, message);
		}

		public static Message SuccessMessage(string message)
		{
			return new Message(MessageType.Success, message);
		}

		public static Message SuccessOrFailure(bool successIfTrue, string message)
		{
			return successIfTrue ? SuccessMessage(message) : FailureMessage(message);
		}

		public override string ToString()
		{
			return $"{Type}: {Text}";
		}
	}

    public enum MessageType
	{
		Empty,
		Success,
		Failure,
		Informational
	}
}