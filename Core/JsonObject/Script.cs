namespace RHCreate.Core.JsonObject;

/// <summary>
/// 脚本类，用于定义植物的行为脚本
/// </summary>
public class Script
{
    /// <summary>
    /// 脚本的起始ID，标识脚本的入口点
    /// </summary>
    public string? StartId;
    
    /// <summary>
    /// 脚本包含的组件列表，每个组件代表一个可执行的操作
    /// </summary>
    public List<Component>? Components;

    /// <summary>
    /// 脚本组件类，代表脚本中的一个可执行单元
    /// </summary>
    public class Component
    {
        /// <summary>
        /// 函数ID，用于标识要执行的函数
        /// </summary>
        public string? FunctionId;
        
        /// <summary>
        /// 参数列表，传递给函数的参数集合
        /// </summary>
        public List<Parameter>? Parameters;
    }
}