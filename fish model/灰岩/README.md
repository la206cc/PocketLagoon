# 灰岩 · 28_GrayRock

对应[小鱼图鉴第 2 页](../../tex/2.png)第三排第四条，游戏鱼种 ID 27。保留短尾、圆背和砂岩色的腹部。背上 20 块圆石沿身体错开排列，眼睛下方的脸颊与鱼身共用网格，腮红画在底色里。

[同缸视频](Preview/Tank.mp4) · [转台](Preview/Swim.mp4) · [装石头再探头](Preview/RockPeek.mp4) · [大图](Preview/Fish.png)

[正面](Preview/Front.png) · [侧面](Preview/Profile.png) · [俯视](Preview/Above.png) · [布线](Preview/Topology.png) · [项目渲染器预览](Preview/Runtime.png) · [原尺寸](Preview/Native.png)

## 在 Blender 中查看

打开 [灰岩.blend](灰岩.blend)，按空格预览游动。第 1–48 帧为一个循环，每秒 24 帧，第 49 帧与起始姿势重合。F12 可渲染当前画面。贴图已打包，外部副本保存在 Textures 文件夹。

默认隐藏骨架和灯光。展开 01 集合，在右侧大纲视图里打开 Swim 对象的眼睛，即可选择骨架切换动作。选中鱼身进入编辑模式，鼠标移到单块背石上按 L 可单独选中。

## 游戏资源

| 版本 | 三角面 | 贴图 |
| --- | ---: | --- |
| [精模 GLB](Export/28_GrayRock.glb) | 10,864 | 2048² 底色、切线空间法线、ORM |
| [游戏 GLB](Export/28_GrayRock_Game.glb) | 3,380 | 512² 底色 |
| [游戏 PGL](Runtime/28_GrayRock.pgl) | 3,380 | 与 [28_GrayRock_BC.png](BaseColor/28_GrayRock_BC.png) 配套 |

两版均为一个网格、一个材质、11 根骨骼。Blender 中 +X 朝前，+Z 朝上。GLB 使用 Y 朝上。动作包括 Swim、Idle、SwimFast、Glide、Greet、Happy、Eat、Blink、TurnLeft、TurnRight、RockPeek。

两个 GLB 已重新导入 Blender，检查材质、权重、骨骼和游动循环。两套网格各检查了 467 个整数帧，未发现部件内部的非相邻三角面自交或背石之间的互穿。背石、眼睛和鳍根按造型嵌入鱼身。

## 同缸验证

用游戏 3.42.3 源码的独立副本加载灰岩与蝶尾金鱼，另三条保留游戏原有模型。开场左下是灰岩，左上是蝶尾金鱼。第 10 秒投喂，约第 20 秒灰岩在底砂旁闭上眼睛。画面按 1/60 秒步进从测试缸离屏采集，分辨率 1040 × 732，时长 24 秒。视频帧率不代表实时性能。

同缸片段中的贴底和眨眼由游戏原有逻辑触发。单独的 RockPeek 片段展示模型自带的收鳍、闭眼和抬头动作。正式游戏和玩家存档未修改。
