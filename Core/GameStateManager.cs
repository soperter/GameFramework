using System;

namespace Game.Core // Game.Core 核心命名空间
{
    /// <summary>
    /// 游戏状态管理（Game state manager）
    /// </summary>
    public class GameStateManager // GameStateManager 游戏状态管理
    {
        public enum GameState // GameState 游戏状态枚举
        {
            Init, // Init 初始化
            Menu, // Menu 菜单
            Playing, // Playing 游戏中
            Paused, // Paused 暂停
            Store, // Store 商店
            End // End 结束
        }

        public GameState Current { get; private set; } = GameState.Init; // Current 当前状态

        public event Action<GameState> OnStateChanged; // OnStateChanged 状态变更事件

        public void ChangeState(GameState newState) // ChangeState 切换状态
        {
            if (newState == Current) return;
            Current = newState;
            try
            {
                OnStateChanged?.Invoke(newState);
            }
            catch { }
        }
    }
}
