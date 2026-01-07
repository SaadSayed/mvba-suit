using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Threading;

using JetBrains.Annotations;

using MvbaCore.Services;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Persistence;

namespace Tests.Fakes
{
	public interface ITestFileSystem : IFileSystemService
	{
		Dictionary<string, object> FileSystem { get; }
	}

	[UsedImplicitly]
	public class FileSystemServiceShim : ITestFileSystem
	{
		private static readonly int[] FileSystemLock = Array.Empty<int>();
		private static readonly Dictionary<int, IFileSystemService> ThreadFileSystems = new Dictionary<int, IFileSystemService>();

		public Dictionary<string, object> FileSystem => ((FileSystemServiceFake)GetFileSystem()).FileSystem;

		public void Copy(string fromPath, string toPath, bool overwrite = true)
		{
			GetFileSystem().Copy(fromPath, toPath, overwrite);
		}

		public void AppendAllText(string filePath, string textToAppend)
		{
			GetFileSystem().AppendAllText(filePath, textToAppend);
		}

		public DirectoryInfo CreateDirectory(string directoryPath)
		{
			return GetFileSystem().CreateDirectory(directoryPath);
		}

		public StreamWriter CreateFile(string filePath, Encoding encoding = null)
		{
			return GetFileSystem().CreateFile(filePath, encoding);
		}

		public TextWriter CreateTextFile(string filePath)
		{
			return GetFileSystem().CreateTextFile(filePath);
		}

		public void DeleteDirectoryContents(string dirPath)
		{
			GetFileSystem().DeleteDirectoryContents(dirPath);
		}

		public void DeleteDirectoryRecursive(string dirPath)
		{
			GetFileSystem().DeleteDirectoryRecursive(dirPath);
		}

		public bool DeleteFile(string filePath)
		{
			return GetFileSystem().DeleteFile(filePath);
		}

		public bool DirectoryExists(string directoryPath)
		{
			return GetFileSystem().DirectoryExists(directoryPath);
		}

		public bool FileExists(string filePath)
		{
			return GetFileSystem().FileExists(filePath);
		}

		public string GetCurrentWebApplicationPath()
		{
			return GetFileSystem().GetCurrentWebApplicationPath();
		}

		public DirectoryInfo GetDirectoryInfo(string directoryPath)
		{
			return GetFileSystem().GetDirectoryInfo(directoryPath);
		}

		public string[] GetFiles(string filePath, string searchPattern)
		{
			return GetFileSystem().GetFiles(filePath, searchPattern);
		}

		public IEnumerable<string> GetNamesOfFilesInDirectory(string directoryPath)
		{
			return GetFileSystem().GetNamesOfFilesInDirectory(directoryPath);
		}

		public void MoveFile(string oldFilePath, string newFilePath)
		{
			GetFileSystem().MoveFile(oldFilePath, newFilePath);
		}

		[DebuggerStepThrough]
		public Stream OpenRead(string filePath)
		{
			return GetFileSystem().OpenRead(filePath);
		}

		public IEnumerable<string> ReadLines(string filePath, Encoding encoding = null)
		{
			return GetFileSystem().ReadLines(filePath, encoding);
		}

		public string[] ReadAllLines(string filePath, Encoding encoding=null)
		{
			return GetFileSystem().ReadAllLines(filePath, encoding);
		}

		public string ReadAllText(string filePath, Encoding encoding=null)
		{
			return GetFileSystem().ReadAllText(filePath, encoding);
		}

		public void Writefile(string filePath, Stream data)
		{
			GetFileSystem().Writefile(filePath, data);
		}

		public void Writefile(string filePath, string data)
		{
			GetFileSystem().Writefile(filePath, data);
		}

		public IList<string> GetDirectories(string dirPath, string match = null, SearchOption option = SearchOption.TopDirectoryOnly)
		{
			return GetFileSystem().GetDirectories(dirPath, match, option);
		}

		private static IFileSystemService GetFileSystem()
		{
			var id = Thread.CurrentThread.ManagedThreadId;
			if (!ThreadFileSystems.TryGetValue(id, out var fileSystemService))
			{
				lock (FileSystemLock)
				{
					if (!ThreadFileSystems.TryGetValue(id, out fileSystemService))
					{
						fileSystemService = new FileSystemServiceFake();
						ThreadFileSystems.Add(id, fileSystemService);
					}
				}
			}
			return fileSystemService;
		}

		public static void ResetThreadFileSystem()
		{
			IoCUtility.GetInstance<ICachingRepository>().EvictAll();
			var id = Thread.CurrentThread.ManagedThreadId;
			if (ThreadFileSystems.ContainsKey(id))
			{
				ThreadFileSystems[id] = new FileSystemServiceFake();
			}
		}
	}
}