# 图标原生接口缓存

## 2026-12-13 · 原版火药图标

新版 Assembly-CSharp.dll SHA256 为 7736DA3FF7D3278D7EEA21E7205D1B19FEF173643C4F86CAD034C829B9997D6D。静态核实 Liquid 中的成分键为 `black_powder`，ReloadDirectory.GunPowder 引用图集 `Items/items_reload` 的 `gun_powder`。运行时只读成分并取图，不调用物品工厂。

## 历史接口记录

摘自化学助手 0.4.9 的 docs/NATIVE_API.md；版本号指来源版本。独立模组尚未完成游戏内验证，游戏程序集哈希改变或接口不足时再定向查询。原生 IL 仅在本地 Research/，不随源码分发。

- 0.4.7定向核对：GameItem.GetTagReadonly从modifiedState取TagState并Clone；ModifyTag(...,true)修改state且跳过ValidateShapeState，原生TransferLiquid批量走此路径。TagSystem.GetTag会InitTagString，不能用它做无副作用的原始状态读取；图标改用state.dict.TryGetValue读取现有CURRENT_PART，蒸发器路线观察也共用该实际液体读取。证据Research/icon-refresh-{GetTagReadonly,ModifyTag,TagSystem-GetTag}-il.txt。不通过UI刷新去改材料或强制原生化学缓存。
- 0.4.6按玩家截图与已确认预览修正图标定位：GameItemElement.middle不等于槽位实际瓶图边界，库存gridSize×modifiedShape不能用于推算所有机器槽位图片坐标。改从background/fakeBackground的RectTransform.GetWorldCorners读取世界边界，转到middle/fakeMiddle局部空间并与有效祖先RectMask2D/Mask相交；节点用中心锚点/localPosition居中纵排。机器同样叠加本体左上横排，停止使用PixelWindow.AddHeaderButton。Unity几何运算只读，不修改原生物品形状或窗口布局；实际裁切/位置仍需游戏内验收。
- 原材料图标0.4.5：HydroponicDirectory.CoffeeBean/DreamCap/NightmareCap的原生sprite分别为Items/items_hydroponic_plant下coffee_bean/dream_cap/nightmare_cap；RenderHandler.TryLoadFromAtlas只读加载。HandleNomoreReaction消耗dream_cap_extract，故nomore也映射梦帽菇。TreeNodeRender.Instantiate().SetParent可建立独立显示节点；GameItemElement.middle/fakeMiddle为占格原点，rotator/fakeRotator才施加物品旋转；background/fakeBackground的image.enabled及alpha表示原生实物/拖影显隐。PixelWindow.AddHeaderButton经MachineryValidate在右上由右到左布置并为标题留宽，RemoveHeaderButton只ResetParent、不销毁，故需另外Destroy自建按钮节点。证据Research/containericons-*-il.txt；纯显示，无新增Harmony补丁。

## 2026-12-12 · 图标位置设置入口调研

- 游戏模组详情通过齿轮按钮调用 `ModUIManager.OpenSelectedModSettings`，所选模组有 `ModConfig` 条目时打开原生 `ModConfigWindow`。带 `Choices` 的配置条目会显示为下拉框。应用时原生窗口保存到 `Application.persistentDataPath/ModConfigs`，并发出 `ModHook.OnModConfigApplied`。单个设置可声明无需重启。
- `ModConfig.For` 首次创建时加载配置，注册条目时反序列化已有值。0.1.3 注册后读取 `Value`，再通过 `ConfigEntry<string>.OnChanged` 接收变化。证据位于本地 `Research/layout-entry-*-il.txt`。

## 2026-11-15 · 扩展化学制品图标（已于 0.1.1 实现）

