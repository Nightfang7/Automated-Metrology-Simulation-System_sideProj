using System;

namespace YieldStarSimulator
{
    // 這個類別只負責邏輯判斷，不負責印出文字，也不負責隨機產生。
    // 這種 "Pure Logic" 最適合寫單元測試。
    public class YieldAnalyzer
    {
        // ASML 的良率標準很高，假設低於 96.0% 就要發出警告
        public bool IsWaferAcceptable(double yieldPercentage)
        {
            if (yieldPercentage >= 96.0)
            {
                return true; // 合格
            }
            else
            {
                return false; // 不合格
            }
        }
    }
}