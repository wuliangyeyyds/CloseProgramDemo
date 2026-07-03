# CloseProgramDemo

本项目是算法设计课程作业的 Windows Forms 演示程序，使用 C# 编写。项目中包含多个独立窗体，用于展示登录验证、进程管理、字符检测、发牌模拟、德州扑克牌型判断和八皇后回溯搜索等功能。

## 项目内容

- 登录验证系统：包含用户名、密码校验和滑块验证。
- 关闭程序系统：读取当前进程列表，并支持搜索和关闭选中的进程。
- 汉字/号码检测系统：判断输入内容是否为汉字或符合号码格式。
- 发牌系统：模拟两名玩家的发牌、选牌和得分判断过程。
- 德州扑克模拟系统：模拟德州扑克发牌阶段，并判断双方最终牌型。
- 八皇后模拟系统：使用回溯思想演示八皇后问题的搜索过程，支持开始、单步执行、暂停和重置。

## 技术栈

- C#
- Windows Forms
- .NET `net10.0-windows`
- Visual Studio

## 运行方式

1. 使用 Visual Studio 打开 `CloseProgramDemo.slnx`。
2. 等待项目依赖恢复完成。
3. 直接运行项目。

当前程序入口位于 `Program.cs`，默认启动 `Form3` 登录验证系统：

```csharp
Application.Run(new Form3());
```

如果需要单独查看其他窗体，可以将入口窗体改成对应类名，例如：

```csharp
Application.Run(new Form5());
```

## 测试账号

登录验证系统的默认账号为：

```text
用户名：Test
密码：123456
```

## 目录说明

```text
CloseProgramDemo.csproj      项目文件
CloseProgramDemo.slnx        Visual Studio 解决方案文件
Program.cs                   程序入口
Form1.cs                     关闭程序系统
Form2.cs                     汉字/号码检测系统
Form3.cs                     登录验证系统
Form4.cs                     发牌系统
Form5.cs                     八皇后模拟系统
FormTexasHoldem.cs           德州扑克模拟系统
FormVerify.cs                滑块验证窗体
images/                      图片资源目录
slider/                      滑块验证资源目录
```

## 说明

本项目用于课程作业展示，重点是通过图形界面呈现若干算法与程序设计练习。仓库中不提交 Visual Studio 临时文件和编译输出目录，相关内容已在 `.gitignore` 中排除。
