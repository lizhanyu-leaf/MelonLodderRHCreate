namespace RHCreate.Core.JsonObject;

/// <summary>
/// 参数类，用于定义传递给函数的参数
/// </summary>
public class Parameter
{
    /// <summary>
    /// 参数类型，如"int"、"float"、"string"、"bool"、"Script"等
    /// </summary>
    public string Type = "int";
    
    /// <summary>
    /// 参数值，可以是基本类型值或复杂对象
    /// </summary>
    public object? Value = 0;
}