namespace Game.Data.Models // Game.Data.Models 数据模型命名空间
{
    /// <summary>
    /// PlayerData DTO（用于存档与网络传输）
    /// </summary>
    public class PlayerData // PlayerData 玩家数据 DTO
    {
        public string Id { get; set; } // Id 玩家Id
        public int Level { get; set; } // Level 等级
        public System.Collections.Generic.Dictionary<string,int> Currencies { get; set; } = new System.Collections.Generic.Dictionary<string,int>(); // Currencies 货币
    }
}
