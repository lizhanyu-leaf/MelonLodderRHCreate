using System.Reflection;
using CustomizeLib.MelonLoader;
using Il2Cpp;
using Il2CppInterop.Runtime;
using MelonLoader;
using MelonLoader.Utils;
using Newtonsoft.Json;
using RHCreate.Core;
using RHCreate.Core.JsonObject;
using UnityEngine;

[assembly: MelonInfo(typeof(RHCreate.Initializer), "RHCreate", "0.0.7", "Leaf")]
[assembly: MelonGame("LanPiaoPiao", "PlantsVsZombiesRH")]

namespace RHCreate;

/// <summary>
/// RHCreate模组的初始化类，负责加载和注册自定义植物
/// </summary>
public class Initializer : MelonMod
{
    /// <summary>
    /// 模组基础目录路径
    /// </summary>
    private static string? _baseDirectory;
    
    /// <summary>
    /// 脚本目录路径，存放自定义植物的JSON配置文件
    /// </summary>
    private static string? _scriptsDirectory;
    
    /// <summary>
    /// 资源目录路径，存放自定义植物的AssetBundle文件
    /// </summary>
    private static string? _resourcesDirectory;

    /// <summary>
    /// 注册所有可用的函数，供脚本系统调用
    /// </summary>
    private void RegisterAllFunctions()
    {
        // 注册日志输出函数
        ComponentActuator.RegisterFunction("Log", list =>
        {
            if (list[0] is not string) return;
            MelonLogger.Msg(list[0]);
        });
    }
    
    /// <summary>
    /// 模组初始化时调用，进行基本设置和加载自定义植物
    /// </summary>
    public override void OnInitializeMelon()
    {
        base.OnInitializeMelon();
        
        // 设置控制台输出编码为UTF-8
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        // 初始化目录路径
        _baseDirectory = MelonEnvironment.MelonBaseDirectory + "\\RHCreate";
        _scriptsDirectory = _baseDirectory + "\\Scripts";
        _resourcesDirectory = _scriptsDirectory + "\\Resources";
        
        // 输出日志信息
        MelonLogger.Msg("RHCreate loaded!");
        MelonLogger.Msg("Base directory: " + _baseDirectory);
        
        // 注册可用函数
        RegisterAllFunctions();
        
        // 检查并创建必要的文件夹
        CheckFile();
        
        // 解析并加载脚本
        ParseScripts();
    }

    /// <summary>
    /// 检查并创建必要的文件夹结构
    /// </summary>
    private static void CheckFile()
    {
        // 确保必要的目录变量已初始化
        if (_baseDirectory == null) return;
        if (_scriptsDirectory == null) return;
        if (_resourcesDirectory == null) return;
        
        // 检测是否有 Base 文件夹，没有则创建
        if (!Directory.Exists(_baseDirectory))
        {
            // 创建基础目录
            Directory.CreateDirectory(_baseDirectory);
            MelonLogger.Msg("Base directory created!");
        }
        else
        {
            MelonLogger.Msg("Base directory already exists!");
        }
        
        // 检测是否有 Scripts 文件夹，没有则创建
        if (!Directory.Exists(_scriptsDirectory))
        {
            // 创建脚本目录
            Directory.CreateDirectory(_scriptsDirectory);
            MelonLogger.Msg("Scripts directory created!");
        }
        else
        {
            MelonLogger.Msg("Scripts directory already exists!");
        }
        
        // 检查是否有Resources文件夹，没有则创建
        if (!Directory.Exists(_resourcesDirectory))
        {
            // 创建资源目录
            Directory.CreateDirectory(_resourcesDirectory);
            MelonLogger.Msg("Resources directory created!");
        }
        else
        {
            MelonLogger.Msg("Resources directory already exists!");
        }
    }

    /// <summary>
    /// 解析脚本目录中的所有JSON文件并加载自定义植物
    /// </summary>
    private static void ParseScripts()
    {
        // 确保脚本目录已初始化
        if (_scriptsDirectory == null) return;
        
        // 遍历脚本目录中的所有文件
        foreach ( var file in Directory.GetFiles(_scriptsDirectory) )
        {
            // 只处理JSON文件
            if (!file.EndsWith(".json")) continue;
            
            // 读取并反序列化JSON文件
            var json = File.ReadAllText(file);
            var obj = JsonConvert.DeserializeObject<CustomPlantObject>(json);
            MelonLogger.Msg("Loaded Plant: " + obj?.PlantName);
            
            // 如果成功解析则注册植物
            if (obj != null) RegisterPlantFromCustomPlantObject(obj);
        }
    }

    /// <summary>
    /// 根据自定义植物对象注册植物到游戏中
    /// </summary>
    /// <param name="customPlant">自定义植物对象</param>
    private static void RegisterPlantFromCustomPlantObject(CustomPlantObject customPlant)
    {
        // 获取植物基类名称
        var typeName = customPlant.Base;
        try
        {
            // 从所有已加载程序集中查找类型
            var plantType =
                // 首先尝试通过Type.GetType获取类型
                Type.GetType(typeName) ?? 
                            // 如果失败，则从所有已加载的程序集中查找
                            AppDomain.CurrentDomain.GetAssemblies()
                                .SelectMany(a => a.GetTypes())
                                .FirstOrDefault(t => t.FullName == typeName || t.Name == typeName);
        
            // 如果未找到类型则记录日志并返回
            if (plantType == null)
            {
                MelonLogger.Msg($"未找到类型: {typeName}");
                return;
            }
            
            // 检查类型是否为Plant的派生类
            if (!plantType.IsSubclassOf(typeof(Plant)))
            {
                MelonLogger.Msg($"类型 {plantType.Name} 不是Plant的派生类");
                return;
            }
            
            // 执行泛型方法注册植物
            RegisterPlantByType(plantType, customPlant);
        }
        catch (Exception ex)
        {
            MelonLogger.Msg($"处理类型 {typeName} 时出错: {ex.Message}");
        }
    }
    
