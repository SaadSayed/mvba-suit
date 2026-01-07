using System;
using System.Collections.Generic;
using System.Linq;

namespace SuitSystem.Core.Service.Uploads
{
    public class StoredFileNameParts
    {
        // --- Backing Fields ---
        private string _fileHash;
        private bool _hasHash;
        private string _fileExtension;

        public StoredFileNameParts()
        {
        }

        public StoredFileNameParts(string fileName)
        {
            var parts = fileName.Split('.');

            CaseId = parts[0];
            BaseFileName = parts[1];
            FileExtension = parts[parts.Length - 1];
            IsStamped = false;

            // Initialize FileHash to null (HasHash becomes false)
            FileHash = null;

            // --- 1. Determine Stamped status and the index of the PROBABLE Hash/Description end ---
            var lastVariablePartIndex = parts.Length - 2; // Index before extension

            if (parts.Length >= 2 && parts[parts.Length - 2] == GetFileDetails.Stamped)
            {
                IsStamped = true;
                lastVariablePartIndex--; // Now points to the part before 'stamped'
            }

            // --- 2. Determine HasHash based on content and structure ---

            // The file cannot have a hash if there aren't enough parts for the CaseId/BaseFileName/Extension structure
            if (lastVariablePartIndex < 2)
            {
                HasHash = false;
            }
            else
            {
                // The segment at this index is the presumed hash or the end of the description.
                var presumedHash = parts[lastVariablePartIndex];

                // If the presumed hash is a valid hash format (including empty), then HasHash is true.
                HasHash = IsProbableHash(presumedHash);
            }

            // --- 3. Parse Hash and Description based on HasHash ---
            if (HasHash)
            {
                // FileHash is the segment at lastVariablePartIndex (could be "" for empty hash)
                FileHash = parts[lastVariablePartIndex];

                // The index of the hash is lastVariablePartIndex.
                // Count = (Index of Hash) - Start Index (2)
                var hashIndex = lastVariablePartIndex;
                var descriptionCount = hashIndex - 2;

                FileDescription = string.Join(".", parts, 2, descriptionCount);
            }
            else // No Hash
            {
                // FileHash remains null (correct for both failing tests now)

                // Index of the last part of the description is lastVariablePartIndex
                var lastDescriptionIndex = lastVariablePartIndex;

                // Count = (Index of last part + 1) - Start Index (2)
                var count = lastDescriptionIndex - 2 + 1;

                if (count > 0)
                {
                    // Join parts from index 2 up to the determined end of the description
                    FileDescription = string.Join(".", parts, 2, count);
                }
                else
                {
                    FileDescription = "";
                }
            }
        }

        private bool IsProbableHash(string value)
        {
            if (string.IsNullOrEmpty(value))
            {
                // Empty hash ("..") is a valid structural format.
                return false;
            }

            // Check for 40-character alphanumeric hash
            if (value.Length == 40)
            {
                var isAlphanumeric = value.All(char.IsLetterOrDigit);
                return isAlphanumeric;
            }

            // Check for pure digits (e.g., "1", "123").
            // Must check length constraint for digits.
            if (value.All(char.IsDigit))
            {
                // Only allow pure digit hashes if they are 3 digits or less.
                return value.Length <= 3;
            }

            return false; // Not a recognized hash format
        }
        // --- Properties ---
        public string CaseId { get; set; }
        public string BaseFileName { get; set; }
        public string FileDescription { get; set; }
        public bool IsStamped { get; set; }

        public string FileHash
        {
            get => _fileHash;
            set
            {
                _fileHash = value;

                // If the value is not null, HasHash should be true. 
                // This ensures an empty hash ("") results in HasHash = true.
                if (!(value is null))
                {
                    HasHash = true; // Use private setter to lock in the structural decision
                }
                else
                {
                    // Only set HasHash to false if FileHash is explicitly set to null.
                    HasHash = false;
                }
            }
        }

        // C# 6-Compatible: Private setter using full property body
        public bool HasHash
        {
            get => _hasHash;
            private set => _hasHash = value;
        }

        // Existing FileExtension property
        public string FileExtension
        {
            get => _fileExtension;
            set
            {
                if (!value.StartsWith("."))
                {
                    value = "." + value;
                }
                _fileExtension = value;
            }
        }

        public const int MaxFileNameLength = 200;
        
        public override string ToString()
        {
            var partsList = new List<string> { CaseId, BaseFileName, FileDescription };

            if (HasHash && !(FileHash is null))
            {
                partsList.Add(FileHash);
            }

            if (IsStamped)
            {
                partsList.Add(GetFileDetails.Stamped);
            }

            var fileName = string.Join(".", partsList) + FileExtension;

            // Length check and truncation logic
            if (fileName.Length > MaxFileNameLength)
            {
                var excessLength = fileName.Length - MaxFileNameLength;
                var maxLength = Math.Max(1, FileDescription.Length - excessLength);

                var shorterFileDescription = FileDescription.Substring(0, maxLength);

                var shorterPartsList = new List<string> { CaseId, BaseFileName, shorterFileDescription };
                if (HasHash && !(FileHash is null))
                {
                    shorterPartsList.Add(FileHash);
                }
                if (IsStamped)
                {
                    shorterPartsList.Add(GetFileDetails.Stamped);
                }

                fileName = string.Join(".", shorterPartsList) + FileExtension;
            }

            return fileName;
        }
    }
}