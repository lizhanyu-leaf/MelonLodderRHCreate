namespace RHCreate.Core.JsonObject;

/// <summary>
/// 自定义植物对象类，定义一个可自定义的植物的所有属性
/// </summary>
public class CustomPlantObject
{
    /// <summary>
    /// 植物ID，游戏中唯一标识该植物类型的数字ID
    /// </summary>
    public int PlantId;
    
    /// <summary>
    /// 植物名称，显示给玩家看的植物名字
    /// </summary>
    public string? PlantName;
    
    /// <summary>
    /// 植物资源信息，包含植物所需的AssetBundle和预制件信息
    /// </summary>
    public PlantResource? Resource;
    
    /// <summary>
    /// 植物图鉴描述，显示在图鉴中的植物介绍文字
    /// </summary>
    public string? Almanac;
    
    /// <summary>
    /// 植物脚本列表，定义植物的各种行为和逻辑
    /// </summary>
    public List<Script>? Scripts;
    
    /// <summary>
    /// 植物基类名称，默认为"Plant"，可以指定其他植物类型作为基类
    /// </summary>
    public string Base = "Plant";
    
    /// <summary>
    /// 植物设置，包含植物的各种数值属性，如攻击力、生命值等
    /// </summary>
    public PlantSettings PlantSettings = new PlantSettings();
}