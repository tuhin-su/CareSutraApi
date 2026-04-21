using System;

namespace BabyQueen.Infrastructure
{
    [AttributeUsage(AttributeTargets.Class, Inherited = false)]
    public class PathAttribute : Attribute
    {
        public string Template { get; }
        public PathAttribute(string template) => Template = template;
    }

    [AttributeUsage(AttributeTargets.Method)]
    public abstract class HttpVerbAttribute : Attribute
    {
        public string Template { get; }
        public abstract string Verb { get; }
        protected HttpVerbAttribute(string template) => Template = template;
    }

    public class GetAttribute : HttpVerbAttribute
    {
        public override string Verb => "GET";
        public GetAttribute(string template = "") : base(template) { }
    }

    public class PostAttribute : HttpVerbAttribute
    {
        public override string Verb => "POST";
        public PostAttribute(string template = "") : base(template) { }
    }

    public class PutAttribute : HttpVerbAttribute
    {
        public override string Verb => "PUT";
        public PutAttribute(string template = "") : base(template) { }
    }

    public class DeleteAttribute : HttpVerbAttribute
    {
        public override string Verb => "DELETE";
        public DeleteAttribute(string template = "") : base(template) { }
    }

    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true)]
    public class AuthorizeHandlerAttribute : Attribute
    {
        public string Policy { get; }
        public AuthorizeHandlerAttribute(string policy = "") => Policy = policy;
    }

    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true)]
    public class UseMiddlewareAttribute : Attribute
    {
        public Type MiddlewareType { get; }
        public UseMiddlewareAttribute(Type middlewareType)
        {
            MiddlewareType = middlewareType;
        }
    [AttributeUsage(AttributeTargets.Method, AllowMultiple = false)]
    public class RequiredPermissionAttribute : Attribute
    {
        public string Module { get; }
        public string Action { get; }
        public RequiredPermissionAttribute(string module, string action)
        {
            Module = module;
            Action = action;
        }
    }
}
