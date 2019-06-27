using System;
using System.IO;

namespace Plazma.Persistence.Binary
{
    public class BinaryPersistableReader : BinaryReader, IPersistableReader
    {
        public BinaryPersistableReader(string filename) : base(File.OpenRead(filename))
        { }

        public BinaryPersistableReader(Stream input) : base(input)
        { }

        public uint ReadUInt() => ReadUInt32();

        public int ReadInt() => ReadInt32();

        public float ReadFloat() => ReadSingle();

        public bool ReadBool() => ReadBoolean();

        public DateTime ReadDateTime()
        {
            string str = ReadString();
            DateTime dt = DateTime.Parse(str,null, System.Globalization.DateTimeStyles.RoundtripKind);
            return dt;
        }


    }
}