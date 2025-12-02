import subprocess
import re  # 用來做正規表達式 (Regular Expression) 抓取文字

def run_metrology_tool():
    print("--- [Python] Starting Automation Sequence ---")
    
    # 1. 定義要執行的指令
    # 這跟你在終端機打的指令一模一樣
    command = ["dotnet", "run", "--project", "YieldStarSimulator"]
    
    print(f"--- [Python] Executing C# Core: {' '.join(command)} ---")

    # 2. 執行指令並捕捉輸出 (Capture Output)
    # subprocess.run 是呼叫外部程式的關鍵
    # capture_output=True: 把 C# 印出來的字抓回來
    # text=True: 把它當文字處理，而不是二進位資料
    result = subprocess.run(command, capture_output=True, text=True) # 執行command指令，並捕捉輸出
    
    # 檢查是否執行成功
    if result.returncode != 0: # returncode 是 subprocess.run 的屬性，用來檢查指令是否執行成功，0 表示成功，非 0 表示失敗
        print("Error executing C# application!")
        print(result.stderr) # 列印錯誤訊息 bug
        return

    # 3. 取得 C# 的輸出結果
    csharp_output = result.stdout
    print("\n--- [Python] Received Data from C# ---")
    print(csharp_output)
    print("--------------------------------------\n")

    return csharp_output

def analyze_results(log_data):
    print("--- [Python] Analyzing Yield Data ---")
    
    # 4. 解析數據 (Parsing)
    # 我們要從 "WaferID: W-1234 | Yield: 98.21% | Status: OK" 裡面抓出數字
    # 這是在模擬從 Log 檔萃取資訊
    yield_pattern = r"Yield: (\d+\.\d+)%"
    status_pattern = r"Status: (\w+)"

    yields = re.findall(yield_pattern, log_data)
    statuses = re.findall(status_pattern, log_data)

    # 轉成數字做計算
    yield_values = [float(y) for y in yields]
    
    if not yield_values:
        print("No data found.")
        return

    # 5. 計算統計資料
    avg_yield = sum(yield_values) / len(yield_values)
    warning_count = statuses.count("WARNING")

    print(f"Total Wafers Processed: {len(yield_values)}")
    print(f"Average Yield: {avg_yield:.2f}%")
    print(f"Warnings Triggered: {warning_count}")

    # 6. 自動化判定
    if warning_count > 0:
        print("\n[ALERT] System instability detected! Suggesting recalibration.")
    else:
        print("\n[INFO] System running smoothly.")

if __name__ == "__main__":
    # A. 執行 C# 程式
    logs = run_metrology_tool()
    
    # B. 分析結果
    if logs:
        analyze_results(logs)