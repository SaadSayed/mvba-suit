using System.IO;
using System.Web;

using MediatR;

using MvbaCore.Services;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Wrappers;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers
{
    public class SubcutaneousHttpPostedFileBaseWrapper : IHttpPostedFileBaseWrapper
    {
        public SubcutaneousHttpPostedFileBaseWrapper(string filePath)
        {
            FileName = filePath;
        }

        public bool HavePostedFile => true;
        public string FileName { get; set; }
        public int ContentLength => Bytes.Length;
        public string ContentType => MimeMapping.GetMimeMapping(FileName);
        public byte[] Bytes
        {
            get
            {
                var sourceStream = IoCUtility.GetInstance<IFileSystemService>().OpenRead(FileName);
                using (var memoryStream = new MemoryStream())
                {
                    sourceStream.CopyTo(memoryStream);
                    return memoryStream.ToArray();
                }
            }
        }

        public void SaveAs(string path)
        {
            IoCUtility.GetInstance<IMediator>().CopyFile(FileName, path);
        }
    }
}