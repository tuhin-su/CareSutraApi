using System.Buffers;
using System.Diagnostics.CodeAnalysis;
using Microsoft.AspNetCore.Connections;
using Microsoft.AspNetCore.SignalR;
using Microsoft.AspNetCore.SignalR.Protocol;
using ProtoBuf;

namespace BabyQueen.Infrastructure
{
    public class ProtobufHubProtocol : IHubProtocol
    {
        private static readonly string ProtocolName = "protobuf";
        private static readonly int ProtocolVersionValue = 1;

        public string Name => ProtocolName;

        public int Version => ProtocolVersionValue;

        public TransferFormat TransferFormat => TransferFormat.Binary;

        public bool IsVersionSupported(int version) => version == Version;

        public bool TryParseMessage(ref ReadOnlySequence<byte> input, IInvocationBinder binder, [NotNullWhen(true)] out HubMessage? message)
        {
            // Simple implementation: The entire sequence is a single message
            if (input.IsEmpty)
            {
                message = null;
                return false;
            }

            try
            {
                var array = input.ToArray();
                using (var ms = new MemoryStream(array))
                {
                    // We need a wrapper to handle different message types
                    var wrapper = Serializer.Deserialize<HubMessageWrapper>(ms);
                    message = wrapper.ToHubMessage(binder);
                    input = input.Slice(input.End); // Consume all
                    return message != null;
                }
            }
            catch
            {
                message = null;
                return false;
            }
        }

        public void WriteMessage(HubMessage message, IBufferWriter<byte> output)
        {
            var wrapper = HubMessageWrapper.FromHubMessage(message);
            if (wrapper != null)
            {
                using (var ms = new MemoryStream())
                {
                    Serializer.Serialize(ms, wrapper);
                    var bytes = ms.ToArray();
                    output.Write(bytes);
                }
            }
        }

        public ReadOnlyMemory<byte> GetMessageBytes(HubMessage message)
        {
            var wrapper = HubMessageWrapper.FromHubMessage(message);
            if (wrapper == null) return ReadOnlyMemory<byte>.Empty;

            using (var ms = new MemoryStream())
            {
                Serializer.Serialize(ms, wrapper);
                return ms.ToArray();
            }
        }
    }

    [ProtoContract]
    public class HubMessageWrapper
    {
        [ProtoMember(1)] public int MessageType { get; set; }
        [ProtoMember(2)] public string? InvocationId { get; set; }
        [ProtoMember(3)] public string? Target { get; set; }
        [ProtoMember(4, DynamicType = true)] public object[]? Arguments { get; set; }
        [ProtoMember(5, DynamicType = true)] public object? Result { get; set; }
        [ProtoMember(6)] public string? Error { get; set; }

        public static HubMessageWrapper? FromHubMessage(HubMessage message)
        {
            switch (message)
            {
                case InvocationMessage invocation:
                    return new HubMessageWrapper
                    {
                        MessageType = 1,
                        InvocationId = invocation.InvocationId,
                        Target = invocation.Target,
                        Arguments = invocation.Arguments
                    };
                case CompletionMessage completion:
                    return new HubMessageWrapper
                    {
                        MessageType = 3,
                        InvocationId = completion.InvocationId,
                        Result = completion.Result,
                        Error = completion.Error
                    };
                case PingMessage _:
                    return new HubMessageWrapper { MessageType = 6 };
                default:
                    return null;
            }
        }

        public HubMessage? ToHubMessage(IInvocationBinder binder)
        {
            switch (MessageType)
            {
                case 1:
                    // For simplicity, we assume binder can provide types for Argsv
                    // In a real implementation, we'd need to handle this more robustly
                    return new InvocationMessage(InvocationId, Target!, Arguments ?? Array.Empty<object>());
                case 3:
                    return new CompletionMessage(InvocationId, Error, Result, hasResult: Result != null);

                case 6:
                    return PingMessage.Instance;
                default:
                    return null;
            }
        }
    }
}
