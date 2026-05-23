using System;

namespace Game.Gameplay // Game.Gameplay 游戏逻辑命名空间
{
    /// <summary>
    /// 玩家控制器（Player controller） - 客户端输入与玩家行为驱动
    /// </summary>
    public class PlayerController // PlayerController 玩家控制器
    {
        public void Move(float x, float y) // Move 移动
        {
            // 占位：实际在 Unity 中根据 Transform 移动
            Console.WriteLine($"Player move: {x},{y}");
        }

        public void Update() // Update 每帧更新
        {
            // 每帧逻辑
        }
    }
}
