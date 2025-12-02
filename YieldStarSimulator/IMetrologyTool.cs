using System;

namespace YieldStarSimulator
{
    // 介面 (Interface)
    // 這裡定義了這台機器「應該要有什麼功能」，但不實作細節。
    // 任何一台想要被稱作 "MetrologyTool" 的設備，都必須遵守這份合約。
    public interface IMetrologyTool
    {
        // 定義一個功能：初始化設備
        void Initialize();

        // 定義一個功能：執行量測，並回傳結果 (字串)
        string Measure();

        // 定義一個功能：關閉設備
        void Shutdown();
    }
}
