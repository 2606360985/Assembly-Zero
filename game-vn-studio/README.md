# Game VN Studio (`game-vn-studio`)

> **拒绝“企业 PPT 式”割裂感 —— 为任意游戏打造立在实机画面之上的 2.5D 立体抠图 VN 舞台、镂空特写道具与可玩轻交互。**  
> *An universal Agent Skill for designing, generating cutout art for, and implementing dynamic in-world Visual Novel modules across Unity, Godot, Web/React, Phaser, and Unreal.*

---

## 为什么需要这款 Skill？

许多独立游戏在玩法成型后尝试加入 VN（视觉小说）剧情时，极易踩进**“生硬拼凑”的反面陷阱**：
1. **全屏壁纸遮挡实机**：一张不透明的 16:9 背景图直接盖死辛苦搭建的 3D/2D 游戏世界，瞬间出戏成幻灯片。
2. **证件照式呆板立绘**：缺乏肢体戏感，或直接向生图模型索要“透明背景”导致像素里烤死灰白棋盘格、暗色场景边缘泛白刺。
3. **UI 碰撞与假剪影**：信息卡遮脸、多表情切图把伸出的手或道具拦腰截断；直接改 `Image.color` 试图做《女神异闻录 5》《绝区零》式霓虹剪影，结果因颜色乘算把深色衣服染成死黑。
4. **毫无冲突与可玩性**：台词像礼貌的年度工作汇报，玩家除了狂点“下一步”没有任何实质交互。

`game-vn-studio` 将一整套经过实战验证的 **美术生图提示词 + 自动去背防裁切管线 + 2.5D 立体舞台渲染规范 + 戏剧冲突与内嵌轻交互蓝图** 封装为通用 AI Skill，让任何 AI 编程助手秒懂并一次落地高质量动态游戏剧场。

---

## 目录结构

```text
game-vn-studio/
├── SKILL.md                              # AI 核心主规范（五大铁律、制作人沟通协议、安全坐标、动效参数与验收清单）
├── README.md                             # 开源安装与工具使用说明
├── scripts/
│   ├── vn_cutout_pipeline.py             # 通用 CLI 自动去白底、双环去白边（De-halo）与连通域象限防裁切重排脚本
│   └── vn_stage_preview.html             # 零依赖单文件网页舞台预览器（支持直接拖入 PNG 或一键内嵌打包预览）
└── references/
    ├── prompt-recipes.md                 # 6 大游戏品类画风适配矩阵 + 封闭深色轮廓 2x2 立绘与镂空道具生图模板
    ├── engine-stages.md                  # Unity (uGUI/UITK)、Godot 4、Web 通用的 WhiteAlpha 纯色剪影、镜头景深与侧边小剧场实现
    └── story-and-interactions.md         # 反 PPT 戏剧冲突法则 + 四大镂空道具可玩轻交互（拍章/甜点推子/激光切割/探针排障）
```

---

## 快速安装

将 `game-vn-studio` 文件夹复制到对应目录即可被主流 AI 助手（Antigravity、Claude Code、Codex、Cursor、Windsurf 等）自动发现：

- **全局安装（推荐，本机所有游戏项目通用）**：
  ```bash
  # macOS / Linux
  cp -r game-vn-studio ~/.agents/skills/game-vn-studio

  # Windows PowerShell
  Copy-Item -Recurse -Force .\game-vn-studio "$HOME\.agents\skills\game-vn-studio"
  ```
- **项目级安装（随团队 Git 仓库共享）**：
  放置于目标仓库的 `.agents/skills/game-vn-studio/`。

---

## 如何使用

### 1. 在 AI 对话中直接唤醒
在你的游戏工程中对 AI 说：
> *“使用 `game-vn-studio` 为当前游戏设计并接入一套动态 VN 剧情模块，先查看现有游戏画面与机制，和我对齐画风、视角与交互方案。”*

AI 会自动执行以下标准流程：
1. **静默勘察**当前游戏的实机色调、镜头模式、UI 框架与可联动数值。
2. **与你对齐 4 项核心创作抉择**（匹配画风、主视角与搭档反差、核心戏剧冲突/玩梗方向、高潮镂空道具轻交互）。
3. **生成封闭轮廓白底图集并自动调用抠图管线**，输出零白边真透明 RGBA 贴图与暗底质检图。
4. **落地双态无缝舞台**（关键节点实机推镜景深 + 平时不暂停游戏运行的侧边实时切入小剧场）。

### 2. 单独使用自动抠图与网页舞台预览工具

环境依赖仅需 Python 3 + `Pillow` + `numpy`：

```bash
pip install pillow numpy
```

一键将 AI 生成的白底 `2x2`（或 `3x2`）角色表情图与单件道具图转换为引擎就绪的透明 PNG，并生成暗色质检拼图与可交互网页预览：

```bash
python game-vn-studio/scripts/vn_cutout_pipeline.py \
  --out-dir ./Assets/Resources/VN/Art \
  --proof ./Temp/vn_dark_proof.jpg \
  --report ./Temp/vn_report.json \
  --html ./Temp/vn_stage_preview.html \
  --char partner=raw/partner_2x2.jpg:2x2 \
  --char mentor=raw/mentor_2x2.jpg:2x2 \
  --prop prop_contract=raw/prop_contract.jpg
```

也可以直接用浏览器双击打开 `scripts/vn_stage_preview.html`，将任意透明角色图集或 `prop_*.png` 拖入窗口，实时预览 **2.5D 霓虹错位剪影、说话弹跳、拍桌震屏与实时侧边小剧场** 效果。
