using System;
using System.Collections.Generic;
using MTPLib.Structs;
using MTPLib.Util;

namespace MTPLib
{
    internal static class PropertyTupleCodec
    {
        private static int ValueCount(PropertyTuple header)
        {
            int size = (ushort)header.B;
            return size >= 4 && size % 4 == 0 ? (size - 4) / 4 : 0;
        }

        public static PropertyTuple[] Read(ReadOnlySpan<byte> file, int offset, bool bigEndian)
        {
            var tuples = new List<PropertyTuple>(32);
            while (true)
            {
                var header = new PropertyTuple((short)EndianIO.ReadU16(file, offset, bigEndian), (short)EndianIO.ReadU16(file, offset + 2, bigEndian));
                tuples.Add(header);
                offset += 4;

                if (header.Equals(PropertyTuple.Terminator))
                    return tuples.ToArray();

                for (int x = 0; x < ValueCount(header); x++, offset += 4)
                {
                    int value = EndianIO.ReadI32(file, offset, bigEndian);
                    tuples.Add(new PropertyTuple((short)(value >> 16), (short)value));
                }
            }
        }

        public static byte[] Write(PropertyTuple[] tuples, bool bigEndian)
        {
            var buffer = new byte[tuples.Length * 4];
            int index = 0;
            while (index < tuples.Length)
            {
                var header = tuples[index];
                EndianIO.WriteU16(buffer, index * 4, (ushort)header.A, bigEndian);
                EndianIO.WriteU16(buffer, index * 4 + 2, (ushort)header.B, bigEndian);
                index++;

                if (header.Equals(PropertyTuple.Terminator))
                    continue;

                for (int x = 0; x < ValueCount(header) && index < tuples.Length; x++, index++)
                {
                    var value = tuples[index];
                    EndianIO.WriteI32(buffer, index * 4, (value.A << 16) | (ushort)value.B, bigEndian);
                }
            }

            return buffer;
        }
    }
}
