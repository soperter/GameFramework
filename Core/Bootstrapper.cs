using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Game.Core // Game.Core 核心命名空间
{
    /// <summary>
    /// 启动器（Bootstrapper） - 负责按顺序初始化服务（同步或异步）
    /// </summary>
    public static class Bootstrapper // Bootstrapper 启动器
    {
        private static readonly List<Func<Task>> _initSteps = new List<Func<Task>>();

        public static void RegisterInitStep(Func<Task> step) // RegisterInitStep 注册初始化步骤
        {
            _initSteps.Add(step);
        }

        public static async Task InitializeAsync() // InitializeAsync 异步初始化所有步骤
        {
            foreach (var step in _initSteps)
            {
                await step();
            }
        }
    }
}
