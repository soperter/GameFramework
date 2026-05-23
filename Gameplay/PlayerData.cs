using System.Collections.Generic;

namespace Game.Gameplay // Game.Gameplay 游戏逻辑命名空间
{
    /// <summary>
    /// 玩家数据模型（Player data model）
    /// </summary>
    public class PlayerData // PlayerData 玩家数据
    {
        public string Id { get; set; } // Id 玩家Id
        public int Level { get; set; } // Level 玩家等级
        public Dictionary<string, int> Currencies { get; set; } = new Dictionary<string, int>(); // Currencies 货币字典
    }
}
