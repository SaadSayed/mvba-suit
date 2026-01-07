using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

using FluentAssert;

using JetBrains.Annotations;

using SuitSystem.Core.Extensions;

namespace Tests.Fakes
{
	[UsedImplicitly]
	public class FileSystemServiceFake : ITestFileSystem
	{
		private readonly Dictionary<string, object> _fileSystem = new Dictionary<string, object>();

		public Dictionary<string, object> FileSystem => _fileSystem;

		public void Copy(string fromPath, string toPath, bool overwrite = true)
		{
			if (overwrite)
			{
				_fileSystem.Remove(toPath);
			}
			using (var source = OpenRead(fromPath))
			{
				Writefile(toPath, source);
			}
		}

		public void AppendAllText(string filePath, string textToAppend)
		{
			throw new NotImplementedException();
		}

		public DirectoryInfo CreateDirectory(string directoryPath)
		{
			var directoryInfo = new DirectoryInfo(directoryPath);
			if (!DirectoryExists(directoryPath))
			{
				_fileSystem.Add(directoryPath, directoryInfo);
				return directoryInfo;
			}
			return directoryInfo;
		}

		public StreamWriter CreateFile(string filePath, Encoding encoding=null)
		{
			var memoryStream = new MemoryStream();
			_fileSystem.Remove(filePath);
			_fileSystem.Add(filePath, memoryStream);
			var streamWriter = encoding is null ? new StreamWriter(memoryStream) : new StreamWriter(memoryStream, encoding);
			return streamWriter;
		}

		public TextWriter CreateTextFile(string filePath)
		{
			var stringWriter = new StringWriter();
			_fileSystem.Add(filePath, stringWriter);
			return stringWriter;
		}

		public IList<string> GetDirectories([NotNull] string dirPath, [CanBeNull] string match = null, SearchOption option = SearchOption.TopDirectoryOnly)
		{
			var path = dirPath;
			if (!path.EndsWith("\\"))
			{
				path += "\\";
			}
			var result = new HashSet<string>();
			foreach (var file in _fileSystem.Keys.Where(x => x.StartsWith(path)))
			{
				var f = !(Path.GetFileName(file) is null) ? Path.GetDirectoryName(file) : file;
				if (f is null)
				{
					continue;
				}
				if (option == SearchOption.AllDirectories)
				{
					if (match is null || Regex.IsMatch(f, match))
						result.Add(f);
					continue;
				}
				var end = file.IndexOf('\\', path.Length);
				if (end == -1)
				{
					if (match is null || Regex.IsMatch(f, match))
						result.Add(f);
					continue;
				}
				f = f.Substring(0, end);
				if (match is null || Regex.IsMatch(f, match))
					result.Add(f);
			}
			return result.ToList();
		}

		public void DeleteDirectoryContents(string dirPath)
		{
			var path = dirPath;
			if (!path.EndsWith("\\"))
			{
				path += "\\";
			}
			foreach (var file in _fileSystem.Keys.Where(x => x.StartsWith(path)).ToList())
			{
				_fileSystem.Remove(file);
			}
		}

		public void DeleteDirectoryRecursive(string dirPath)
		{
			throw new NotImplementedException();
		}

		public bool DeleteFile(string filePath)
		{
			return _fileSystem.Remove(filePath);
		}

		public bool DirectoryExists(string directoryPath)
		{
			if (!_fileSystem.TryGetValue(directoryPath, out var directory))
			{
				return false;
			}
			return directory is DirectoryInfo;
		}

		public bool FileExists(string filePath)
		{
			if (!_fileSystem.TryGetValue(filePath, out var file))
			{
				return false;
			}
			return file is string || file is StringWriter || file is MemoryStream;
		}

		public string GetCurrentWebApplicationPath()
		{
			return Environment.CurrentDirectory;
		}

		public DirectoryInfo GetDirectoryInfo(string directoryPath)
		{
			throw new NotImplementedException();
		}

		public string[] GetFiles(string filePath, string searchPattern)
		{
			var filesInDirectory = _fileSystem
				.Where(x => !(x.Value is DirectoryInfo))
				.Select(x => x.Key)
				.Where(x => x.StartsWith(filePath))
				.ToList();
			var regexPattern = searchPattern.Replace("*", ".*");
			var filesThatMatchPattern = filesInDirectory
				.Where(x => Regex.IsMatch(x, regexPattern))
				.ToArray();
			return filesThatMatchPattern;
		}

		public IEnumerable<string> GetNamesOfFilesInDirectory(string directoryPath)
		{
			throw new NotImplementedException();
		}

		public void MoveFile(string oldFilePath, string newFilePath)
		{
			_fileSystem[newFilePath] = _fileSystem[oldFilePath];
			_fileSystem.Remove(oldFilePath);
		}

		public Stream OpenRead(string filePath)
		{
			var file = _fileSystem
				.Where(x => !(x.Value is DirectoryInfo))
				.Where(x => x.Key.Equals(filePath))
				.ToArray();
			if (!file.Any())
			{
				throw new FileNotFoundException("No such file: " + filePath);
			}

			var utf8Encoding = EncodingExtensions.UTF8EncodingWithoutByteOrderMarker;
			var fileContent = ReadAllText(filePath, utf8Encoding);
			var repo = new MemoryStream();
			var stringBytes = utf8Encoding.GetBytes(fileContent);
			repo.Write(stringBytes, 0, stringBytes.Length);
			repo.Seek(0, SeekOrigin.Begin);

			return repo;
		}

		public IEnumerable<string> ReadLines(string filePath, Encoding encoding = null)
		{
			return ReadAllLines(filePath, encoding);
		}

		public string[] ReadAllLines(string filePath, Encoding encoding =null)
		{
			var text = ReadAllText(filePath, encoding);
			var lines = new List<string>();
			using (var reader = new StringReader(text))
			{
				string line;
				while (!((line = reader.ReadLine()) is null))
				{
					lines.Add(line);
				}
			}
			return lines.ToArray();
		}

		public string ReadAllText(string filePath, Encoding encoding = null)
		{
			var files = GetFiles(filePath, ".*").ToList();
			if (!files.Contains(filePath))
			{
				files.Count.ShouldBeEqualTo(1, files.Join("\t"));
			}

			var content = _fileSystem[filePath];
			if (content is MemoryStream ms)
			{
				return (encoding??Encoding.ASCII).GetString(ms.ToArray());
			}
			var stringWriter = (StringWriter)content;
			return stringWriter.ToString();
		}

		public void Writefile(string filePath, Stream stream)
		{
			var ms = new MemoryStream();
			stream.CopyTo(ms);
			_fileSystem[filePath] = ms;
		}

		public void Writefile(string filePath, string data)
		{
			var stringBuilder = new StringBuilder();
			stringBuilder.Append(data);
			if (_fileSystem.ContainsKey(filePath))
			{
				_fileSystem[filePath] = new StringWriter(stringBuilder);
			}
			else
			{
				_fileSystem.Add(filePath, new StringWriter(stringBuilder));
			}
		}
	}
}