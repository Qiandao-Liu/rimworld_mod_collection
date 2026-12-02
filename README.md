# RimWorld 中世纪模组合集

## Windows 安装（Steam 版 RimWorld 1.7）

这份合集导出自 Mac 的默认游戏配置，保留 159 个启用项的原始加载顺序。其中有 151 个 Steam 创意工坊项目、3 个本地模组，以及游戏本体和 Royalty、Ideology、Biotech、Odyssey 四个 DLC。

1. 在本仓库选择 **Code → Download ZIP**，解压到任意目录。
2. 用 Mac 上的 Steam 账号登录 Windows 的 Steam，安装 RimWorld 和上述 DLC。在 **RimWorld → 属性 → 测试版**选择 `unstable`，确认 Steam 下载的是 1.7。若 Steam 启动时让你选择版本，选 **Play 1.7 Unstable**。[Ludeon 的 1.7 测试版说明](https://ludeon.com/blog/2026/10/announcing-the-waylith-engine-and-update-1-7/)
3. 等 Steam 下载已有的创意工坊订阅，再用 [Workshop 清单](windows/workshop.md) 补齐缺少的项目。Processor Framework 要用 `3818640415`，如果仍订阅 `3210544395`，先取消旧版。这两个项目使用相同的 Package ID。
4. 在 Steam 的 RimWorld 属性里选择 **已安装文件 → 浏览**。进入与 `Version.txt` 同级的 `Mods` 目录（如没有就新建），将合集 [local-mods](local-mods/) 下的三个子目录复制进去。每个模组放好后，路径类似 `Mods\MedievalNewColonyPreset\About\About.xml`。
5. 从 Steam 启动游戏到主菜单后退出。在文件资源管理器地址栏打开 `%USERPROFILE%\AppData\LocalLow\Ludeon Studios\RimWorld\Config`。如果该目录不存在，请找同一位置下的 `RimWorld by Ludeon Studios\Config`。备份现有 `ModsConfig.xml`，再将合集 [windows/Config](windows/Config/) 中的 `ModsConfig.xml` 复制进去。也可以复制同目录的 `Mod_*.xml` 来沿用 Mac 上的迷雾、骑乘、自动换装等设置。[Ludeon 论坛的配置路径说明](https://ludeon.com/forums/index.php?topic=4805.0)
6. 重启游戏，在 **Mods** 页面确认必需项目都已找到。新开一局时可以选「三人中世纪开局」或「五人战场兄弟：征服者」。创意工坊项目由 Steam 下载，个人存档可另外从旧电脑的 `Saves` 目录转移。

2026-12-02 已在 macOS 的 `1.7.5026 rev1164` 上用隔离配置验证启动、建图和五人征服开局。Windows 上的实际运行待验证。

## Mac 工作区记录

以下记录保留了 Mac 上的历史工作流。档案、备份、诊断和 macOS 启动器保存在本机工作区。

## 目录

- `profiles/1.6-current/`：2026-10-17 创建的当前 1.6 配置及主存档快照。
- `profiles/1.7-test/`：使用独立 Save Data 目录的 1.7 测试配置和存档副本。
- `profiles/legacy-load-orders/`：以前导出的三套中世纪加载顺序。
- `archive/backups/`：每次调整 Mod 前留下的历史备份。
- `archive/diagnostics/`：启动日志、战斗诊断日志及诊断存档。
- `docs/`：旧整合包说明、限制说明、截图和原始 `.rml` 文件。
- `reports/`：1.7 兼容性与 Mac 性能评估。
- `mod-manager/`：本地模组清单程序及其自身的操作备份。该目录保持原位，以免启动器失效。
- `模组清单.app`、`打开模组管理器.command`：原有模组管理器入口。
- `启动-1.7独立测试.command`：仅在 Steam 已切换到 1.7 时启动隔离测试环境。

## 推荐工作流

1. 日常 1.6 游戏仍然从 Steam 启动，继续使用系统默认配置和存档目录。
2. 要测试 1.7，先在 Steam 的 RimWorld 属性中选择 `unstable` 分支。
3. 确认 1.7 下载完成后，双击 `启动-1.7独立测试.command`。
4. 测试环境只会读写 `profiles/1.7-test/user-data/`，不会覆盖默认 1.6 存档。
5. 返回 1.6 时，先把 Processor Framework 订阅换回旧的 Workshop ID `3210544395`，再在 Steam 切回默认分支并照常启动。

不要把 1.7 测试存档手工覆盖回默认存档。官方虽然支持 1.6/1.7 存档往返，但 Mod 组合不同仍可能写入不可逆的数据。

Steam Workshop 订阅是两个配置共同使用的，并不受 `-savedatafolder` 隔离。不要用根目录的模组清单程序修改 1.7 测试加载表；它管理的是默认 1.6 配置和全局 Steam 订阅。
