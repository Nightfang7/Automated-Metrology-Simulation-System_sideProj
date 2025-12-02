using System;

namespace YieldStarSimulator
{
    class Program
    {
        static void Main(string[] args)
        {
            // 1. 建立設備實體 (因為 Simulator 遵守 IMetrologyTool，所以可以用介面型別來宣告)
            IMetrologyTool myTool = new Simulator();

            // 2. 執行流程
            myTool.Initialize();

            // 3. 模擬執行 3 次量測
            for (int i = 0; i < 3; i++)
            {
                string data = myTool.Measure();
                // 這裡的 WriteLine 很重要，這是 Python 之後要讀取的 Output
                Console.WriteLine(data); 
            }

            // 4. 關閉
            myTool.Shutdown();
        }
    }
}