using System;

namespace SuitSystem.Core.Xpertdoc
{
	[Serializable]
	public class TemplateGenerationException : Exception
	{
		public TemplateGenerationException()
		{
		}

		public TemplateGenerationException(string message)
			: base(message)
		{
		}

		public TemplateGenerationException(string message, Exception innerException)
			: base(message, innerException)
		{
		}
	}
}