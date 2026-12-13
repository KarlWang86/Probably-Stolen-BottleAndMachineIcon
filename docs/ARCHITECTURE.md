# 目录与边界

| 位置 | 职责 |
| --- | --- |
| BottleAndMachineIcon/ModEntry.cs | 独立 IMod 入口，转交启用/禁用 |
| BottleAndMachineIcon/IconRuntime.cs | 独立持久化更新节点、LateUpdate、切档/禁用清理、异常退避 |
| BottleAndMachineIcon/ItemReader.cs | 玩家拥有物品只读扫描、机器工作槽定位，去重及深度保护 |
| BottleAndMachineIcon/MaterialIcons.cs | 实际成分映射、原生图集、自建图标节点、原布局和拖影同步 |
| BottleAndMachineIcon/VERSION、manifest.xml、csproj | 独立版本、加载标识与显式编译清单 |
| scripts/ | 构建、扫描、查询、专项部署、白名单打包 |
| Tools/NativeScan | 调用游戏原生 ModScanner，扫描本模组 DLL |
| Tools/AssemblyQuery | 只读程序集元数据与 IL |
| Research/SourceBaseline/ | 图标源码及原开发说明快照，不编译 |
| docs/MIGRATION.md | 耦合点、迁移顺序和并行开发边界 |

运行时不依赖 ChemAssistPlus.dll 或其静态 Plus 类，不带入加工和设备分配流程。仅引用游戏、Unity Core/UI 程序集，无 Harmony 补丁。

每 0.25 秒在同一次扫描中发现玩家物品并刷新成分、工作瓶与配方。LateUpdate 逐帧同步原生图片和拖影的显隐、透明度及可见图标几何。不可见图片跳过边界与裁切计算，共用祖先的裁切组件状态在当前帧内复用。

初始化注册原生 ModConfig 下拉框 `machineIconPosition`。加载和选项变化时，把 1 至 9 转为从左上到右下的九个锚点，默认左上。机器本体与拖影在各自裁切后的可见矩形内按锚点定位，使用原有尺寸和边距。容器本体和机器窗口槽内瓶图继续居中纵排。

成分读取 state.dict 中已有 CURRENT_PART，不触发 TagSystem.GetTag 或 ValidateShapeState。七条原版路线分别归并同源阶段；两条以上已知路线隐藏，当前无唯一制品跨路线白名单条目。无已知路线时，对排除溶剂/助剂/营养物/污染物后剩余的主料使用自建像素问号；未映射成分不加入已知路线计数。植物路线使用原生植物图集，三条合成路线使用原生医疗图集，火药使用 Items/items_reload 图集，不创建原生物品。自建问号 Sprite/Texture 在清理时销毁。

空蒸发器仅用 GetTagReadonly 读取旧助手标签，并将七类已知产品 ID 映射为六条路线；无标签、未知标签、非空的瓶子均不回退为记忆标记。不写标签，也不在本模组内建立分工记忆。

启用 `vanilla_chem_ext` 时，附加六条成分路线并读取扩展已加载的 Sprite。成型机的酒和啤酒机身图标表示所选配方，消毒片须同时识别槽中氯气罐。高效液相色谱和发酵罐分别读取样品槽与进料槽。全部扩展识别受同一启用状态控制。

加载存档事件、PlayerStore 实例变化或消失、禁用时销毁节点并释放物品引用；异常后清理并等待 5 秒重试，避免逐帧刷日志。所有原生/Unity 访问在主线程执行。

独立 ID 为 bottle_and_machine_icon，程序集和部署目录为 BottleAndMachineIcon，初始开发版本 0.1.0。与化学助手标识不同，仍须协调重复图标提供者。
