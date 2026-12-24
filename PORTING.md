# iOS 移植进度（alh-pro-ios）

构建入口：`.github/workflows/ios.yml`（macos-15-intel + Xcode 26 + dotnet 10 + `BuildIOS=true` → `net10.0-ios`）。

已完成：
- csproj 双目标条件：`BuildIOS=true` → `net10.0-ios`，其余仍 `net8.0-android`
- `Platforms/iOS/`：AppDelegate / Program / Info.plist（UIBackgroundModes: audio，相册权限）
- iOS 排除 Android 入口文件：MainActivity / MainApplication / JobForegroundService / StopJobReceiver
- 16 个文件里的 `using Android.*` / `using Java.*` 已包进 `#if ANDROID`
- MauiProgram.cs 的 Android 外观层整段 `#if ANDROID`，iOS 用最小 `CreateMauiApp`

编译迭代记录（run 号）：
- #1 macos-15 排队失败；#2 macos-14 不支持；#3 macos-13 退役队列卡住（手动取消）
- #4 net8.0-ios 报 EOL → 改 net10.0-ios + dotnet 10
- #5 net10 需要 PublishTrimmed=true / 需显式引 Microsoft.Maui.Controls 10.0.110
- #6 需要 Xcode 26 → workflow 加 Select Xcode 26
- #7 报 Android/Java 命名空间找不到 → 批 using 隔离
- #8 报 MauiProgram Android 类型 → MauiProgram 整段隔离
- #9 报 AudioExport / GallerySaver 的 Android.Media / Java 类型（下一步处理）

待办顺序：
1. AudioExport.cs、GallerySaver.cs → iOS 分支（AVFoundation / Photos）
2. MediaFrameIO.cs、VideoService.cs（MediaCodec/MediaExtractor/MediaMuxer/Bitmap）
3. SoftwareHevc.cs、MemoryGuard.cs、JobThrottle.cs、JobHost.cs、CrashCatcher.cs、AppDebug.cs、DeviceCapabilities.cs、FrameTools.cs
4. UpscaleService.cs / RifeService.cs / NcnnNative.cs → iOS 原生库（ncnn C wrapper 需自写；alhift/rife_warp 需重编）
5. 静音音频后台保活（BackgroundKeeper 的 C# 版）

<!-- rerun #16 cancelled in queue -->
