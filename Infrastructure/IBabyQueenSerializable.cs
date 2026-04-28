namespace BabyQueen.Infrastructure
{
    /// <summary>
    /// Enables automatic binary serialization for DTOs.
    /// If a handler returns a type implementing this interface, 
    /// the framework can automatically switch to FlatBuffers or other binary formats 
    /// based on the 'Accept' header.
    /// </summary>
    public interface IBabyQueenSerializable
    {
        /// <summary>
        /// The MIME type this serialization represents (e.g. "application/x-flatbuffers").
        /// </summary>
        string ContentType { get; }

        /// <summary>
        /// Serializes the object into a byte array.
        /// </summary>
        byte[] Serialize();
    }
}
