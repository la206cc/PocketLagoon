# 制作 Windows 安装包

安装包使用 [Inno Setup 6](https://jrsoftware.org/isinfo.php) 制作，界面为简体中文，安装到当前用户目录，不需要管理员权限。

## 一键构建

需要先安装 Inno Setup 6，并把 `ISCC.exe` 放进 `PATH`、常见安装目录，或用环境变量 `INNO_SETUP_ISCC` 指向它：

```powershell
winget install JRSoftware.InnoSetup
.\installer\build-installer.cmd
```

脚本会先运行根目录的 `build.cmd`，再编译 `PocketLagoon.iss`，最终在仓库根目录生成 `PocketLagoon-Setup-3.42.2.exe`。只需要重新打包现有程序时可运行：

```powershell
.\installer\build-installer.cmd nobuild
```

## 安装包内容

- 程序：`PocketLagoon3.exe`
- 开始菜单：泡泡小缸、卸载泡泡小缸
- 桌面快捷方式：默认勾选，可在安装时取消
- 安装范围：当前用户，`%LOCALAPPDATA%\Programs\PocketLagoon`
- 存档：继续使用 `%LOCALAPPDATA%\PocketLagoon`。覆盖安装和卸载都不会删除鱼缸存档、手动存档和回退记录
- 升级：`AppId` 固定，后续版本可直接覆盖安装

`ChineseSimplified.isl` 来自 Inno Setup 官方仓库的简体中文翻译：
<https://github.com/jrsoftware/issrc/blob/main/Files/Languages/ChineseSimplified.isl>
