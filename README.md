# ⏱ 倒计时 (Timer App)

一个轻量级的 Windows 倒计时应用程序。

## 功能特性

- ⏲️ **倒计时设置** - 支持时/分/秒输入
- ▶️ **控制按钮** - 开始、暂停、重置
- 🔔 **到期提醒** - 声音提示 + 弹窗通知
- 📌 **系统托盘** - 最小化到托盘，后台运行
- 🔝 **置顶显示** - 可选始终在最前

## 系统要求

- Windows 10/11
- .NET 8.0 Runtime（或使用自包含发布版本）

## 编译运行

### 开发模式
```powershell
cd c:\code\timer-windows
dotnet run
```

### 编译
```powershell
dotnet build -c Release
```

### 发布（单文件自包含）
```powershell
dotnet publish -c Release
```

发布后的可执行文件位于 `bin\Release\net8.0-windows\win-x64\publish\`

## 使用说明

1. 设置倒计时时间（时/分/秒）
2. 点击"开始"按钮启动倒计时
3. 可以点击"暂停"暂停，再点击"开始"继续
4. 点击"重置"清零并重新设置时间
5. 最小化窗口会自动缩小到系统托盘
6. 倒计时结束时会有声音提醒和弹窗通知

## 资源占用

- 内存占用: < 20MB
- CPU 占用: 极低（仅在倒计时运行时每秒更新一次）

## 许可证

MIT License
