using System.Threading.Tasks;

namespace Game.UI // Game.UI 界面命名空间
{
    /// <summary>
    /// 窗口基类（UI window base class）
    /// 在 Unity 中可被替换为 MonoBehaviour 的实现
    /// </summary>
    public abstract class UIWindow // UIWindow 窗口基类
    {
        public virtual Task OnOpen(params object[] args) // OnOpen 打开
        {
            return Task.CompletedTask;
        }

        public virtual Task OnClose() // OnClose 关闭
        {
            return Task.CompletedTask;
        }
    }
}
