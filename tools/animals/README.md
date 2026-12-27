# 在本机制作 PawCursor 小伙伴

先看[选择页](../../docs/studio-friends.png)、[分区花色](../../docs/studio-pattern.png)和[配件预览](../../docs/studio-wear.png)。只想给现有伙伴换装，在控制台里操作就能保存。下面介绍如何给程序增加内置造型。程序启动时不会执行外部脚本，也不会把一张图片自动变成能行走的伙伴。

## 先判断要改到哪一层

| 想做的效果 | 从哪里开始 | 优先检查 |
| --- | --- | --- |
| 同一物种的新毛色 | 复制 `recipes` 内该物种的一个 `skins` 条目 | 九个颜色的明暗关系，深浅背景的辨识度 |
| 新花纹 | 先看 `catalog.py` 的 DESIGNS 和 LAYOUTS，再看 `Patterns.cs`、`Pigment.cs` | 前、侧、背三面，转身时远侧斑纹不透出 |
| 不同毛长或体型 | 对照 `Hamsters.cs` 和相应配方 | 毛量加在轮廓上，脚底接地点、肚子与脸的位置分开看 |
| 一种全新的动物 | 对照 `Registry.cs`、`Collection.cs` 及最接近的身体结构 | 轮廓、步态、关节、接地、物种专用声音、菜单和旧设置 |
| 新配件 | 参照 `Dressing.cs` 和 `Looks.cs` | 耳朵和帽沿、前爪和围巾的层次，摘下后恢复原样 |

## 做一只新毛色的雪貂

在 Windows 的仓库根目录打开 PowerShell，准备 Python 3.12 和 Windows 自带的 .NET Framework 编译器。

1. 在 `tools/animals/recipes/ferret.json` 里找到「雪貂·可可」。只复制这一条到同一个 `skins` 数组末尾。遍历所有配方，给新条目分配全局最大 `id` 加一。旧编号会写进用户设置，保留原来的编号和顺序。
2. 改 `label` 和 `english`。先只动 `coat` 主毛色、`cream` 浅色区域、`detail` 深色花块。第二遍再看 `inner`、`iris`、`sole`。最后调 `ink`、`edge` 和 `accent`，保证缩小后眼睛和四肢仍然清楚。每色用六位十六进制 RGB。
3. 运行下面的预览命令。从 `bin/animals` 启动生成的试用程序，转到背面，试试挪步、直立、转向和快速追逐。检查原来的三款雪貂能否照常选中。若某些测试固定了款数，先核实分组和旧编号，再更新对应断言。
4. 确认后重新生成受版本管理的目录，提交 JSON 和生成文件。不要手改生成文件。

```powershell
# 只生成本地预览
.\tools\animals\build.ps1 -Samples
# 预设定稿后同步正式目录
py -3.12 tools/animals/catalog.py tools/animals/generated/AnimalBook.g.cs --recipes tools/animals/recipes
# 复用实验在临时目录完成，原始配方不变
py -3.12 tools/animals/tests/reuse.py
# 运动、声音、搭配及应用回归
.\tools\animals\build.ps1 -Check -Motion -Samples
.\build.ps1 -Test
.\checks.ps1
```

## 新物种的第一轮只做一个预设

- **轮廓**。画正、侧、背和站立剪影。先用单色看在桌面大小下能否认出它。长身短腿可看 `Mustelids.cs`，鸣禽看 `Birds.cs`、`Perching.cs` 和 `BirdFlight.cs`，鸭子另看 `Ducks.cs`。蛇、壁虎、蛙和昆虫参考 `WildGeometry.cs`、`WildMotion.cs`。
- **动作**。先让一侧脚掌能停在地上，移动重心，再抬另一侧。站稳后才允许坐下。明确每次互动由哪个部位发起、碰到哪里、怎样收回。帽子跟随头部，围巾跟随颈部，转身时更换遮挡顺序。
- **声音**。在 `catalog.py` 的语音映射里给新物种独立标识，在 `PartnerSounds.cs`、`FootSounds.cs` 和 `sounds` 匹配叫声及轻动作。用有权使用的素材。预览和桌面都要测试，检查静音、短时间重复点击及声源去重。
- **交付**。看一遍 `bin/animals/review` 的对照图。可选 `-Film -Reel` 输出动作演示，需要 ffmpeg 或 imageio-ffmpeg。检查最小体型、深色背景、描边开关、旧设置恢复。最后在 Windows、macOS 和 Linux 的原生控制台分别确认入口和预览，再批量制作花色。

配方编译器会拦截非法枚举、越界参数、缺少颜色与旧编号空洞。它能验证数据格式。动作是否自然仍需实际看一遍，尤其是起跑、落地和左右换向。
