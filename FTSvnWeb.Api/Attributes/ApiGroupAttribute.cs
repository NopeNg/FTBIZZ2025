namespace FTSvnWeb.Api.Attributes
{
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true)]
    public class ApiGroupAttribute : Attribute
    {
        public string GroupName { get; }
        public ApiGroupAttribute(string groupName)
        {
            GroupName = groupName;
        }
    }
}
