namespace BabyQueen.CAL
{
    /// <summary>
    /// Standardized WebSocket Request structure.
    /// { "cmd": "method_name", "argsv": [1, "two", true] }
    /// </summary>
    public class WsRequest
    {
        public string Cmd { get; set; } = string.Empty;
        public object[] Argsv { get; set; } = System.Array.Empty<object>();
    }

    /// <summary>
    /// Standardized WebSocket Response structure.
    /// { "status": 200, "data": ..., "msg": "..." }
    /// </summary>
    public class WsResponse
    {
        public int Status { get; set; }
        public object? Data { get; set; }
        public string Msg { get; set; } = string.Empty;

        public static WsResponse Success(object? data = null, string msg = "Success") 
            => new WsResponse { Status = 200, Data = data, Msg = msg };

        public static WsResponse Error(int status, string msg) 
            => new WsResponse { Status = status, Msg = msg };
    }
}
