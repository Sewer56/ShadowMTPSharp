using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using MTPLib.Structs;
using MTPLib.Util;
using String = MTPLib.Util.String;

namespace MTPLib
{
    public unsafe class MotionPackage
    {
        private const string PropertiesFileName = "Properties.json";
        private const string FileOrderFileName = "FileOrder.txt";
        private const string MotionExtension = "MTN";

        /// <summary>
        /// Retrieves a native header for this package.
        /// </summary>
        public MotionPackageHeader Header => MotionPackageHeader.FromPackage(this);

        /// <summary>
        /// Platform the package is read from and written to.
        /// </summary>
        public MtpPlatform Platform { get; set; } = MtpPlatform.GameCube;

        /// <summary>
        /// Contains all of the file entries for this archive.
        /// </summary>
        public ManagedAnimationEntry[] Entries { get; set; }

        public MotionPackage() { }

        /// <summary>
        /// Creates a <see cref="MotionPackage"/> given a list of file entries.
        /// </summary>
        public MotionPackage(ManagedAnimationEntry[] entries, MtpPlatform platform = MtpPlatform.GameCube)
        {
            Entries  = entries;
            Platform = platform;
        }

        /// <summary>
        /// Extracts the current <see cref="MotionPackage"/> and all associated properties to a directory.
        /// </summary>
        /// <param name="directoryPath">The directory to extract to.</param>
        public void ToDirectory(string directoryPath)
        {
            var animationProperties = new MotionPackageAnimationProperties(this);
            var fullDirectoryPath   = Path.GetFullPath(directoryPath);
            var propertiesPath      = Path.Combine(fullDirectoryPath, PropertiesFileName);
            var fileOrderPath = Path.Combine(fullDirectoryPath, FileOrderFileName);

            File.WriteAllBytes(propertiesPath, animationProperties.ToJson());

            var orderList = new List<string>();
            foreach (var entry in Entries)
            {
                var filePath = Path.Combine(fullDirectoryPath, $"{entry.FileName}.{MotionExtension}");
                File.WriteAllBytes(filePath, entry.FileData);
                orderList.Add($"{entry.FileName}.{MotionExtension}");
            }
            File.AppendAllLines(fileOrderPath, orderList);
        }

        /// <summary>
        /// Imports a <see cref="MotionPackage"/> from a directory.
        /// </summary>
        /// <param name="directoryPath">The directory to import from.</param>
        public static MotionPackage FromDirectory(string directoryPath)
        {
            var fullDirectoryPath   = Path.GetFullPath(directoryPath);
            var propertiesPath      = Path.Combine(fullDirectoryPath, PropertiesFileName);
            var fileOrderPath = Path.Combine(fullDirectoryPath, FileOrderFileName);

            if (!File.Exists(propertiesPath))
                throw new FileNotFoundException($"{propertiesPath} does not exist.");

            if (!File.Exists(fileOrderPath))
                throw new FileNotFoundException($"{fileOrderPath} does not exist.");

            var properties = MotionPackageAnimationProperties.FromJson(propertiesPath);
            var fileOrder = File.ReadAllLines(fileOrderPath);

            // Should be order independent if mutating MTP sizes, but this would require hardcoded index modification for most used MTPs...
            // TODO? Add this if requested
            // var files      = Directory.GetFiles(fullDirectoryPath, $"*.{MotionExtension}");
            // TODO: FileNotFound check since we no longer confirm if file exists
            var animations = fileOrder.Select(x =>
            {
                var file = Path.Combine(fullDirectoryPath, x);
                var bytes = File.ReadAllBytes(file);
                var fileName = Path.GetFileNameWithoutExtension(file);
                
                return properties.Files.ContainsKey(fileName) ? new ManagedAnimationEntry(fileName, bytes, properties.Files[fileName]) 
                                                              : new ManagedAnimationEntry(fileName, bytes, null);
            });

            return new MotionPackage(animations.ToArray(), properties.Platform);
        }

        /// <summary>
        /// Detects the platform from the first u16 of the header, which is always 1.
        /// </summary>
        public static MtpPlatform DetectPlatform(ReadOnlySpan<byte> data)
        {
            if (data[0] == 0x00 && data[1] == 0x01) return MtpPlatform.GameCube;
            if (data[0] == 0x01 && data[1] == 0x00) return MtpPlatform.Xbox;
            throw new InvalidDataException("Not an MTP file.");
        }

