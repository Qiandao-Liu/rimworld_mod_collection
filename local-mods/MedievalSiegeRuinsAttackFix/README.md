# 中世纪攻城残骸攻击修复

针对当前 RimWorld 1.7.5000、Medieval Overhaul 和 Medieval Overhaul: Toggleable Stuff 配置。

仅修改 `DankPyon_RuinedBatteringRam` 和 `DankPyon_RuinedSiegeTower`：

- 设置 `building/quickTargetable=true`，使征召殖民者可以通过右键菜单命令攻击。
- 设置 `noRightClickDraftAttack=false`，取消继承的右键攻击限制。

不修改生命值、碰撞、通行、拆解开关或摧毁掉落，不读写存档。

## 原因与验证

本机启用了 `MOTS_DeconstructScrap`，其 XML 补丁把两种残骸的 `building/deconstructible` 设为 true。

检查本机 `Assembly-CSharp.dll` 的 IL 确认：

- `ThingDef.IsNonDeconstructibleAttackableBuilding` 要求建筑不可拆解；开启上述选项后，两种残骸不再通过这一判断。
- `FloatMenuOptionProvider_DraftedAttack.CanTarget` 在这一判断之后检查 `building.quickTargetable`，为 true 时直接允许目标。中立建筑无法通过后续敌对目标判断。
- `noRightClickDraftAttack` 在当前版本仅与敌对判断组合阻止目标，因此单独关闭它不足以修复本次问题。

已模拟应用 XML 补丁，验证“残骸可拆解”开启和关闭两种情况均正确设置攻击标记；重复应用不会增加重复节点；移除新增标记后，源定义与应用前完全相同。安装副本与验证过的 XML 一致。

尚未重启正在运行的游戏，未进行游戏内攻击实测。保存进度并完整重启后，用原存档验证：征召一名可以战斗的殖民者，右键残骸，选择近战攻击或远程攻击；确认生命值下降。拆解选项应继续保留。

## 安装和回退

已安装到 Steam 游戏目录 `RimWorld/Mods/MedievalSiegeRuinsAttackFix`，并在系统默认 `ModsConfig.xml` 的末尾启用 `local.medieval.siegeruins.attackfix`。未修改独立测试环境或历史配置快照。

修改前备份：`archive/backups/siege-ruins-attack-fix-20261106-203115/`，包含原加载表、模组设置和残骸定义参考副本。

回退可在游戏模组列表停用“中世纪攻城残骸攻击修复”后重启。不要在之后已经调整过其他模组的情况下直接覆盖旧加载表。
