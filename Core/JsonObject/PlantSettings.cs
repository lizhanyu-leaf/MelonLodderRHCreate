namespace RHCreate.Core.JsonObject;

/// <summary>
/// 植物设置类，定义植物的各种数值属性和配置
/// </summary>
public class PlantSettings
{
    /// <summary>
    /// 融合配方列表，定义该植物可以参与的融合组合
    /// </summary>
    public List<Fusion> Fusions = new();
    
    /// <summary>
    /// 攻击间隔，植物进行攻击的间隔时间（秒）
    /// </summary>
    public float AttackInterval = 0f;
    
    /// <summary>
    /// 产生间隔，植物生产产物的间隔时间（秒）
    /// </summary>
    public float ProduceInterval = 0f;
    
    /// <summary>
    /// 攻击伤害，植物每次攻击造成的伤害值
    /// </summary>
    public int AttackDamage = 0;
    
    /// <summary>
    /// 最大生命值，植物的生命值上限
    /// </summary>
    public int MaxHealth = 300;
    
    /// <summary>
    /// 冷却时间，植物种植后的冷却时间（秒）
    /// </summary>
    public float Cd = 10f;
    
    /// <summary>
    /// 阳光消耗，种植该植物需要消耗的阳光数量
    /// </summary>
    public int SunCost = 300;

    /// <summary>
    /// 融合配方类，定义一个融合配方的两个材料ID
    /// </summary>
    public class Fusion
    {
        /// <summary>
        /// 第一个材料的植物ID
        /// </summary>
        public int FirstId;
        
        /// <summary>
        /// 第二个材料的植物ID
        /// </summary>
        public int SecondId;
    }

    /// <summary>
    /// 获取融合配方列表，将Fusion对象列表转换为元组列表
    /// </summary>
    /// <returns>包含融合配方的元组列表</returns>
    public List<(int, int)> GetFusions()
    {
        return Fusions.Select(fusion => (fusion.FirstId, fusion.SecondId)).ToList();
    }
}