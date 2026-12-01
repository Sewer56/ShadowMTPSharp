using System;
using MTPLib.Util;
using Reloaded.Memory.Interfaces;
using Reloaded.Memory.Utilities;

namespace MTPLib.Structs
{
    /// <summary>
    /// An individual file entry in the <see cref="MotionPackage"/> archive.
    /// </summary>
    public unsafe struct AnimationEntry : ICanReverseEndian
    {
        public const int Size = 0x0C;

        public int FileNamePtr;
        public int FileDataPtr;

        /// <summary>
        /// Contains unknown properties. Not all animations have these.
        /// </summary>
        public int PropertyTuplePtr;

        /// <summary>
        /// True if the animation has additional properties, else false.
        /// </summary>
        public bool HasProperties => PropertyTuplePtr != 0;

        public static AnimationEntry Read(ReadOnlySpan<byte> data, int offset, bool bigEndian) => new AnimationEntry
        {
            FileNamePtr      = EndianIO.ReadI32(data, offset + 0, bigEndian),
            FileDataPtr      = EndianIO.ReadI32(data, offset + 4, bigEndian),
            PropertyTuplePtr = EndianIO.ReadI32(data, offset + 8, bigEndian)
        };

        public void Write(Span<byte> data, int offset, bool bigEndian)
        {
            EndianIO.WriteI32(data, offset + 0, FileNamePtr, bigEndian);
            EndianIO.WriteI32(data, offset + 4, FileDataPtr, bigEndian);
            EndianIO.WriteI32(data, offset + 8, PropertyTuplePtr, bigEndian);
        }

        public void ReverseEndian()
        {
            FileNamePtr = Endian.Reverse(FileNamePtr);
            FileDataPtr = Endian.Reverse(FileDataPtr);
            PropertyTuplePtr = Endian.Reverse(PropertyTuplePtr);
        }
    }
}