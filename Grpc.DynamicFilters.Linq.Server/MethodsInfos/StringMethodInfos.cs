using System.Reflection;

namespace Grpc.DynamicFilters.Linq.Server.MethodsInfos
{
    static class StringMethodInfos
    {
        public static MethodInfo StringToLower { get; } = typeof(string).GetMethod(nameof(string.ToLower), Type.EmptyTypes)!;
        public static MethodInfo StringToUpper { get; } = typeof(string).GetMethod(nameof(string.ToUpper), Type.EmptyTypes)!;
        public static MethodInfo StringContains { get; } = typeof(string).GetMethod(nameof(string.Contains), [typeof(string)])!;
        public static MethodInfo StringStartsWith { get; } = typeof(string).GetMethod(nameof(string.StartsWith), [typeof(string)])!;
        public static MethodInfo StringEndsWith { get; } = typeof(string).GetMethod(nameof(string.EndsWith), [typeof(string)])!;
        public static MethodInfo StringIsNullOrEmpty { get; } = typeof(string).GetMethod(nameof(string.IsNullOrEmpty), [typeof(string)])!;
    }
}
