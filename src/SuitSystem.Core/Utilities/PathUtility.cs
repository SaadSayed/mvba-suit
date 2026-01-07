using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;

using JetBrains.Annotations;

using MvbaCore.ApplicationConfiguration;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.InversionOfControl;

namespace SuitSystem.Core.Utilities
{
	public static class PathUtility
	{
        private static string _databaseInitializationScripts;
        private static string _databaseUpdateScripts;

        public static string AppBase
        {
            get
            {
                string path;
                try
                {
                    path = IoCUtility.GetInstance<IApplicationConfigurationSettingProvider>().GetSetting(ApplicationConfigurationKeys.SuitSystem.AppBase);
                }
                catch(Exception) // happens during message processor install/uninstall
                {
                    path = ConfigurationManager.AppSettings[ApplicationConfigurationKeys.SuitSystem.AppBase];
                }

                return path.Replace("/", "\\");
            }
        }
        
        public static string AppDirectory { get; } = Path.Combine(SuitSystemWeb, "app");

        public static string DatabaseInitializationScripts => _databaseInitializationScripts ?? (_databaseInitializationScripts = TryFindSubDir(AppBase, "InitializationScripts"));

        public static string DatabaseUpdateScripts => _databaseUpdateScripts ?? (_databaseUpdateScripts = TryFindSubDir(AppBase, "UpdateScripts"));

		public static string LibDirectory { get; } = TryFindSubDir(AppBase, "lib");

        public static string PfxDirectory
        {
            get
            {
                string path;
                try
                {
                    path = IoCUtility.GetInstance<IApplicationConfigurationSettingProvider>().GetSetting(ApplicationConfigurationKeys.SuitSystem.PfxCertificatesDir);
                }
                catch (Exception) // happens during message processor install/uninstall
                {
                    path = ConfigurationManager.AppSettings[ApplicationConfigurationKeys.SuitSystem.PfxCertificatesDir];
                }
                return path;
            }
        }

        public static string SuitLogs
        {
            get
            {
                var dir = TryFindSubDir(AppBase, "SuitSystem.Logs");
                if (dir is null)
                {
                    dir = Path.Combine(AppBase, "SuitSystem.Logs");
                    Directory.CreateDirectory(dir);
                }

                return dir;
            }
        }

        [NotNull]
        public static string SuitMessages
        {
            get
            {
                var dir = TryFindSubDir(AppBase, "SuitSystem.Messages");
                if (dir is null)
                {
                    dir = Path.Combine(AppBase, "SuitSystem.Messages");
                    Directory.CreateDirectory(dir);
                }

                return dir;
            }
        }

        public static string SuitSystemWeb => TryFindSubDir(AppBase, "SuitSystem.Web");

        // A static dictionary to cache search results. This is a simple in-memory cache.
        // The key is a combination of the starting directory and the subdirectory name.
        // The value is the full path to the found subdirectory (or null if not found).
        private static IDictionary<string, string> _searchCache = new Dictionary<string, string>();

        /// <summary>
        /// Attempts to find a subdirectory with a specific name by performing a breadth-first search.
        /// Results are cached to avoid redundant file system access in subsequent calls.
        /// </summary>
        /// <param name="startingDir">The directory to begin the search from.</param>
        /// <param name="subDirName">The name of the subdirectory to find.</param>
        /// <returns>The full path to the found subdirectory, or null if it does not exist.</returns>
        [CanBeNull]
        public static string TryFindSubDir(string startingDir, string subDirName)
        {
            // Create a unique cache key from the inputs to identify this specific search query.
            var cacheKey = $"{startingDir}|{subDirName}";

            // Add a defensive null check here. While the static readonly field should
            // never be null, this prevents a NullReferenceException in unexpected scenarios,
            // such as an external process (e.g., a test runner) resetting the class state.
            if (_searchCache is null)
            {
                // This code block should ideally never be reached.
                _searchCache = new Dictionary<string, string>();
            }
            
            // Check if the result is already in the cache.
            // If it is, return the cached value immediately to save on file system I/O.
            if (_searchCache.TryGetValue(cacheKey, out var cachedResult))
            {
                return cachedResult;
            }

            // The result was not in the cache, so perform the directory search.
            var folders = new Queue<string>();
            folders.Enqueue(startingDir);

            while (folders.Count != 0)
            {
                var currentFolder = folders.Dequeue();
                try
                {
                    // Get all subdirectories in the current folder, without recursing further.
                    var foldersInCurrent = Directory.GetDirectories(currentFolder, "*.*", SearchOption.TopDirectoryOnly);
                    foreach (var folder in foldersInCurrent)
                    {
                        // Check if the current folder's name matches the one we are looking for.
                        if (Path.GetFileName(folder).Equals(subDirName))
                        {
                            // Found the directory. Cache the result before returning it.
                            // This will prevent the search from running again for the same query.
                            _searchCache[cacheKey] = folder;
                            return folder;
                        }

                        // If not found, add this folder to the queue to be searched later.
                        folders.Enqueue(folder);
                    }
                }
                catch (UnauthorizedAccessException ex)
                {
                    // Handle cases where we don't have permission to access a directory.
                    // We'll log the error and continue the search.
                    Console.Error.WriteLine($"Access denied to directory: {currentFolder}. Error: {ex.Message}");
                }
                catch (Exception ex)
                {
                    // Catch any other exceptions that might occur during directory access.
                    Console.Error.WriteLine($"An unexpected error occurred while searching in {currentFolder}. Error: {ex.Message}");
                }
            }

            // If the loop finishes without finding the directory, log an error message.
            Console.Error.WriteLine($"Could not find sub directory {subDirName} under {startingDir}");

            // Directory was not found. Cache null for this query to avoid future failed searches.
            _searchCache[cacheKey] = null;
            return null;
        }
    }
}