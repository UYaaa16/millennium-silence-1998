# MS98 民族精神图标制作指南（给 AI 协作者）

本文教你按《千禧静默 1998》现行的**红色 C4ISR 风格**制作民族精神（national spirit / idea）图标。照着做，产出就能和已经定稿的样张一致。

## 0. 先读规矩（违反任何一条都算失败）

1. **用真实照片加工**，不要纯程序绘制、AI 生图或手绘插画。
2. **只用公有领域 / CC0 / CC BY（含 CC BY-SA）的照片**，首选 Wikimedia Commons。每张照片都要在 `NOTICE.md` 里署名：文件名、作者、许可证链接，并写明「经裁剪、调色、扫描线与 HUD 边框处理」。
3. **下载任何文件前先问用户**，说明文件名、来源 URL 和大小，得到同意后再下载。
4. **只能用工具生成，禁止手改**：`common/ideas`、`common/decisions`、`common/national_focus`、`events/`，除非用户明确批准。换图标只替换 PNG，**不改**这些目录。
5. `.gfx`、`interface/*.gui` 和 `gfx/` 下的图片可以直接编辑。
6. 不要提交、不要推送，直到用户说「同步」。不要碰 `my_mod.zip` 和其他模组。
7. 用中文向用户汇报。

## 1. 成品规格（已定稿，不要自行改动）

| 项 | 值 |
|---|---|
| 尺寸 | **66×66 PNG**，RGBA，透明底 |
| 外形 | 方形卡片；右上角切角 11px，左下角切角 5px |
| 底板 | `#160706`（黑红） |
| 照片区 | 内缩 3px，同样切角（9px / 4px），照片裁成**正方形**后缩放填满 |
| 调色 | 保留原色；降饱和 15%；对比 ×1.12；高光压缩（>0.72 的部分 ×0.45）并偏暖；暗部压向深红 `(0.20, 0.03, 0.03)`；暗角；**隔行扫描线**（奇数行 ×0.84）；轻微颗粒 |
| 外框 | 黄铜 1px `#C49650`，内侧再描一圈暗红 `#3C0E0A`；左上、右下角各一个 7px 亮黄铜 `#F0C878` L 形角标；右边缘 5 条刻度 |
| 顶部数据条 | 半透明黑条，高 8px；左侧状态灯 3×3（带光晕）；**3×5 点阵字代号**，最多 7 个字符，只能用 A–Z、0–9、`-`、`/`；右侧 4 格信号柱 |
| 底部 | 半透明黑条，左侧放黄铜条码刻线 |
| 增减益徽标 | 右下角直径 14px 圆徽：黄铜外圈 + 状态色内圈 + 图形 |
| 状态色 | **pos 增益** 绿 `#60D68C` 上箭头 · **neg 减益** 红 `#FF4030` 下箭头 · **neu 中性** 琥珀 `#ECB040` 菱形 |
| 顶边强调线 | 顶边 x=14–30 画一段状态色 |

在面板里的显示：民族精神**默认只显示一行**，每行 5 个，超出的部分在容器内上下滚动。不要放大面板，原容器高 72px，正好放下一行 66px 的图标。

## 2. 工具

`docs/tools/ms98_spirit_icon.ps1`：Windows PowerShell 5.1 + System.Drawing，无需安装任何东西。

```
powershell -ExecutionPolicy Bypass -File docs\tools\ms98_spirit_icon.ps1 -Jobs jobs.json -Preview preview.png
```

`jobs.json` 格式（UTF-8）：

```json
[
  { "out":   "gfx/interface/ideas/ms98/ms98_war_support_scale_dm.png",
    "photo": "C:/某处/m_honorguard.jpg",
    "crop":  [1850, 0, 1700, 1700],
    "pol":   "pos",
    "code":  "WAR-SUP" }
]
```

- `out`：相对模组根目录的路径（或绝对路径）。**直接覆盖原图标文件名**，这样 `.gfx` 和 `common/ideas` 都不用改。
- `crop`：源照片像素坐标 `[x, y, 宽, 高]`，**必须是正方形**。
- `pol`：`pos` / `neg` / `neu`，按这个精神的整体效果判断：主要是加成就填 pos，主要是惩罚就填 neg，混合或纯标记就填 neu。
- `code`：最多 7 个字符，取精神名的英文缩写加年份或级别，例如 `SOE-98`、`AFC-1`、`NET-BB`、`GOV-98`。
- `-Preview`：输出审阅图，每个图标同时给出 4 倍放大版和游戏内 1:1 原大版。**交付前必须自己看一遍。**

脚本的绘制顺序如下（想理解或调整时可以参考）：
底板 → 照片（裁剪后按内切角裁切）→ 调色 → 数据条、状态灯、信号柱、条码 → 黄铜框、角标、刻度 → 状态徽标 → 点阵字。

## 3. 每个图标的制作流程

