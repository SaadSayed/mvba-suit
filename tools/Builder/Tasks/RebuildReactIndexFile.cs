using System;
using System.IO;
using System.Linq;

namespace Builder.Tasks
{
    internal class RebuildReactIndexFile : TaskHandler
    {
        public const string Name = ":rebuild_react_index_file";
        protected override string TextAfter { get; }
        public override string TaskName => Name;

        public override string[] Prerequisites => new string[] { };

        protected override void Handle()
        {
            Console.WriteLine("\nCopying React index.html files ...\n");

            var webDirectory = settings["suitsystem_web"];
            Console.WriteLine(nameof(RebuildReactIndexFile) + " web_dir_path: " + webDirectory);
            Directory.CreateDirectory(Path.Combine(webDirectory, "Views"));
            Directory.CreateDirectory(Path.Combine(webDirectory, @"Views\UI"));
            var destBaseDir = Path.Combine(webDirectory, "static");
            RemoveOldFiles(destBaseDir);
            var sourceBaseDir = Path.Combine(webDirectory, @"..\SuitSystem.UI\build\static\");
            CopyReactGeneratedFiles(sourceBaseDir, destBaseDir);
            sourceBaseDir = Path.Combine(webDirectory, @"..\SuitSystem.UI\src\");
            CopyImageFiles(sourceBaseDir, destBaseDir);
        }

        private static void CopyReactGeneratedFiles(string sourceBaseDir, string destBaseDir)
        {
            if (!Directory.Exists(destBaseDir))
            {
                Directory.CreateDirectory(destBaseDir);
            }

            CopyJsFiles(sourceBaseDir, destBaseDir);
            CopyCssFiles(sourceBaseDir, destBaseDir);
        }

        private static void CopyCssFiles(string sourceBaseDir, string destBaseDir)
        {
            var sourceCssDir = Path.Combine(sourceBaseDir, "css");
            var sourceCssFiles = Directory.GetFiles(sourceCssDir, "*.css");
            var destCssDir = Path.Combine(destBaseDir, "css");
            if (!Directory.Exists(destCssDir))
            {
                Directory.CreateDirectory(destCssDir);
            }
            foreach (var fullPath in sourceCssFiles)
            {
                var destFileName = Path.Combine(destCssDir, Path.GetFileName(fullPath));
                File.Copy(fullPath, destFileName);
                Console.WriteLine("wrote css file: " + destFileName);
            }

            var sourceCssMapFiles = Directory.GetFiles(sourceCssDir, "*.map");
            foreach (var fullPath in sourceCssMapFiles)
            {
                var destFileName = Path.Combine(destCssDir, Path.GetFileName(fullPath));
                File.Copy(fullPath, destFileName);
                Console.WriteLine("wrote css map file: " + destFileName);
            }
        }

        private static void CopyJsFiles(string sourceBaseDir, string destBaseDir)
        {
            var sourceJsDir = Path.Combine(sourceBaseDir, "js");
            var sourceJsFiles = Directory.GetFiles(sourceJsDir, "*.js");
            var destJsDir = Path.Combine(destBaseDir, "js");
            if (!Directory.Exists(destJsDir))
            {
                Directory.CreateDirectory(destJsDir);
            }
            foreach (var fullPath in sourceJsFiles)
            {
                var destFileName = Path.Combine(destJsDir, Path.GetFileName(fullPath));
                File.Copy(fullPath, destFileName);
                Console.WriteLine("wrote js file: " + destFileName);
            }

            var sourceJsMapFiles = Directory.GetFiles(sourceJsDir, "*.map");
            foreach (var fullPath in sourceJsMapFiles)
            {
                var destFileName = Path.Combine(destJsDir, Path.GetFileName(fullPath));
                File.Copy(fullPath, destFileName);
                Console.WriteLine("wrote js map file: " + destFileName);
            }
        }

        private static void CopyImageFiles(string sourceBaseDir, string destBaseDir)
        {
            var sourceImageDir = Path.Combine(sourceBaseDir, "images");
            var sourceImageFiles = Directory.GetFiles(sourceImageDir, "*.png");
            var destImageDir = Path.Combine(destBaseDir, "images");
            if (!Directory.Exists(destImageDir))
            {
                Directory.CreateDirectory(destImageDir);
            }
            foreach (var fullPath in sourceImageFiles)
            {
                var destFileName = Path.Combine(destImageDir, Path.GetFileName(fullPath));
                File.Copy(fullPath, destFileName, true);
                Console.WriteLine("wrote image file: " + destFileName);
            }
        }


        private static void RemoveOldFiles(string baseDirectory)
        {
            if (!Directory.Exists(baseDirectory))
            {
                return;
            }

            var jsDir = Path.Combine(baseDirectory, "js");
            if (Directory.Exists(jsDir))
            {
                var jsFiles = Directory.GetFiles(jsDir, "*.js").ToList();
                foreach (var fullPath in jsFiles)
                {
                    File.Delete(fullPath);
                    Console.WriteLine("deleted js file: " + fullPath);
                }

                var mapFiles = Directory.GetFiles(jsDir, "*.map").ToList();
                foreach (var fullPath in mapFiles)
                {
                    File.Delete(fullPath);
                    Console.WriteLine("deleted js map file: " + fullPath);
                }

                var licenseFiles = Directory.GetFiles(jsDir, "*.txt").ToList();
                foreach (var fullPath in licenseFiles)
                {
                    File.Delete(fullPath);
                    Console.WriteLine("deleted js license file: " + fullPath);
                }
            }

            var cssDir = Path.Combine(baseDirectory, "css");
            if (!Directory.Exists(cssDir))
            {
                return;
            }

            {
                var cssFiles = Directory.GetFiles(cssDir, "*.css").ToList();
                foreach (var fullPath in cssFiles)
                {
                    File.Delete(fullPath);
                    Console.WriteLine("deleted css file: " + fullPath);
                }

                var mapFiles = Directory.GetFiles(cssDir, "*.map").ToList();
                foreach (var fullPath in mapFiles)
                {
                    File.Delete(fullPath);
                    Console.WriteLine("deleted css map file: " + fullPath);
                }
            }
        }


        protected override string TextBefore { get; }
    }
}