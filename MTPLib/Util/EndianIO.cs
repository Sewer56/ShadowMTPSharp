using System;
using System.Buffers.Binary;

namespace MTPLib.Util
{
    internal static class EndianIO
    {
        public static ushort ReadU16(ReadOnlySpan<byte> data, int offset, bool bigEndian)
            => bigEndian ? BinaryPrimitives.ReadUInt16BigEndian(data.Slice(offset)) : BinaryPrimitives.ReadUInt16LittleEndian(data.Slice(offset));

        public static int ReadI32(ReadOnlySpan<byte> data, int offset, bool bigEndian)
            => bigEndian ? BinaryPrimitives.ReadInt32BigEndian(data.Slice(offset)) : BinaryPrimitives.ReadInt32LittleEndian(data.Slice(offset));

        public static void WriteU16(Span<byte> data, int offset, ushort value, bool bigEndian)
        {
            if (bigEndian) BinaryPrimitives.WriteUInt16BigEndian(data.Slice(offset), value);
            else           BinaryPrimitives.WriteUInt16LittleEndian(data.Slice(offset), value);
        }

        public static void WriteI32(Span<byte> data, int offset, int value, bool bigEndian)
        {
            if (bigEndian) BinaryPrimitives.WriteInt32BigEndian(data.Slice(offset), value);
            else           BinaryPrimitives.WriteInt32LittleEndian(data.Slice(offset), value);
        }
    }
}