- 游戏 Assembly-CSharp.dll SHA256 仍为 725CB999D019DFF1FF31BED353C7F9BB8D81A7605A15DE1F80F5A3A6CF7B1D05。复用同哈希原生制剂配方/液体缓存，补查 ChemicalHelper 的 HandleMethylolHeatReaction、HandleFantaHeat、HandleNomoreReaction 及 MedsItemDirectory 的相关物品定义。仅元数据/IL，不执行游戏方法。
- ChemFinisherRecipe.InitRecipes 为七类：dream_dust→dream_cap_extract、nightmare_dust→nightmare_extract、caffeine_pill→caffeine、zyanide_pill→zyanide、birth_control_pill→contraceptive、fanta_pill→fanta、pink_alt_injector→nomore。CanOutput 只检查总量和干燥，不能用来推导原料组合唯一产物，也不能把其返回值当成成分正确性证明。
- 原生图集 Items/items_medical：BirthControlPill 使用 items_medical_15；ZyanidePill 使用 items_medical_12；FentanylPill（条目 fanta_pill）使用 oxycodone_pill；Injector 的 pink_alt 分支使用 injector_pink_alt。后续仅用 RenderHandler.TryLoadFromAtlas 加载，不调用这些物品创建函数。
- methylol + reducing_agent 的对应原生合成产物是 fanta，稳定剂与温度限制是否实际发生反应；reducing_agent 同时用于梦帽菇提取物转 nomore，不能独立映射为 fanta。dream_cap_mush、dream_cap_extract、nomore 可按玩家已确认的“同源不同阶段算一路”归到梦帽菇原料路线；该路线有两个制品，不可宣称唯一成品。
- 在本次核对的七类制剂及相关反应中，未找到咖啡/梦帽菇/梦魇帽菇等不同主料路线可合成为唯一制品的组合。建议跨路线例外必须有原生依据和明确白名单，当前为空；不根据液体数量、可点击成型按钮或“多数成分”猜测。
- 本地补查证据：Research/chemical-expansion-{HandleMethylolHeatReaction,HandleFantaHeat,HandleNomoreReaction}-il.txt；Research/chemical-expansion-meds-{BirthControlPill,ZyanidePill,FentanylPill,Injector,InitDirectory}-il.txt。IL 不提交/分发。同哈希制剂配方与 Liquid.InitLiquid 缓存在原化学助手 Research/，本轮仅只读查阅，未修改该仓库。

- 0.1.1 实现前再次核对上述程序集哈希未变，复用 Liquid.InitLiquid 缓存确认成分 ID。背景排除：water/alcohol、acid/base、reducing_agent/stabilizing_agent、chlorine/lipobond_agent、protein/fat/starch/sugar/plant_matter，以及 heavy_metal/microbe/organic_waste/mineral/chemical_contaminant/physical_contaminant/microplastic/debris。它们不形成路线或问号。synaprest、livestock_steroid、livestock_immunity、wine_extract 当前没有核实成品映射，零已知路线时使用问号；与已知路线混合不直接形成第二条已知路线。未来原生成分变化须重新核对分类。
- 原生医疗图标已接入只读图集加载；未知主料问号使用自有像素 Sprite/Texture，不假定存在未核实的原生问号图标，不调用物品工厂。离线扫描通过不证明图集显示及游戏内裁切正确。

## 2026-12-02 · 目标模组 Vanilla Chemistry Expansion（3832077837）

