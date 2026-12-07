# 贡献指南 / Contributing Guide

欢迎通过 GitHub **Issues** 与 **Pull Requests** 参与《千禧静默：1998（Millennium Silence: 1998）》的 Bug 修复、本地化校对与内容建议！

---

## 文件编码与模组规范 / HOI4 Encoding & Mod Conventions

提交 Pull Request 前，请务必遵守以下 *Hearts of Iron IV* 引擎编码规范，以避免乱码或脚本解析失败：

1. **脚本与界面文件（`.txt` / `.gui` / `.gfx` / `.asset` / `.csv` / `.lua`）**：
   - 使用 **UTF-8 without BOM**（无 BOM）。
2. **本地化文件（`localisation/*.yml`）**：
   - 必须使用 **UTF-8 with BOM**（`EF BB BF`），且键名以 `l_simp_chinese:` / `l_english:` 开头。
   - 不要在本地化字符串中使用未配对的 `$` 符号（HOI4 会将其解析为变量占位符）。
3. **脚本严谨性**：
   - 修改历史州省、国策、事件或国家标签后，请确认未破坏既有作用域及缩进括号匹配。

---

## 贡献者授权声明 / Contributor License Agreement (CC BY-NC-SA 4.0)

向本仓库提交任何代码、文本、贴图、3D 模型或其他资产的 Pull Request，即表示您同意并确认：
- 您对所提交的内容拥有完整权利；且
- 您的贡献一旦被合并，将同样按照 **[CC BY-NC-SA 4.0](./LICENSE)** 许可协议向公众开源发布。