        /// <summary>
        /// Converts a managed array into a <see cref="MotionPackage"/>
        /// </summary>
        /// <param name="data">An array containing the entire MTP file.</param>
        public static MotionPackage FromMtp(byte[] data) => FromMtp(new ReadOnlySpan<byte>(data));

        /// <summary>
        /// Converts a native array into a <see cref="MotionPackage"/>
        /// </summary>
        /// <param name="data">An array containing the entire MTP file.</param>
        /// <param name="sizeOfData">Size of the provided array.</param>
        public static MotionPackage FromMtp(byte* data, int sizeOfData) => FromMtp(new ReadOnlySpan<byte>(data, sizeOfData));

        public static MotionPackage FromMtp(ReadOnlySpan<byte> data)
        {
            var platform = DetectPlatform(data);
            bool bigEndian = platform.IsBigEndian();
            var header = MotionPackageHeader.Read(data, bigEndian);

            var entries = new ManagedAnimationEntry[header.NumberOfFiles];
            for (int x = 0; x < entries.Length; x++)
            {
                var animationEntry = AnimationEntry.Read(data, header.EntryOffset + x * AnimationEntry.Size, bigEndian);
                entries[x] = ManagedAnimationEntry.FromAnimationEntry(data, animationEntry, platform);
            }

            return new MotionPackage(entries, platform);
        }

        /// <summary>
        /// Converts a <see cref="MotionPackage"/> into a native .MTP file.
        /// </summary>
        public byte[] ToMtp() => ToMtp(Platform);

        /// <summary>
        /// Converts a <see cref="MotionPackage"/> into a native .MTP file for the given platform.
        /// </summary>
        public byte[] ToMtp(MtpPlatform platform)
        {
            bool bigEndian = platform.IsBigEndian();
            var bytes = new List<byte>(1000000);

            // Write header
            var headerBytes = new byte[MotionPackageHeader.Size];
            MotionPackageHeader.FromPackage(this, platform).Write(headerBytes, bigEndian);
            bytes.AddRange(headerBytes);

            // Write entries
            var dummyAnimationEntryBytes = new byte[AnimationEntry.Size];
            int[] entryOffsets = Entries.Select(x => AddRange(bytes, dummyAnimationEntryBytes)).ToArray();

            // Write file names.
            int[] fileNameOffsets = Entries.Select(x =>
            {
                int firstRef = AddRange(bytes, String.GetNullTerminatedBytes(String.Win1252Encoder, x.FileName));
                // Must pad to next group of 4-bytes, otherwise game will fail to parse
                while (bytes.Count % 4 > 0)
                {
                    bytes.Add(0x00);
                }
                return firstRef;
            }).ToArray();

            // Write file data.
            int[] fileDataOffsets = Entries.Select(x => AddRange(bytes, x.FileData)).ToArray();

            // Write extra properties.
            int[] filePropertyOffsets = new int[Entries.Length];
            for (int x = 0; x < Entries.Length; x++)
            {
                var tuples = Entries[x].Tuples;
                filePropertyOffsets[x] = tuples != null && tuples.Length > 0
                    ? AddRange(bytes, PropertyTupleCodec.Write(tuples, bigEndian))
                    : 0;
            }

            // Fix Offsets
            var byteArray = bytes.ToArray();
            for (int x = 0; x < Entries.Length; x++)
            {
                var entry = new AnimationEntry
                {
                    FileNamePtr      = fileNameOffsets[x],
                    FileDataPtr      = fileDataOffsets[x],
                    PropertyTuplePtr = filePropertyOffsets[x]
                };
                entry.Write(byteArray, entryOffsets[x], bigEndian);
            }

            return byteArray;
        }

        /// <summary>
        /// Adds a set of items onto the list and returns the offset of the first added item.
        /// </summary>
        private int AddRange<TItem>(List<TItem> list, IEnumerable<TItem> item)
        {
            var position = list.Count;
            list.AddRange(item);
            return position;
        }

        /* Implemented by R# */
        protected bool Equals(MotionPackage other) => Platform == other.Platform && Entries.SequenceEqual(other.Entries);

        public override bool Equals(object obj)
        {
            if (ReferenceEquals(null, obj)) return false;
            if (ReferenceEquals(this, obj)) return true;
            if (obj.GetType() != this.GetType()) return false;
            return Equals((MotionPackage)obj);
        }

        public override int GetHashCode()
        {
            return (Entries != null ? Entries.GetHashCode() : 0);
        }
    }
}