- 作者工坊页的 Products 节列出玩家留言全部九项。本机 Steam 工坊已下载 1.11.1（清单 `8940271073781719792`），模组 ID `vanilla_chem_ext`，入口 `VanillaChemExt.dll`，SHA256 `0C497669C0A2CCE902A2F6EC77094C648637C434FD39EA9C4D27F8D8F4FB17FD`。已用安装包定向复核下列映射与槽位，未执行游戏方法。证据存本地 `Research/local-vce3832077837-*-il.txt`。[工坊](https://steamcommunity.com/sharedfiles/filedetails/?id=3832077837) · [源码快照](https://github.com/Wladyslavv/Vanilla_Chemistry_Expansion/tree/38e817be60d530bbfacecae056d58e21b4e5fb95)
- 可按液体 ID 读取梦魔菌毒素 `dream_toxin`、快克因 `vce_crackine_powder`、失能剂 `vce_lantern_ester`、抗生素 `vce_cephalosporin`、炸药 `vce_tnt`、钚安瓿 `nc_plutonium` 对应的瓶内成分。成品 ID 分别为 `dream_toxin.injector`、`vce_crackine_vial` / `vce_crackine_vial_l`、`vce_incapacitant_vial`、`vce_antibiotic`、`vce_dynamite`、`nc.pu_ampoule`。扩展图可从已加载的同 ID 模组资源表读取。
- 酒与啤酒的成型条目 `ia.blended_wine`、`ia.beer_keg` 共用 `alcohol` 作为 activeIngredientId。酒的成品另存配比，啤酒桶有物品 ID 和余量标签。成型机可只读 `SELECTED_CHEM_ID_TAG` 区分所选配方，图标只表明当前选择，不能据此判断输入符合配方。消毒片 `vce_chlorine_tablets` 适合识别该配方与带氯气罐的场景，保留普通容器把氯视为背景成分的行为。梦魔菌毒素成液可直接识别，尚未形成该液时的双路线按既有规则隐藏。
- 同一扩展的电解机用 `container`，高效液相色谱用 `sample`，发酵罐有 `strain` 槽，蒸馏装置的 `collect` 是接收端。机身标记应逐台按槽位语义决定；异相分液漏斗等需另核实内部状态。定向原生查询证据存本地 `Research/local-vanilla-selected-recipe-il.txt`。
- 本地包 `Textures/Items` 含上述六项成品及啤酒桶的图像，快克因有大小瓶两张。勾兑葡萄酒沿用原生物品 `wine_bottle`，消毒片可用原生图集 `Items/items_amenities` 的 `water_tablet_container`。瓶身贴图应通过已加载资源读取，游戏内渲染仍待验收。
- 实现时核实 `ModLoader.Mods`、`LoadedMod.IsEnabled` 和 `LoadedMod.Sprites`，扩展图标使用安装包纹理的文件名主体作为键。原生成型机物品 ID 为 `chem_finisher`，输入面板为 `container`。氯气罐为 `vce_gas_canister`，`GasCanister.TagOf` 将气体代码转成大写，实际状态键为 `VCE_GAS_CL2_INT`。酒瓶的原生图集为 `Items/items_winemaking`。发酵罐液体进料槽为 `feed`，菌株槽单独用于菌株。

## 2026-12-02 · 本地另一个 [AZ] 原版化学拓展（3841251094）

- 本机工坊 3841251094 为 Amkce 的 [AZ] 原版化学拓展 2.2.10，ID `amkce.vanilla_chemistry_expansion`。`Catalog.RegisterRules` 将扩展液体加入 `Liquid.Liquids` / `Liquid.LiquidDict`，使用 `CURRENT_PART_` 成分键。`Catalog.GetSprite` 从对应 `LoadedMod.Sprites` 取图；现有图标代码走原生图集，兼容层可按已加载的模组 ID 和资源键只读取图。
- 扩展的双相过滤器、离心分离器、蒸馏器、制备型液相色谱、香水调配机均有 `input` 面板。现有机身图标只查 `container`，需要按已核实的机型添加输入槽映射。各槽瓶身仍按实际液体读取，机身可沿用输入瓶的标记与现有布局。
- 本地扩展的本地化与注册数据可确认吗啡、可待因、阿司匹林、对乙酰氨基酚等内容。原生程序集哈希与 2026-11-15 记录一致，原生成型列表仍为七项。本节记录仅适用于 [AZ] 条目。
- 定向查询证据仅存本地 `Research/local-vce-*-il.txt`、`Research/local-vanilla-*-il.txt`。未执行游戏方法。
