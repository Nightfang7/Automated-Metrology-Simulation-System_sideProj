// using Xunit;
using YieldStarSimulator; // 引用主程式的 namespace

namespace YieldStarSimulator.Tests
{
    public class YieldAnalyzerTests
    {
        [Fact] // 這是一個標籤，告訴系統這是一個測試案例
        [Trait("Category", "Critical")] // 這是一個標籤，告訴系統這是一個重要測試案例，標籤可以用來分類測試案例，之後可以用來篩選測試案例
        public void IsWaferAcceptable_ShouldReturnTrue_WhenYieldIsHigh()
        {
            // 1. Arrange (準備資料)
            var analyzer = new YieldAnalyzer();
            double highYield = 98.5;

            // 2. Act (執行動作)
            bool result = analyzer.IsWaferAcceptable(highYield);

            // 3. Assert (驗證結果)
            // 我們預期 98.5 分應該要是 True，如果不是，測試就會失敗(亮紅燈)
            Assert.True(result, "98.5% yield should be acceptable.");
        }

        [Fact]
        [Trait("Category", "Normal")]
        public void IsWaferAcceptable_ShouldReturnFalse_WhenYieldIsLow()
        {
            // 1. Arrange
            var analyzer = new YieldAnalyzer();
            double lowYield = 95.0;

            // 2. Act
            bool result = analyzer.IsWaferAcceptable(lowYield);

            // 3. Assert
            // 我們預期 95.0 分應該要是 False
            Assert.False(result, "95.0% yield should be unacceptable.");
        }
    }
}