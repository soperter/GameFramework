using System.Threading.Tasks;

namespace Game.Gameplay // Game.Gameplay 游戏逻辑命名空间
{
    /// <summary>
    /// 关卡管理器（Level manager）
    /// </summary>
    public class LevelManager // LevelManager 关卡管理器
    {
        public Task LoadLevelAsync(int id) // LoadLevelAsync 加载关卡
        {
            // 占位实现
            return Task.CompletedTask;
        }

        public void UnloadLevel() // UnloadLevel 卸载关卡
        {
        }
    }
}
