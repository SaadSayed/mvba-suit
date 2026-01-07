namespace SuitSystem.Core.Common.Xpertdoc
{
	public interface IXpertdocTemplateData
	{
		string OutputPath { get; set; }
		string TemplateClassName { get; set; }
		string TemplateDllPath { get; set; }
	}
}