# 激光加工上位机 HMI Demo (LaserHMI)

## 💡 项目简介
本项目是基于 WPF/Prism 框架开发的激光加工设备上位机 HMI 原型 Demo。
本项目主要目的是为了演示激光加工上位机软件的部分基本流程，包括：设备通信连接（串口/TCP）、加工图形预览、运动控制摇杆、激光器出光控制、故障报警监控以及参数设置。
界面参考了 LightBurn、LaserGRBL 等优秀同行的设计，支持外侧坐标刻度、内侧网格的画布和光标的基本运动，并支持全局深浅色主题的平滑切换。
代码架构严格遵守了MVVM模式，所有的核心业务逻辑、状态管理与数据绑定均封装于 ViewModel 中，View 层的 Code-Behind 仅保留最基础的纯 UI 交互（如窗口拖拽、系统按钮点击），实现了界面展示与业务逻辑的彻底解耦。

## 💻 开发环境
*   **操作系统**: Windows 10
*   **开发工具**: Visual Studio 2022
*   **运行环境**: .NET 6

## 🛠️ 技术栈与第三方库
*   **MVVM 框架**: Prism.DryIoc - `v8.1.97`
*   **UI 样式库**: 
    *   DMSkin.Core - `v2.5.1.4`
    *   DMSkin.WPF - `v2.5.1.4`
    *   DMSkin.WPF.AntDesign - `v1.0.0.0`
    *   MaterialDesignColors - `v1.1.2.0`
    *   MaterialDesignThemes - `v2.5.1.1345`
*   **硬件通信**: System.IO.Ports - `v6.0.0`

## 🚀 如何运行
1. 确保你的电脑已安装 `.NET 6 SDK`。
2. 使用 Visual Studio 2022 打开 `LaserHMI.sln` 解决方案。
3. 还原 NuGet 包（右键解决方案 -> 还原 NuGet 包）。
4. 按 `F5` 运行项目。
5. 在弹出的连接窗口中，选择串口或 TCP 通信方式，点击“连接”即可进入主界面（本项目内置 Mock 数据，不需要连接真实硬件，主要为了演示）。