    /// <summary>
    /// 通过反射调用CustomCore的泛型方法注册植物
    /// </summary>
    /// <param name="plantType">植物类型</param>
    /// <param name="customPlant">自定义植物对象</param>
    private static void RegisterPlantByType(Type plantType, CustomPlantObject customPlant)
    {
        try
        {
            // 获取CustomCore中的RegisterCustomPlant泛型方法
            var registerMethod = typeof(CustomCore).GetMethods().First(m => m is { Name: "RegisterCustomPlant", IsGenericMethodDefinition: true } && m.GetParameters().Length == 10 && m.GetGenericArguments().Length == 1);
            
            // 创建具体的泛型方法
            var genericMethod = registerMethod.MakeGenericMethod(plantType);
        
            // 准备参数
            var parameters = PreparePlantParameters(customPlant);
        
            // 执行注册方法
            genericMethod.Invoke(null, parameters);

            // 如果有图鉴信息则添加到游戏中
            if (customPlant is { Almanac: not null, PlantName: not null }) {
                CustomCore.AddPlantAlmanacStrings(
                    customPlant.PlantId,
                    customPlant.PlantName,
                    customPlant.Almanac
                );
            }
        
            MelonLogger.Msg($"成功注册植物: {customPlant.PlantName}");
        }
        catch (Exception ex)
        {
            MelonLogger.Msg($"注册植物 {customPlant.PlantName} 时出错: {ex}");
        }
    }
    
    /// <summary>
    /// 根据自定义植物对象准备注册植物所需的参数
    /// </summary>
    /// <param name="customPlant">自定义植物对象</param>
    /// <returns>包含所有注册参数的数组</returns>
    private static object[] PreparePlantParameters(CustomPlantObject customPlant)
    {
        // 检查必要属性
        if (customPlant.Resource == null) throw new InvalidOperationException("Resource is null");
        if (customPlant.Resource.PrefabId == null) throw new InvalidOperationException("Resource.PrefabId is null");
        if (customPlant.Resource.Id == null) throw new InvalidOperationException("Resource.Id is null");
        if (customPlant.Resource.PreviewId == null) throw new InvalidOperationException("Resource.PreviewId is null");
        if (_resourcesDirectory == null) throw new InvalidOperationException("Resources directory is not initialized");
        
        // 构建AssetBundle文件路径
        var assetBundlePath = Path.Combine(_resourcesDirectory, customPlant.Resource.Id);
        MelonLogger.Msg($"Attempting to load AssetBundle from: {assetBundlePath}");
        
        // 检查AssetBundle文件是否存在
        if (!File.Exists(assetBundlePath))
        {
            var errorMessage = $"AssetBundle file not found: {assetBundlePath}\n" +
                              $"Current resources directory: {_resourcesDirectory}\n" +
                              $"Looking for file: {customPlant.Resource.Id}\n" +
                              $"Available files in resources directory:\n{string.Join("\n", Directory.GetFiles(_resourcesDirectory))}";
            throw new FileNotFoundException(errorMessage);
        }

        // 从文件系统加载AssetBundle
        var assetBundleData = File.ReadAllBytes(assetBundlePath);
        var ab = AssetBundle.LoadFromMemory(assetBundleData);
        
        // 检查AssetBundle是否成功加载
        if (ab == null)
        {
            throw new InvalidOperationException($"Failed to load AssetBundle from: {assetBundlePath}");
        }
        
        // 从AssetBundle中获取预制件
        var prefab = ab.GetAsset<GameObject>(customPlant.Resource.PrefabId);
        if (prefab == null)
        {
            throw new InvalidOperationException($"Prefab with ID '{customPlant.Resource.PrefabId}' not found in AssetBundle");
        }
        
        // 从AssetBundle中获取预览图
        var preview = ab.GetAsset<GameObject>(customPlant.Resource.PreviewId);
        if (preview == null)
        {
            throw new InvalidOperationException($"Preview with ID '{customPlant.Resource.PreviewId}' not found in AssetBundle");
        }

        // 使用非泛型方式添加组件以避免 Il2Cpp 问题
        var actuator = prefab.AddComponent<PlantActuator>();
        
        // 准备脚本组件
        Dictionary<string, List<Script.Component>> components = new();
        if (customPlant.Scripts != null)
            foreach (var script in customPlant.Scripts)
            {
                if (script is { Components: not null, StartId: not null })
                    components[script.StartId] = script.Components;
            }

        // 将脚本组件赋值给执行器
        if (actuator != null)
            actuator.Scripts = components;
        
        // 返回注册植物所需的参数数组
        return new object[]
        {
            customPlant.PlantId,                       // 植物ID
            prefab,                                    // 植物预制件
            preview,                                   // 预览图
            customPlant.PlantSettings.GetFusions(),    // 融合配方列表
            customPlant.PlantSettings.AttackInterval,  // 攻击间隔
            customPlant.PlantSettings.ProduceInterval, // 产生间隔
            customPlant.PlantSettings.AttackDamage,    // 攻击伤害
            customPlant.PlantSettings.MaxHealth,       // 最大生命值
            customPlant.PlantSettings.Cd,              // 冷却时间
            customPlant.PlantSettings.SunCost          // 阳光消耗
        };
    }
}