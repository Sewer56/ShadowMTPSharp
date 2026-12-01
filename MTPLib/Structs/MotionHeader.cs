using System;
using MTPLib.Util;
using Reloaded.Memory.Interfaces;
using Reloaded.Memory.Utilities;

namespace MTPLib.Structs
{
    /// <summary>
    /// The header of a .MTN file.
    /// This is the reduced header, not the full one.
    /// </summary>
    public struct MotionHeader : ICanReverseEndian
    {
        private byte    _unknown0;
        public  byte    IsBigEndian;
        private short   _unknown1;
        private int     _unknown2;
        public  int     FileSize;

        /// <summary>
        /// Obtains a pointer to the header, reversing the endian if necessary.
        /// </summary>
        public static unsafe MotionHeader FromPointer(void* pointer)
        {
            var header = *(MotionHeader*) pointer;
            if (header.IsBigEndian == 1)
                header.ReverseEndian();

            return header;
        }

        public static MotionHeader FromSpan(ReadOnlySpan<byte> data)
        {
            bool bigEndian = data[1] == 1;
            return new MotionHeader
            {
                _unknown0   = data[0],
                IsBigEndian = data[1],
                _unknown1   = (short)EndianIO.ReadU16(data, 0x02, bigEndian),
                _unknown2   = EndianIO.ReadI32(data, 0x04, bigEndian),
                FileSize    = EndianIO.ReadI32(data, 0x08, bigEndian)
            };
        }

        public void ReverseEndian()
        {
            _unknown2 = Endian.Reverse(_unknown2);
            FileSize = Endian.Reverse(FileSize);
        }
    }
}