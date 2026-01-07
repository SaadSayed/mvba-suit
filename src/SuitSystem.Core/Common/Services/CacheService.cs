using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;

using JetBrains.Annotations;

using log4net;

using MediatR;

using SuitSystem.Core.Common.Messaging;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service;
using SuitSystem.Core.Utilities.Json;

namespace SuitSystem.Core.Common.Services
{
	public class CacheService
	{
		private readonly string _cacheDirectory;
		private readonly int _minutesToCacheResults;
		private readonly IMediator _mediator;
		public const string ErrorFileSuffix = "_error";
		private static readonly ILog developerErrorLogger = LogManager.GetLogger(ChatDeveloperAppender.ConfigLabel);

		[System.Diagnostics.DebuggerStepThrough]
		public CacheService(
			string cacheDirectory, 
			IMediator mediator, 
			int minutesToCacheResults = 60 /*minutes*/*16 /*hours*/)
		{
			_cacheDirectory = cacheDirectory;
			_mediator = mediator;
			Directory.CreateDirectory(_cacheDirectory);
			_minutesToCacheResults = minutesToCacheResults;
		}

		public IEnumerable<string> Keys => Directory.GetFiles(_cacheDirectory).Select<string, string>(Path.GetFileName);

		public void ClearCachedFiles([CanBeNull] string partialFileName=null)
		{
			foreach (var file in Directory.GetFiles(_cacheDirectory))
			{
				if (!(partialFileName is null) && !Path.GetFileName(file).Contains(partialFileName))
				{
					continue;
				}
				try
				{
					_mediator.Send(new DeletePhysicalFile.Request(file)).Wait();
				}
				catch (Exception innerException)
				{
					developerErrorLogger.Error($"Caught exception deleting a file in CacheService.ClearCachedFiles: {file}", innerException);
				}
			}
		}

// ReSharper disable once ReturnTypeCanBeEnumerable.Global

		public string CreateCachedFilePath(string partialPath)
		{
			var cachedFilePath = Path.Combine(_cacheDirectory, partialPath);
			return cachedFilePath;
		}

		// ReSharper disable once MemberCanBePrivate.Global
		public bool Exists(string key)
		{
			var cacheFilePath = CreateCachedFilePath(key);
			return _mediator.FileExists(cacheFilePath);
		}

		// ReSharper disable once MemberCanBePrivate.Global
		public bool HasError(string key)
		{
			var cachedErrorFilePath = CreateCachedFilePath(key + ErrorFileSuffix);
			return _mediator.FileExists(cachedErrorFilePath);
		}

		// ReSharper disable once UnusedMember.Global
		public T GetOrUpdate<T>(string partialFilePath, Func<T> fetch, Action<string, T> writeToDisk,
			Func<string, T> readFromDisk, bool retryErrors = false)
		{
			var cacheFilePath = CreateCachedFilePath(partialFilePath);
			if (!Exists(partialFilePath) || retryErrors && HasError(partialFilePath) || RemoveIfOlderThan(partialFilePath, _minutesToCacheResults))
			{
				T item;
				// fetch it
				try
				{
					item = fetch();
					TryDeleteErrorFile(partialFilePath);
				}
				catch (Exception ex)
				{
					if (!Exists(cacheFilePath))
					{
						throw new ApplicationException(
							$"Unable to fetch {Path.GetFileNameWithoutExtension(cacheFilePath)} from cache: {ex.Message}", ex);
					}
					return new JsonReaderWriter().DeserializeFromFile<T>(cacheFilePath);
				}

				// store it
				try
				{
					writeToDisk(cacheFilePath, item);
				}
				catch (Exception innerException)
				{
					developerErrorLogger.Error($"Caught exception deleting a file in CacheService.GetOrUpdate: CacheFilePath: {cacheFilePath}, Item: {item}", innerException);
				}
				return item;
			}
			return readFromDisk(cacheFilePath);
		}

		public void Remove(string key)
		{
			RemoveIfOlderThan(key);
		}

		public bool RemoveIfOlderThan(string key, int minutes = 0)
		{
			if (!Exists(key))
				return false;
			var cacheFilePath = CreateCachedFilePath(key);
			var ageInMinutes = (DateTime.Now - new FileInfo(cacheFilePath).LastWriteTime).TotalMinutes;
			if (ageInMinutes < minutes)
			{
				return false;
			}
			try
			{
				_mediator.Send(new DeletePhysicalFile.Request(cacheFilePath)).Wait();
				TryDeleteErrorFile(key);
			}
			catch
			{
				return false;
			}
			return true;
		}

		private void TryDeleteErrorFile(string key)
		{
			try
			{
				if (HasError(key))
				{
					var cachedErrorFilePath = CreateCachedFilePath(key+ErrorFileSuffix);
					_mediator.Send(new DeletePhysicalFile.Request(cachedErrorFilePath)).Wait();
				}
			}
			catch (Exception innerException)
			{
				developerErrorLogger.Error("Caught exception deleting a file in CacheService.TryDeleteErrorFile.", innerException);
			}
		}
	}
}