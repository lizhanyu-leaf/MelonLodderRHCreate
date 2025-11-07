namespace RHCreate.Core.JsonObject;

/// <summary>
/// 植物资源类，定义植物所需的资源文件信息
/// </summary>
public class PlantResource
{
    /// <summary>
    /// 资源包ID，指向包含植物预制件的AssetBundle文件
    /// </summary>
    public string? Id;
    
    /// <summary>
    /// 预制件ID，在AssetBundle中标识植物游戏对象的唯一标识符
    /// </summary>
    public string? PrefabId;
    
    /// <summary>
    /// 预览图ID，在AssetBundle中标识植物预览图的唯一标识符
    /// </summary>
    public string? PreviewId;
}