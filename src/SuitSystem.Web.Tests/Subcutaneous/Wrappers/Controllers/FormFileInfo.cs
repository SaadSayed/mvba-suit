namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers
{
    public class FormFileInfo
    {
        public string FileName { get; }
        public string Key { get; }

        public FormFileInfo(string fileName, string key)
        {
            FileName = fileName;
            Key = key;
        }
    }
}