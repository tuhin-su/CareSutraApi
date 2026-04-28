using System;

namespace BabyQueen.Infrastructure
{
    /// <summary>
    /// Base class for all DTOs that support FlatBuffer serialization.
    /// </summary>
    public abstract class BabyQueenSerializableBase : IBabyQueenSerializable
    {
        public string ContentType => "application/x-flatbuffers";

        public abstract byte[] Serialize();
    }
}
