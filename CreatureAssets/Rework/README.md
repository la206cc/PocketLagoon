# 图鉴 2–4 模型修订

School43.blend 是放在一起方便看的副本，按空格播放。编辑各自的源模型请用上级 Blend 目录和 ReferenceCandidates/Blend 目录。每款一张 512 色图，薄纱保留透明通道。旧版文件及更新前的目录数据保留在 Before43.zip。

34 款游戏鱼已更新 Blend、GLB、BaseColor、Runtime 和目录信息。9 款未映射模型仍在 ReferenceCandidates 中。首批 16 条、DraftOnly 和程序包未改。本轮只做总览、文件规格与动作名检查，旧 review 图鉴和旧验收数据不适用于本轮。新总览见 School43.png，面数见 stats.json。

source/rebuild_school.py 调用上级工程 Fish01/Game512 的建模工具和 CreatureAssets/source/creatures.py 的动作定义，生成到 Rework 暂存目录。source/bake_school.py 用于转换游戏鱼数据。重新生成会覆盖暂存输出，请先保存手工修改。
