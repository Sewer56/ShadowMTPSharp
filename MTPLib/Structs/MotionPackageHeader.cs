using System;
using MTPLib.Util;
using Reloaded.Memory.Interfaces;
using Reloaded.Memory.Utilities;

namespace MTPLib.Structs
{
    public struct MotionPackageHeader : ICanReverseEndian
    {
        public const int Size = 0x14;

        /// <summary>
        /// Always 1
        /// </summary>
        public short Enabler;

        /// <summary>
        /// Number of file entries.
        /// </summary>
        public short NumberOfFiles;

        /// <summary>
        /// 1 on GameCube, 0 on Xbox.
        /// </summary>
        public short IsBigEndian;

        private short _pad1;
        private int _unknown1;
        private int _unknown2;

        /// <summary>
        /// Offset of the first file entry.
        /// </summary>
        public int EntryOffset;

        /// <summary>
        /// Retrieves a <see cref="MotionPackageHeader"/> from a <see cref="MotionPackage"/>.
        /// </summary>
        public static MotionPackageHeader FromPackage(MotionPackage package) => FromPackage(package, package.Platform);

        public static MotionPackageHeader FromPackage(MotionPackage package, MtpPlatform platform)
        {
            var header = new MotionPackageHeader();
            header.Enabler = 1;
            header.IsBigEndian = (short)(platform.IsBigEndian() ? 1 : 0);
            header.NumberOfFiles = checked((short)package.Entries.Length);
            header.EntryOffset = Size;
            return header;
        }

        public static MotionPackageHeader Read(ReadOnlySpan<byte> data, bool bigEndian) => new MotionPackageHeader
        {
            Enabler       = (short)EndianIO.ReadU16(data, 0x00, bigEndian),
            NumberOfFiles = (short)EndianIO.ReadU16(data, 0x02, bigEndian),
            IsBigEndian   = (short)EndianIO.ReadU16(data, 0x04, bigEndian),
            _pad1         = (short)EndianIO.ReadU16(data, 0x06, bigEndian),
            _unknown1     = EndianIO.ReadI32(data, 0x08, bigEndian),
            _unknown2     = EndianIO.ReadI32(data, 0x0C, bigEndian),
            EntryOffset   = EndianIO.ReadI32(data, 0x10, bigEndian)
        };

        public void Write(Span<byte> data, bool bigEndian)
        {
            EndianIO.WriteU16(data, 0x00, (ushort)Enabler, bigEndian);
            EndianIO.WriteU16(data, 0x02, (ushort)NumberOfFiles, bigEndian);
            EndianIO.WriteU16(data, 0x04, (ushort)IsBigEndian, bigEndian);
            EndianIO.WriteU16(data, 0x06, (ushort)_pad1, bigEndian);
            EndianIO.WriteI32(data, 0x08, _unknown1, bigEndian);
            EndianIO.WriteI32(data, 0x0C, _unknown2, bigEndian);
            EndianIO.WriteI32(data, 0x10, EntryOffset, bigEndian);
        }

        public void ReverseEndian()
        {
            Enabler = Endian.Reverse(Enabler);
            NumberOfFiles = Endian.Reverse(NumberOfFiles);
            IsBigEndian = Endian.Reverse(IsBigEndian);
            _pad1 = Endian.Reverse(_pad1);
            _unknown1 = Endian.Reverse(_unknown1);
            _unknown2 = Endian.Reverse(_unknown2);
            EntryOffset = Endian.Reverse(EntryOffset);
        }
    }
}