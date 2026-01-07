using System.Collections.Generic;
using System.Diagnostics;
using System.IO;

using JetBrains.Annotations;

using MediatR;

using MvbaCore;

using Xpertdoc.XDDNDK2.Invoker;

namespace SuitSystem.Core.Common.Xpertdoc
{
    [UsedImplicitly]
    public sealed class GenerateWordDocument : RequestHandler<GenerateWordDocument.Request, Notification>
    {
        private static Notification Generate(Dictionary<string, object> templateData, string templateClassName, Stream fileStream, string templateDllPath)
        {
            using (IInvoker invoker = new IsolatedInvoker())
            {
                invoker.SetLicenseInfo("Weston Binford", "MVBALAW", "DD23H-54J52-2O4F6-8LG42-KJB18");
                foreach (var keyValuePair in templateData)
                {
                    invoker.Properties.Add(keyValuePair.Key, keyValuePair.Value);
                }

                invoker.Properties.Add("IsSubTemplateExecutionIsolated", false);

                using (Stream templateAssemblyStream = new MemoryStream(File.ReadAllBytes(templateDllPath)))
                {
                    invoker.Execute(templateAssemblyStream, fileStream, templateClassName);
                }
            }

            return Notification.Empty;
        }

        protected override Notification Handle(Request request)
        {
            return Generate(request.TemplateData, request.TemplateClassName, request.FileStream, request.TemplateDllPath);
        }

        [DebuggerStepThrough]
        public sealed class Request : IRequest<Notification>
        {
            public Request(Dictionary<string, object> templateData, string templateClassName, Stream fileStream, string templateDllPath)
            {
                TemplateData = templateData;
                TemplateClassName = templateClassName;
                FileStream = fileStream;
                TemplateDllPath = templateDllPath;
            }

            public Dictionary<string, object> TemplateData { get; }
            public string TemplateClassName { get; }
            public Stream FileStream { get; }
            public string TemplateDllPath { get; }
        }
    }
}