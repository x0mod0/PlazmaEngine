using System;
using System.IO;

namespace Plazma.Persistence.Binary
{
    public class BinaryPersistableWriter : BinaryWriter, IPersistableWriter
    {
        public BinaryPersistableWriter(string filename) : base(File.OpenWrite(filename))
        { }

        public BinaryPersistableWriter(Stream stream) : base(stream)
        { }

        public void Write(IPersistable value) => value.Persist(this);

        public void Write(DateTime value)
        {
            string towrite = value.ToString("o");
            Write(towrite);
        }
    }
}