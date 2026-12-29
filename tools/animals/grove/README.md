# PawCursor 新伙伴与自然花色

Windows 2.5.0 正式版将 36 个签名包随程序分发。首次启动时，程序会把它们安装到用户的伙伴目录，保留已有文件。之后使用普通伙伴更新流程，移除的伙伴不会随重启重复安装。用正式构建的 `AnimalAudit.exe <测试目录> --bundled-grove --check --motion` 复查安装、升级、选择界面、动画和音效。

## 独立测试

在仓库根目录用 PowerShell 构建 Windows x64 体验版。首次构建需要准备好 Rust、Python 和 .NET Framework 编译器。

```powershell
$out = Join-Path $PWD 'bin/grove'
& ./tools/runtime/build.ps1 -Output $out -AnimalLab -Tests
$qa = New-Item -ItemType Directory -Force -Path "$out/qa"
& "$out/AnimalAudit.exe" $qa.FullName --grove "$out/Companions" --check --motion
& "$out/PawCursor.exe" --test
```

完整解压到可写目录，保留 `Content`、`Companions` 和根目录的两个 DLL。体验版使用独立设置，启动后会打开控制台，自动更新保持关闭。

## 选择伙伴

打开「小伙伴」默认进入「家庭宠物」，前两格是猫咪和狗狗。下方「经典伙伴」保留奶蛙、卜卜、五球。左侧预览保留上次选中的伙伴，点「当前搭配」能直接找到它。

| 分类 | 伙伴 |
| --- | --- |
| 家庭宠物 | 猫咪、狗狗、仓鼠、兔子、貂类、鸟类 |
| 林间偶遇 | 松鼠、刺猬、猫头鹰、大熊猫、考拉、梅花鹿、小熊猫、狐狸、浣熊 |
| 水边与夜色 | 水豚、水獭、美西螈、小乌龟、蝙蝠、萤火虫、蛙类、壁虎 |
| 牧场和河岸 | 小猪、奶牛、绵羊、河狸、臭鼬、啄木鸟 |
| 草原与雨林 | 狮子、老虎、小象、长颈鹿、猴子、孔雀 |
| 潮汐和浅海 | 海豹、鲨鱼、章鱼、水母、寄居蟹、鸭嘴兽 |
| 枝叶与旷野 | 穿山甲、树懒、羊驼、袋鼠、变色龙、螳螂、蛇、昆虫 |

点分类名直达，也可在右侧用滚轮或 Page Up / Page Down 浏览。点伙伴进入详情，按 Esc 返回所在分类。分类只调整展示顺序，存档仍按原来的伙伴标识匹配。导入未分组的独立伙伴包后，会出现「更多伙伴」，每页最多 9 组。

## 自然花色

在「小伙伴」里选择一位，点「预设」对比原版和两种自然花色。左侧切换视角时，三张卡片同步转向。孔雀会展开尾屏，方便对比眼斑。也可以在「花色」顶部更换底纹，再单独调整颜色、叠加花斑。切换底纹会保留配件并清除上一步的手动上色和叠加图案，点「撤销」即可恢复。确认后点「保存搭配并应用」。

36 位伙伴共用 36 个包。新花色取材于季节毛色、自然色型、品种和同类动物的斑纹，沿用各自的卡通体型。有些属于不同物种，有些属于少见色型。比如白化大熊猫只作稀有外观展示。

| 观察部位 | 设计参考 |
| --- | --- |
| 眼周、胸前羽纹和季节斑点 | [灰色与赤色角鸮](https://www.allaboutbirds.org/guide/Eastern_Screech-Owl/id)、[梅花鹿](https://animaldiversity.org/accounts/Cervus_nippon/)、[松鼠](https://animaldiversity.org/accounts/Sciurus_vulgaris/) |
| 斑块的边缘和疏密 | [长颈鹿](https://animals.sandiegozoo.org/animals/giraffe)、[虎](https://animals.sandiegozoo.org/animals/tiger)、[白化大熊猫记录](https://www.smithsonianmag.com/smart-news/first-time-albino-panda-spotted-wild-180972295/) |
| 头、肩和四肢的色块 | [雅各布羊](https://breeds.okstate.edu/sheep/jacob-sheep)、[萨福克羊](https://breeds.okstate.edu/sheep/suffolk-sheep)、[汉普夏猪](https://breeds.okstate.edu/swine/hampshire-swine)、[皮特兰猪](https://breeds.okstate.edu/swine/pietrain-swine)、[爱尔夏牛](https://breeds.okstate.edu/cattle/ayrshire-cattle) |
| 背纹、眼后浅斑和拟态 | [条纹臭鼬](https://animaldiversity.org/accounts/Mephitis_mephitis/)、[鸭嘴兽](https://australian.museum/learn/animals/mammals/platypus/)、[兰花螳螂](https://cincinnatizoo.org/animals-archive/orchid-mantid/) |

`GroveCoats.cs` 按物种映射两套颜色，花纹使用头、躯干、尾段、羽片或触腕的局部坐标计算。`PetLook.Variety` 为 0 时仍使用签名包中的默认外观，旧存档无需迁移。只有新花色使用 `coat1` 和 `coat2` 后缀。花色没有独立的伙伴 ID，切换不影响音色和动作。

## 扩展与验证

- 同名 JSON 和 24 kHz 单声道 WAV 分别保存配方与回应音效。当前素材由 Sound 逐类生成并裁剪，部分采用环境或互动音效，例如大熊猫咬竹子、河狸拍水和孔雀抖羽。
- `packs/` 存放已签名的发行候选文件。变更配方或录音时，递增 revision 并用现有发行流程重新签名。不要将私钥放入仓库。
- `stage.py` 在复制前逐包检查配方和音频是否一致。程序加载时仍需验证签名。测试目录应与用户的正式设置隔离。
- 形状、动作和材质由本机引擎提供。新增物种先在 `Grove.Bind` 指定受支持的基础骨架，再实现专属外形、姿态、控制台标签和音效。已有骨架可通过包更新配色、尺寸与回应音效。旧版 2.4.3 缺少这些专属动作，请使用 Windows 2.5.0 或配套的体验程序。
- `--grove` 测试确认所有物种加载、两个入口的名称、互动和桌面闲时动作，检查实际播放的音效，并验证三套外观渲染有差别。`--check --motion` 覆盖每套外观的衣饰、配色、存档、接触和裁切。
