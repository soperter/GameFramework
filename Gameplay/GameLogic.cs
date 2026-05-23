using System;

namespace Game.Gameplay // Game.Gameplay 游戏逻辑命名空间
{
    /// <summary>
    /// 游戏逻辑（Game logic） - 处理回合/事件等核心逻辑
    /// </summary>
    public class GameLogic // GameLogic 游戏逻辑
    {
        public void OnTurnStart() // OnTurnStart 回合开始
        {
            Console.WriteLine("Turn started");
        }

        public void OnTurnEnd() // OnTurnEnd 回合结束
        {
            Console.WriteLine("Turn ended");
        }
    }
}
