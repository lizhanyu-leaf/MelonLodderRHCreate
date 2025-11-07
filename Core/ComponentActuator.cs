using RHCreate.Core.JsonObject;
using UnityEngine;

namespace RHCreate.Core;

public static class ComponentActuator
{
    private static readonly Dictionary<string, Action<List<object>>> Functions = new();
    private static readonly Dictionary<string, Func<List<object>, object>> FunctionsWithReturn = new();
    private static readonly Dictionary<string, Action<List<object>, PlantActuator>> FunctionsContext = new();
    private static readonly Dictionary<string, Func<List<object>, PlantActuator, object>> FunctionsWithReturnContext = new();

    public static void RegisterFunction(string functionId, Action<List<object>> function)
    {
        Functions[functionId] = function;
    }
    
    public static void RegisterFunctionWithReturn(string functionId, Func<List<object>, object> function)
    {
        FunctionsWithReturn[functionId] = function;
    }
    
    public static void RegisterFunctionWithContext(string functionId, Action<List<object>, PlantActuator> function)
    {
        FunctionsContext[functionId] = function;
    }
    
    public static void RegisterFunctionWithReturnAndContext(string functionId, Func<List<object>, PlantActuator, object> function)
    {
        FunctionsWithReturnContext[functionId] = function;
    }
    
    public static void Execute(List<Script.Component> components, PlantActuator context = null)
    { 
        foreach (var component in components)
        {
            ExecuteComponent(component, context);
        }
    }
    
    private static void ExecuteComponent(Script.Component component, PlantActuator context)
    {
        if (component.FunctionId == null) return;
        
        // 尝试查找需要上下文的函数
        if (context != null && FunctionsContext.TryGetValue(component.FunctionId, out var contextFunction))
        {
            if (component.Parameters != null)
            {
                List<object> parameters = new();
                foreach (var parameter in component.Parameters)
                {
                    parameters.Add(ProcessParameter(parameter, context));
                }
                contextFunction(parameters, context);
                return;
            }
        }
        
        // 否则尝试查找普通函数
        if (Functions.TryGetValue(component.FunctionId, out var function))
        {
            if (component.Parameters != null)
            {
                List<object> parameters = new();
                foreach (var parameter in component.Parameters)
                {
                    parameters.Add(ProcessParameter(parameter, context));
                }
                function(parameters);
                return;
            }
        }
    }
    
    private static object ProcessParameter(Parameter parameter, PlantActuator context)
    {
        if (parameter.Type == "Script")
        {
            // 如果参数类型是Script，则递归执行对应的带返回值的函数
            var scriptComponent = parameter.Value as Script.Component;
            if (scriptComponent != null && scriptComponent.FunctionId != null)
            {
                // 首先尝试查找需要上下文的带返回值的函数
                if (context != null && FunctionsWithReturnContext.TryGetValue(scriptComponent.FunctionId, out var returnFunctionWithContext))
                {
                    // 处理脚本组件的参数（递归处理）
                    List<object> scriptParams = new();
                    if (scriptComponent.Parameters != null)
                    {
                        foreach (var scriptParam in scriptComponent.Parameters)
                        {
                            scriptParams.Add(ProcessParameter(scriptParam, context));
                        }
                    }
                    
                    // 执行函数并获取返回值
                    return returnFunctionWithContext(scriptParams, context);
                }
                
                // 否则尝试查找普通的带返回值的函数
                if (FunctionsWithReturn.TryGetValue(scriptComponent.FunctionId, out var returnFunction))
                {
                    // 处理脚本组件的参数（递归处理）
                    List<object> scriptParams = new();
                    if (scriptComponent.Parameters != null)
                    {
                        foreach (var scriptParam in scriptComponent.Parameters)
                        {
                            scriptParams.Add(ProcessParameter(scriptParam, context));
                        }
                    }
                    
                    // 执行函数并获取返回值
                    return returnFunction(scriptParams);
                }
            }
            return null; // 如果没有找到对应的函数，返回null
        }
        else
        {
            return ParseParameter(parameter);
        }
    }
    
    public static object ParseParameter(Parameter parameter)
    {
        // 根据参数类型解析参数值
        switch (parameter.Type)
        {
            case "int":
                return Convert.ToInt32(parameter.Value);
            case "float":
                return Convert.ToSingle(parameter.Value);
            case "string":
                return parameter.Value.ToString() ?? "";
            case "bool":
                return Convert.ToBoolean(parameter.Value);
            default:
                return parameter.Value;
        }
    }
}