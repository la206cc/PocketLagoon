# 蝶尾金鱼 · 单鱼评审

原画取自项目 [图鉴第 2 页](../tex/2.png) 第一排第二条，候选库编号 18，鱼种 ID 17。只重做这一条。新版与原版使用同一鱼种编号，测试缸通过个体编号分开绘制。正式程序、鱼库与玩家存档均未修改。

- [同缸视频](Preview/Tank.mp4) · [开场画面](Preview/Tank.png)。开场左上是新版，左下是原版，另有三条原有鱼。第 10 秒投喂。视频由 3.42.2 游戏测试副本按 1/60 秒步进并离屏采集，画面为 1040 × 732。两条金鱼成长值相同，保留各自的显示比例。视频帧率不代表设备实时性能。
- [三分之四视图](Preview/Fish.png) · [游动转台](Preview/Swim.mp4) · [正面](Preview/Front.png) · [侧面](Preview/Profile.png) · [俯视](Preview/Above.png) · [实际布线](Preview/Topology.png)
- [项目渲染器试载](Preview/Runtime.png) 的每个角度都是同一条轻量鱼。[1 倍像素](Preview/Native.png) 可查看普通鱼缸尺寸下的可读性。

## 评审时看什么

1. 正面看眼睛下方的弧线。两颊直接从头部网格向外鼓起，顺着下巴收拢，腮红画在脸上。笑嘴的环线连续折入，吞食时张开。
2. 斜看尾巴。左右扇各有上下两叶，尾柄、主扇和尾尖先后摆动。俯视时能看到两扇展开的夹角。
3. 缩小后看色块。以珊瑚红和奶白区分背腹，保留少量奶油色斑点。尾扇轮廓收圆，鳍片用宽色带代替密集的鳍条。

## 公开参考和采用的做法

| 资料 | 可核实的内容 | 本次应用 |
| --- | --- | --- |
| [FISHERY 开发记录，Build 64–65](https://store.steampowered.com/news/posts/?appids=809730&enddate=1649452151&feed=steam_community_announcements) · [金鱼线框](https://clan.fastly.steamstatic.com/images/32801732/90d40d5cc96fa233ea8231a3d9b7461f94ee0685.png) · [上色转台](https://clan.fastly.steamstatic.com/images/32801732/421e7bd320916e01f4e2fe958b4a30c46a40cba5.gif) | 红帽金鱼的眼部环线、扇形尾鳍布线和淡色细鳞清晰可见。开发者还讨论了圆润外形和同缸数量之间的面数取舍。 | 将几何细节集中在轮廓、唇、眼、腮和鳍片折曲处，压低贴图中鳞片和鳍条的细节密度。 |
| [Megaquarium 美术作者 Rob Wicksteed](https://www.rob-wtd.co.uk/rob/2020/04/megaquarium-computer-game-trailer/) | 作者说明了 Cinema 4D 建模、Photoshop 和 After Effects 制作纹理、再以三维模型导入游戏的流程。 | 将造型与表面绘制分开，在独立 UV 图集上调整明暗、鳍缘和分区颜色。 |
| [Koi Farm 开发者 Job Talle](https://jobtalle.com/digital_koi_breeding.html) | 作者把体色图案、明暗和眼部分层，并用噪声切片生成斑纹。该案例只用来研究花纹。 | 先定背腹明暗，再叠腮红与少量亮斑，眼睛单独分配 UV。没有引入繁育逻辑。 |
| [Goldfish 3D Relaxing Aquarium](https://play.google.com/store/apps/details?id=com.kyucon.gf) | 商店截图展示了多条红白金鱼在水草和深底前的实际观赏比例。 | 检查小尺寸下白腹和浅色尾斑的辨识度。仅据截图作视觉比较，未推定其内部材质参数。 |

## Blender 与运行资源

打开 [fish.blend](fish.blend)，时间轴播放第 1–48 帧，24 fps，第 49 帧与第 1 帧一致。F12 渲染当前姿势。默认显示带颜色的实体视图，灯光和骨架在视口隐藏。展开 01 集合并打开 Swim 对象的眼睛可编辑骨架。选择网格进入编辑模式，鼠标指向任一部件后按 L 选中连通部分。

| 版本 | 网格和材质 | 三角面 | 贴图 |
| --- | --- | ---: | --- |
| [精模 GLB](Export/18_ButterflyGoldfish.glb) | 1 个网格，1 个材质 | 11,368 | 2048² 底色、切线空间法线、ORM |
| [轻量 GLB](Export/18_ButterflyGoldfish_Game.glb) | 1 个网格，1 个材质 | 3,316 | 512² 底色 |

- 精模源网格有 5,740 个顶点，5,536 个四边面和 296 个三角面。脸颊属于鱼身，眼面边缘埋入鱼体，鳍片是有厚度的闭合结构。两版均使用 14 根骨骼、同一套动作和 +X 朝前、+Z 朝上的 Blender 坐标。GLB 使用 Y 朝上。
- 2K 贴图已打包，外部文件另存于 Textures。ORM 的红通道为常白，绿通道为粗糙度，蓝通道为零金属度。游戏候选版按底色与顶点受光绘制，鳍片使用实色渐变模拟透亮效果。
- 动作包含 Idle、Swim、Glide、SwimFast、Greet、Happy、Eat、Blink、TurnLeft、TurnRight、TailBlanket。
- [Runtime](Runtime) 中的 PGL 从轻量 GLB 转出，与 [BaseColor](BaseColor) 中的同名底色配套。仅用于单鱼验证，未接入发布包。
- 两版各检查了 467 个整数帧姿态，同一连通部件内未检出非相邻三角面自交，鱼身外的各分件间未检出互穿。允许鳍根、眼面与鱼身嵌接。GLB 回读核对了材质、骨骼、动作、权重、重合三角面和游动首尾帧。
- 测试副本在独立目录编译，仅为第一条金鱼调用 CreatureAssets/ReleaseCandidate 的模型渲染代码，其余四条保留原版绘制。仅验证同缸展示、游动和投喂，未做批量性能测试。
