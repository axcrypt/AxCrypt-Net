using System;
using System.Collections.Generic;
using System.Text;

namespace AxCrypt.Core.Runtime
{
    public interface IInMemoryFileSystem
    {
        void Mount();
        void Unmount();

        string Storage { get; }

        /// <summary>
        /// True when the platform driver this implementation needs is actually
        /// present on the machine. Check before calling <see cref="Mount"/> —
        /// mounting without the driver throws.
        /// </summary>
        bool IsInstalled { get; }

        /// <summary>
        /// Raised when the drive was stopped by something else than <see cref="Unmount"/>, for example because
        /// its driver was updated or removed. <see cref="Storage"/> is already empty, but the files are still in
        /// memory and can be read with <see cref="ReadFolder"/> until <see cref="Unmount"/> is called.
        /// </summary>
        event EventHandler StoppedUnexpectedly;

        /// <summary>
        /// True when the path is on this drive, also after the drive has stopped.
        /// </summary>
        bool IsOnDrive(string path);

        /// <summary>
        /// The files directly in a folder on the drive, read from memory. Works after the drive has stopped.
        /// Leaves out hidden and temporary files, which programs keep next to an open document.
        /// </summary>
        IEnumerable<InMemoryFile> ReadFolder(string folderPath);
    }

    public class InMemoryFile
    {
        public InMemoryFile(string name, byte[] data, DateTime lastWriteTimeUtc)
        {
            Name = name;
            Data = data;
            LastWriteTimeUtc = lastWriteTimeUtc;
        }

        public string Name { get; }

        public byte[] Data { get; }

        public DateTime LastWriteTimeUtc { get; }
    }
}