1. **找到精神和它当前的图标**
   - `common/ideas/*.txt` 里的 `picture = ms98_xxx` 对应 `interface/*.gfx` 中的 `GFX_idea_ms98_xxx`，`textureFile` 就是要覆盖的 PNG 路径。
   - 读本地化文本（`localisation/simp_chinese/`），弄清这个精神讲的是什么，并据此定 pol。
2. **选照片**，这是质量的关键。
   - **主体要有强剪影**：缩到 66px 仍要一眼认得出（如城楼、坦克、正步队列、高炉、发射车）。
   - **避免**：夜景灯海、大全景、杂乱特写（光纤、线缆）、纯纹理、大片过曝的天空。这些缩小后都会变成一团噪点。
   - 优先复用已在 `NOTICE.md` 署名的照片（搜索 NOTICE.md 中的条目）；需要新图时到 Wikimedia Commons 找 PD / CC0 / CC BY 的，**先问用户再下载**。
   - 年代要贴合 1998 年前后的设定；军队、领导人照片要与国家对应。
   - 尽量不要把可辨认的普通平民的脸作为主体。
3. **定裁剪**：先用 Read 工具看原图，按显示比例换算回原图像素，取主体居中、留少量边的正方形。左上角约 10px 会被数据条遮住，右下角约 17px 会被徽标遮住，主体不要放在这两处。
4. **生成**：写 `jobs.json`，先输出到草稿目录并带上 `-Preview`，看审阅图；满意后再把 `out` 改为正式路径重跑。
5. **检查**（每张都要做）：
   - 1:1 原大下主体可辨认，点阵字清楚，没有和信号柱重叠。
   - 照片没有被拉伸（crop 必须是正方形）。
   - 状态色和精神效果一致。
6. **署名**：在 `NOTICE.md` 的民族精神图标条目下追加一行，格式与该文件已有条目一致：
   `- 「<Commons 文件名>」，<作者>，[<许可证>](<许可证链接>) —— 用于 <图标文件名>`
   复用已署名的照片时，只需在对应条目注明「亦用于民族精神图标 xxx」。

## 4. 政治面板 GUI（只做一次）

文件为 `interface/countrypoliticsview.gui` 中的 `national_spirit` → `national_spirit_container`。

- 现状：`spirit_grid` 的 slot 为 59×68、`max_slots = { x = 6 y = 1 }`。精神超过 6 个时，引擎会改用 `spirit_grid_over_defined`（slot 33×34），图标因此缩成一半。
- 目标：任何数量都显示 66px 大图，每行 5 个，竖向滚动。
  - `spirit_grid`：`slotsize = { width = 70 height = 70 }`，`max_slots = { x = 5 y = 1 }`。
  - `spirit_grid_over_defined`：改成和上面相同的 slotsize（70×70），`max_slots_horizontal = 5`，`position` 与 spirit_grid 一致，使超过 5 个时只是换行加滚动，不再缩小。
  - 容器保持 356×72，并保留 `verticalScrollbar`。
- **这一步必须进游戏实测**：分别在精神少于 5 个（小国）和 9 个（中国 PRC）的国家下打开政治面板，确认图标是 66px 原大、能滚动、没有遮挡下方的「创建阵营」行。如果 over_defined 仍被引擎缩小，把实际观察到的现象汇报给用户，不要猜。
- 外交界面 `countrydiplomacyview.gui` 的 `national_spirit_ideas_grid` / `nat_spirit_ideas_grid_over_defined` 也是同样的结构，按同样的思路处理。

## 5. 验证与汇报

- 运行校验器，结果与基线比对，不得新增错误：
  ```
  "C:/Users/Administrator/.claude/skills/hoi4-mod-maker/bin/windows-x64/hoi4skill.exe" validate . --game-root "F:/SteamLibrary/steamapps/common/Hearts of Iron IV"
  ```
- 用中文汇报：改了哪些 PNG、用了哪些照片及其许可、NOTICE.md 的改动、GUI 的改动和实测结果，并附审阅图。明确写出「未提交，等『同步』」。

## 6. 已知坑

- PowerShell 5.1 会把**不带 BOM 的 UTF-8 .ps1 按 ANSI 读取**，所以脚本里不要写中文。中文文本要从单独的 UTF-8 文件用 `Get-Content -Encoding UTF8` 读入。
- PowerShell **变量名不分大小写**：`$pol` 和 `$POL` 是同一个变量。函数也不要命名为 `R`，它是 `Invoke-History` 的别名。
- System.Drawing **读不了 webp**，需要先用 WPF `BitmapDecoder`（PresentationCore）转成 PNG。
- 不要把 66px 图标再缩放后放进其他尺寸的 GUI 格子；需要别的尺寸时，用 `-Size` 重新生成。
- 已定稿的参考样张为：战争支持度（仪仗队，pos，`WAR-SUP`）、国务院机构精简（天安门黄昏，neu，`GOV-98`）。新做的图标要与这两张风格一致。
