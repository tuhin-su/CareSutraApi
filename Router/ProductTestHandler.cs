using BabyQueen.Infrastructure;
using Microsoft.AspNetCore.Http;

namespace BabyQueen.Router
{
    [Path("/test")]
    public class ProductTestHandler : RestHandler
    {
        // Test 1: Route Parameter and Query Parameter
        // GET /test/hello/John?age=30
        [Get("hello/{name}")]
        public object TestParams(string name, int age)
        {
            return new { 
                Message = $"Hello {name}!", 
                Age = age, 
                Source = "Route + Query" 
            };
        }

        // Test 2: JSON Body Parameter
        // POST /test/save
        [Post("save")]
        public object TestBody(TestData data)
        {
            return new { 
                Received = data, 
                Status = "Success",
                Timestamp = DateTime.UtcNow 
            };
        }

        // Test 3: Exception Handling
        // GET /test/error
        [Get("error")]
        public void TestError()
        {
            throw new Exception("This is a deliberate production test error!");
        }
    }

    public class TestData
    {
        public string Title { get; set; } = string.Empty;
        public List<string> Tags { get; set; } = new();
    }
}
