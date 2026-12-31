using AxCrypt.Abstractions;
using AxCrypt.Core.IO;
using AxCrypt.Core.Session;
using AxCrypt.Core.UI;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

using static AxCrypt.Abstractions.TypeResolve;

namespace AxCrypt.Core.Runtime
{
    /// <summary>
    /// Saves the work on a virtual drive that stopped while files were open on it.
    ///
    /// The drive is gone, but the decrypted files are still in our memory. Files with changes that are not encrypted
    /// yet are moved to the temporary folder and tracked there, so that the normal clean-up encrypts and wipes them.
    /// All other files are closed, and never reach the disk.
    /// </summary>
    public class VirtualDriveRescue
    {
        private readonly IInMemoryFileSystem _drive;

        public VirtualDriveRescue(IInMemoryFileSystem drive)
        {
            _drive = drive ?? throw new ArgumentNullException(nameof(drive));
        }

        /// <summary>
        /// Call after new temporary files have been directed away from the drive.
        /// </summary>
        /// <returns>The names of the files with changes that could not be saved.</returns>
        public async Task<IEnumerable<string>> RescueAsync()
        {
            List<string> lost = new List<string>();
            await Resolve.FileSystemState.ForEach((ActiveFile activeFile) => Task.FromResult(Rescue(activeFile, lost)));
            return lost;
        }

        private ActiveFile Rescue(ActiveFile activeFile, List<string> lost)
        {
            string decryptedPath = activeFile.DecryptedFileInfo.FullName;
            if (!_drive.IsOnDrive(decryptedPath))
            {
                return activeFile;
            }

            string name = Resolve.Portable.Path().GetFileName(decryptedPath);
            IList<InMemoryFile> files = _drive.ReadFolder(Resolve.Portable.Path().GetDirectoryName(decryptedPath)).ToList();

            // The status is not checked: a check that ran after the drive stopped can already have marked the file as
            // closed. A file that was really cleaned up is no longer in memory. Other files in the folder are new
            // ones that the user saved there, and the clean-up encrypts those as well.
            bool hasUnsavedWork = files.Any(f => !IsSame(f.Name, name) || f.LastWriteTimeUtc > activeFile.Properties.LastEncryptionWriteTimeUtc);
            if (!hasUnsavedWork)
            {
                return Closed(activeFile);
            }

            IDataContainer folder = null;
            try
            {
                folder = New<FileWorkFolder>().CreateTemporaryFolder();
                foreach (InMemoryFile file in files)
                {
                    Write(file, folder.FileItemInfo(file.Name));
                }
                return new ActiveFile(activeFile, folder.FileItemInfo(name), ActiveFileStatus.AssumedOpenAndDecrypted);
            }
            catch (Exception ex)
            {
                New<IReport>().Exception(ex);
                lost.Add(name);
                WipeQuietly(folder);
                return Closed(activeFile);
            }
        }

        private static bool IsSame(string left, string right)
        {
            return string.Equals(left, right, StringComparison.OrdinalIgnoreCase);
        }

        private static ActiveFile Closed(ActiveFile activeFile)
        {
            return activeFile.IsDecrypted ? new ActiveFile(activeFile, ActiveFileStatus.NotDecrypted) : activeFile;
        }

        private static void Write(InMemoryFile file, IDataStore destination)
        {
            using (Stream stream = destination.OpenWrite())
            {
                stream.Write(file.Data, 0, file.Data.Length);
            }

            // The clean-up compares this time to see that the file has changed.
            destination.SetFileTimes(file.LastWriteTimeUtc, file.LastWriteTimeUtc, file.LastWriteTimeUtc);
        }

        private static void WipeQuietly(IDataContainer folder)
        {
            if (folder == null)
            {
                return;
            }

            try
            {
                foreach (IDataStore file in folder.Files.ToList())
                {
                    using (FileLock fileLock = New<FileLocker>().Acquire(file))
                    {
                        New<AxCryptFile>().Wipe(fileLock, new ProgressContext());
                    }
                }
                folder.Delete();
            }
            catch (Exception ex)
            {
                New<IReport>().Exception(ex);
            }
        }
    }
}
