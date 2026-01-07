using System.IO;
using System.Web;

using JetBrains.Annotations;

using MvbaCore.Services;

using SuitSystem.Core.Common.InversionOfControl;

namespace SuitSystem.Core.Web.Actions.Wrappers
{
    public interface IHttpPostedFileBaseWrapper
    {
        bool HavePostedFile { get; }
        string FileName { get; }
        int ContentLength { get; }
        string ContentType { get; }
        byte[] Bytes { get; }
        void SaveAs(string path);
    }

    [UsedImplicitly]
    public class HttpPostedFileBaseWrapper : IHttpPostedFileBaseWrapper
    {
        private readonly HttpPostedFileBase _postedFile;
        private byte[] _bytes;

        [System.Diagnostics.DebuggerStepThrough]
        public HttpPostedFileBaseWrapper(HttpPostedFileBase postedFile)
        {
            _postedFile = postedFile;
        }

        public bool HavePostedFile => !(_postedFile is null);

        public string FileName => _postedFile.FileName;
        public int ContentLength => _postedFile.ContentLength;
        public string ContentType => _postedFile.ContentType;
        public byte[] Bytes
        {
            get
            {
                _postedFile.InputStream.Position = 0;
                var inputStream = _postedFile.InputStream;
                if (!(inputStream is MemoryStream memoryStream))
                {
                    memoryStream = new MemoryStream();
                    inputStream.CopyTo(memoryStream);
                }

                _bytes = memoryStream.ToArray();

                _postedFile.InputStream.Position = 0;
                return _bytes;
            }
        }

        public void SaveAs(string path)
        {
            if (!(_bytes is null))
            {
                var memoryStream = new MemoryStream(_bytes);
                IoCUtility.GetInstance<IFileSystemService>().Writefile(path, memoryStream);
            }
            else
            {
                _postedFile.SaveAs(path);
            }
        }
    }
}