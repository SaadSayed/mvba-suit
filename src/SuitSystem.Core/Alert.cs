using System.Linq;

using JetBrains.Annotations;

using MvbaCore;

using Newtonsoft.Json;

using SuitSystem.Core.Common;
using SuitSystem.Core.Common.Xpertdoc.Extensions;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core
{
    [ExportTsInterface]
	[System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
	public class Alert
	{
		public Alert(string type, string text, int statusCode=200)
		{
			Type = type;
			Text = text;
            StatusCode = statusCode;
        }

		public Alert()
		{
		    Type = SuccessAlertType;
		    Text = string.Empty;
            StatusCode = 200;
        }

		public Alert(Message message, int statusCode = 200)
        {
            StatusCode = statusCode;
			Text = message.Text;
			switch (message.Type)
			{
				case MessageType.Success:
					Type = SuccessAlertType;
					break;
				case MessageType.Failure:
					Type = ErrorAlertType;
					break;
				case MessageType.Informational:
					Type = WarningAlertType;
					break;
				default:
					Type = SuccessAlertType;
					break;
			}
		}
        [JsonIgnore, TsIgnore]

        public int StatusCode { get; set; }
        
        [NotNull]
		public string Text { get; set; }
        [NotNull]
        public string Type { get; set; }

		[NotNull]
		public static Alert Failure(string message)
		{
			return new Alert(ErrorAlertType, message, 422);
		}

		[NotNull]
		public static Alert Failure(string message, int statusCode)
		{
			return new Alert(ErrorAlertType, message, statusCode);
		}

		[NotNull]
		public static Alert Empty()
		{
			return Success("");
		}

		[NotNull]
		public static Alert Warning(string message)
		{
			return new Alert(WarningAlertType, message, 400);
		}

		[NotNull]
		public static Alert Warning(string message, int statusCode)
		{
			return new Alert(WarningAlertType, message, statusCode);
		}

		[NotNull]
		public static Alert Success(string message, int statusCode = 200)
		{
			return new Alert(SuccessAlertType, message, statusCode);
		}

		public bool IsSuccess()
		{
			return string.IsNullOrEmpty(Type) || Type == SuccessAlertType;
		}
		public bool IsWarning()
		{
			return Type == WarningAlertType;
		}

		public bool IsError()
		{
			return Type == ErrorAlertType;
		}

		public const string ErrorAlertType = "danger";
		public const string SuccessAlertType = "success";
		public const string WarningAlertType = "warning";

        public static Alert GetInvalidIdAlert([NotNull] string id)
        {
            return Failure("'" + id + "' is an invalid id.", 422);
        }

        public static Alert GetIdInvalidForTypeAlert<T>([NotNull] string id)
        {
            var typeDescription = Extensions.TypeExtensions.GetUiDescription(typeof(T));
            return Failure("Unable to find " + typeDescription + " with id '" + id + "'.", 422);
        }

        public static Alert GetIdInvalidForEnumAlert<T>([NotNull] string id, [NotNull] string fieldLabel) where T: NamedConstant<T>
        {
            var options = NamedConstant<T>.GetAll()
                .Select(x => x.Key)
                .ToList()
                .CombineAsEnglishSentence();
            return Failure("'" + id + "' is not valid for "+fieldLabel+", options are: "+options, 422);
        }
	}
}