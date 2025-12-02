using System;
using System.Threading; // 用來模擬等待時間

namespace YieldStarSimulator
{
    // 這個類別「實作」了 IMetrologyTool 介面
    public class Simulator : IMetrologyTool
    {
        public void Initialize()
        {
            Console.WriteLine("[System] YieldStar System Initializing...");
            Thread.Sleep(1000); // 模擬硬體暖機時間 1秒
            Console.WriteLine("[System] Ready.");
        }

        public string Measure()
        {
            Console.WriteLine("[Action] Measuring wafer alignment...");
            
            // 模擬量測過程 (等待 2 秒)
            Thread.Sleep(500);

            // 模擬產生數據 (隨機產生 95% ~ 99% 的良率)
            Random rnd = new Random();
            double yieldRate = 95.0 + (rnd.NextDouble() * 4.9);
            
            YieldAnalyzer analyzer = new YieldAnalyzer();
            bool isPass = analyzer.IsWaferAcceptable(yieldRate);
            string status = isPass ? "OK" : "WARNING";

            // 將結果格式化成字串
            string result = $"WaferID: W-{rnd.Next(1000, 9999)} | Yield: {yieldRate:F2}% | Status: {status}";
            
            return result;
        }

        public void Shutdown()
        {
            Console.WriteLine("[System] Shutting down...");
        }
    }
}