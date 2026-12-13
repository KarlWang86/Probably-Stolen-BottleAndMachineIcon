# 当前交接

## 2026-12-13 · 0.1.4 原版火药图标

0.1.3 先提交为 50c6f24。0.1.4 实现提交 2f1056f 已推送至 origin/main。火药按实际成分识别，沿用容器、机器、窗口槽内瓶及拖影布局。扩展特殊图标索引随问号位置偏移。发布构建 0 警告、0 错误，ModScanner PASS（46 methods，capabilities none），留档于 `releases/0.1.4-20261213-164344-786/`。

2026-12-13 16:44（香港时间）已发布至工坊条目 3838955514。回执 `WorkshopUpload-BottleAndMachineIcon/upload-result-0.1.4.json` 确认运行文件已上传，三个文件哈希与发布扫描凭据一致，english 和 schinese 均返回 k_EResultOK，无需接受协议。未运行测试、启动游戏或本地部署。待玩家确认火药图标、换瓶、跨路线隐藏和扩展特殊图标。

## 2026-12-12 · 0.1.3 机器图标位置与刷新性能优化

玩家确认九宫格预览后，仅给机器本体增加原生模组设置。模组详情齿轮 → 机器本体图标位置 → 选择 1 至 9 → 应用。默认 1 左上，5 居中，9 右下。机器拖影共用选项，容器本体及机器窗口内的瓶身图标居中。已同步本地使用说明和工坊文案。游戏内待确认九个位置、应用和重置、重启后恢复、窗口裁切与拖动。

玩家反馈中期轻微卡顿，0.1.2 的采样报告显示独占开销 1.278 ms（约 59 次/窗口），占已归因模组开销 40.3%。已把原先的逐帧成分与槽位识别合并到每 0.25 秒的扫描中，换瓶、倒液和配方变化在下一次扫描反映。可见实物和拖影仍逐帧同步几何、显隐及透明度。不可见时跳过绘制计算，同一帧内共用祖先裁切组件查询结果，自建节点只在尺寸、位置或层级需要改变时写入对应属性。使用原有图标规则和布局数值。

0.1.3 含位置设置的本地构建 0 警告、0 错误，原生 ModScanner PASS（46 methods，capabilities none）。DLL SHA256 为 `90A08109A7E0018CDD63386D450498E265041F21F1D89FB9EBB6F24893B6BFA6`，凭据位于 `build/validation.json`。游戏程序集哈希与已记录值一致。

2026-12-12 20:20（香港时间）已发布 0.1.3 至独立工坊条目 3838955514。回执 `WorkshopUpload-BottleAndMachineIcon/upload-result-0.1.3.json` 记录运行文件已上传，三个文件哈希与扫描凭据一致，english 和 schinese 均返回 k_EResultOK，无需接受协议。订阅下载与游戏内验收由玩家完成。

游戏内待使用同一中期存档和采样窗口对照独占开销，并检查倒液、换瓶、配方切换、混料隐藏和拖影裁切。离线扫描仅确认构建产物通过原生扫描，实际帧耗待复测。

## 2026-12-02 · 0.1.2 扩展图标兼容

0.1.1 的调研记录先提交为 ca0731d。0.1.2 仅在 ModLoader 中存在且启用 `vanilla_chem_ext` 时启用扩展识别。六项成分接入已知路线计数，仍按正量识别并保留跨路线隐藏。酒和啤酒由成型机标记所选配方。快克因默认显示小瓶，成型机选中大瓶且瓶内识别为快克因时，机身和槽内瓶显示大瓶。成型机选中消毒片且装有含氯的扩展气罐时，机身和槽内气罐显示净水片。

高效液相色谱读取样品槽，发酵罐读取进料槽，普通机器继续读取容器槽。沿用现有图标绘制和拖影同步逻辑。游戏内验收待玩家完成，重点检查三个显示场景、配方切换、快克因大小瓶、气罐换入换出，以及扩展关闭后的行为。

构建 0 警告、0 错误。ModScanner PASS（49 methods，capabilities none），DLL SHA256 为 `6E086460920255B4F5E227ACBF0F9B3A72EBE6103F32B452F0BFB5CAFA8D1964`，留档位于 `releases/0.1.2-20261202-032513-359/`。

实现提交为 `6701459`。0.1.2 已发布至独立工坊条目 3838955514。Steam 的 english 运行文件和简介提交、schinese 简介提交均返回 `k_EResultOK`，无需接受协议。三个运行文件哈希与扫描凭据一致，回执位于 `WorkshopUpload-BottleAndMachineIcon/upload-result-0.1.2.json`。未运行测试或启动游戏。

## 2026-12-02 · Vanilla Chemistry Expansion 九项兼容性调研

首轮按相似名称查到了 Amkce 的 [AZ] 原版化学拓展 3841251094。正确目标为 Louis le Roi Soleil 的原版化学扩展 3832077837，模组 ID `vanilla_chem_ext`。用户订阅后，已从本机下载完成的 1.11.1 安装包静态复核全部九项的成分或配方 ID、成品和图像来源，以及成型机配方选择与典型机器槽位，详见 `docs/NATIVE_API.md`。下一阶段可在 BottleAndMachineIcon 内实现可选的只读兼容，游戏内显示待验收。仅调研，未改运行时、布局或版本，未构建/测试、启动游戏、部署或修改订阅缓存。

## 2026-11-15 · 0.1.1 已发布 Steam 工坊，Git 推送目标已确认

玩家重新要求发布 0.1.1，已恢复执行：release.ps1 重新构建/扫描并本地留档，prepare-workshop.ps1 核对载荷后，publish-workshop.ps1 更新独立条目 3838955514。english（运行文件/封面/简介）及 schinese（简介）均成功，自动回执状态 submitted，两次均为 k_EResultOK 且无需接受协议。最新简介末尾仅保留 0.1.1 修改摘要，使用低液面展示图，未新建 GitHub Release。

0.1.1 实现、文案与媒体提交为 c570934，工坊发布记录提交为 d01b50e。此前 push 被自动审批拒绝，理由为未明确确认具体 GitHub 目的地；玩家随后明确回复“确认推送到此仓库”，已授权将代码、文档和展示图推送至 https://github.com/KarlWang86/Probably-Stolen-BottleAndMachineIcon 的 main。本次连同目标授权记录一起执行普通 push，不强制推送；执行结果以 Git 返回及远端 HEAD 核对为准。

构建 0 警告、0 错误；ModScanner PASS（47 methods，capabilities none），DLL SHA256：FAC3DF01160DDEBAA15E041833F42DA18C46D168A672186266B26313254506EF。上传三个运行文件均与 build/validation.json 一致，封面 SHA256 为 B3A129EC08AE2038F6E1E334FD3C448E97BADFBF34C149F6B269AFB47EEFC177。工坊回执：WorkshopUpload-BottleAndMachineIcon/upload-result-0.1.1.json；本地留档：releases/0.1.1-20261115-114519-277/。未新增/运行测试、部署、启动游戏、修改存档/材料/订阅缓存或原化学助手。离线扫描和 Steam 提交成功不代表游戏内验收。

## 2026-11-15 · 发布已暂停，展示图降低咖啡因液面（历史记录，已恢复发布）

玩家曾要求提交、push、发布 0.1.1，随后明确说“等等”；已中止尚未执行的 Git 命令。核对最新提交仍为 6a02df4，0.1.1 改动留在工作区，未提交/推送/发布。玩家接着要求修改简介示例图片，发布继续暂停，不能自动恢复上传。

使用内置 image_gen 编辑 docs/workshop-comparison.png：两侧咖啡因容器液面均降至瓶底，右侧中央咖啡豆图标与原液之间留出明显空隙；只改宣传图，不改游戏液体、图标布局或运行时。图下注明“基于游戏截图制作 · 容器液面已调整，左侧已去除新增图标”，不再将右侧标为未经编辑的游戏实图。

最终图 1024×1024，256 色 PNG，393322 字节，满足上传工具小于 1000000 字节的限制；SHA256 为 B3A129EC08AE2038F6E1E334FD3C448E97BADFBF34C149F6B269AFB47EEFC177。保留 Media/container-mod.png、machine-mod.png 原始截图和 Media/workshop-comparison-before-liquid-edit.png 旧图，旧 HTML 为 workshop-comparison-before-liquid-edit.html。生成源图及完整提示词为 Media/workshop-comparison-low-liquid-generated.png、comparison-low-liquid-prompt.txt；workshop-comparison.html 更新为生成图的 1024 展示页。未构建/测试/部署/上传或启动游戏。

## 2026-11-15 · 0.1.1 扩展路线与混料隐藏已实现，未部署

玩家补充工坊文案约定，已写入 docs/DEVELOPMENT.md：简介面向玩家，末尾只保留最新版本修改，更新时替换旧摘要；工坊自带版本历史，不在简介中累计历次修改。WorkshopChangelog.txt 仅写本次更新，仓库 CHANGELOG.md 仍保留完整历史。当前简介末尾仅有 0.1.1，符合约定；未上传。

后续按玩家要求更新 docs/WorkshopDescription.txt 与 WorkshopChangelog.txt：以功能和使用方式为主，补齐新增三路、同源归并、跨路线隐藏和问号，删除开发/扫描/验收内容；简介版本说明为 0.1.1。仅修改本地文案，未更新工坊在线简介或上传文件，未重新构建。

玩家在本聊天明确要求按引用聊天 01a1d521-e9a3-76a2-8085-651cc60d1c6a 最后方案开始实现。已读取该聊天及最后补充：只统计已知路线，未识别成分不能直接作为第二路；无对应成品可显示问号。先将旧版调研文档和 API 输出提交为 6a02df4，再将 BottleAndMachineIcon/VERSION 推进至 0.1.1；本轮实现尚未提交/推送。

MaterialIcons 已支持六条已知路线：咖啡、梦帽菇（含 nomore）、梦魇帽菇保持原料图标，新增 methylol/fanta → oxycodone_pill、zyanide → items_medical_12、contraceptive → items_medical_15，新增三图来自原生 Items/items_medical。按实际 state 中正量归并；同源不同阶段算一路，两条及以上已知路线隐藏，当前核实的唯一制品跨路线例外为空。不设痕量阈值、不按占比取主料。

零已知路线时排除水/酒精、酸碱、还原剂/稳定剂、氯、lipobond_agent、营养物/植物碎屑及污染物，再对剩余已注册液体显示自建像素“？”（当前包括 synaprest、livestock_steroid、livestock_immunity、wine_extract）；不为它们猜测成品或互相归并路线。一条已知路线加未映射成分仍显示该已知路线；两条以上已知路线保持隐藏，不用问号代替。后续新增游戏成分须复查背景成分排除表，不能仅凭未在支持表就当作已知路线。问号仅创建自有 Texture/Sprite，清理时销毁，不写原生状态。

空蒸发器补齐 fanta_pill、zyanide_pill、birth_control_pill 的旧助手只读标签映射；实际非空瓶（含纯溶剂/混料）不回退标签。位置、方向、间距、缩放及裁切/拖影算法保持现值，未调整布局，无需新增布局预览。

build.ps1 完成：0 警告、0 错误，原生 ModScanner PASS（47 methods，capabilities none）。DLL SHA256：FAC3DF01160DDEBAA15E041833F42DA18C46D168A672186266B26313254506EF；凭据 build/validation.json，运行文件位于 build/。首次沙箱构建因无法读取用户 NuGet.Config 失败，经权限复核运行标准构建成功。游戏程序集哈希复核未变。

未新增或运行测试，未部署、上传、启动游戏、操作材料/存档/订阅缓存或修改原化学助手。仅离线构建/扫描通过，工坊仍为 0.1.0。后续由玩家验收容器本体、机器本体、机器窗口中的新增三类图标；同源混合、已知跨路线隐藏、助剂/污染物不误报、未映射问号、换瓶/倒液、空蒸发器兼容、裁切/缩放/旋转/拖动和禁用/切档。专项部署仍须明确授权并记录同类模组状态，旧助手同类绘制需协调避免重复。

## 2026-11-15 · 扩展制品与混料隐藏方案，调研完成待确认（历史记录，已按上节实现）

玩家要求适配其它化学制品，含两种及以上原材料溶液时不显示，除非这些原料只对应唯一制品；已明确确认按原料路线计数，同源不同阶段算一类。当前仅调研，未改运行时源码、版本、布局，未构建/测试/部署/上传或启动游戏。

已核对游戏程序集哈希未变、原生七种制剂配方及三条相关反应、另外三类成品和粉色替代注射器的原生图标；短结论及本地证据位置已写 NATIVE_API.md。建议首期覆盖六条主料路线、七类制剂：咖啡/梦帽菇/梦魇帽菇维持原料图标（nomore 仍归梦帽菇来源），新增 methylol/fanta、zyanide、contraceptive 三路，分别采用原生芬太片、氰化片、避孕药图标。没有天然植物来源时不伪造植物原料图标。

拟定规则：按实际 state 中正量主料归并路线；一条已知路线显示；没有主料的纯溶剂/助剂不显示；有主料但无对应成品时显示问号；两条及以上已知路线隐藏（有已核实唯一成品例外时放行），不按占比取主料、不擅自设痕量忽略阈值。咖啡原浆+咖啡因仍是一条；咖啡因+梦帽菇提取液为两条并隐藏。水/酒精/酸碱、通用助剂和污染物不单独形成主料路线；仅还原剂或稳定剂不显示。玩家补充：跨路线必须是两条及以上已知路线，不能将未识别成分直接当作第二条路线而隐藏；没有对应成品可显示“？”。仍需把水/酒精/通用助剂/污染物与主料区分，不能让所有含杂质的瓶子都显示问号。

唯一制品例外仅按核实的跨路线组合白名单放行，本次核对范围内暂为空；methylol+还原剂本身属于单一芬太路线，梦帽菇提取液+还原剂也不能据此标为芬太。图标只标来源/路线，不保证已满足反应、纯度或成型条件。空蒸发器继续仅只读已有助手标签，可在实现时补三类产品映射；有实际混料时不回退旧标签。

后续先让玩家审阅本方案，再修改。开始下一版本前检查 Git；本轮原生查询 api 输出与文档仍未提交，不推进 VERSION。布局位置、方向、间距和缩放计划保持现值，任何调整仍须先预览确认。不能确定成品的主料可使用问号占位，不凭名称猜测成品；这与已知多路线混料的隐藏判定分开处理。

## 2026-11-13 · 工坊展示图更新为实图对比

按玩家要求，将两张已装 mod 截图合成为两行对比图：原容器 → Mod 容器，原机器 → Mod 机器。最终 docs/workshop-comparison.png 为 1024×1024，右侧直接使用原始截图按像素放大；左侧由内置 image_gen 去除新增原料图标后还原，图下注明还原示意，未伪称为原版实测截图。docs/workshop-comparison.html 保存排版，docs/Media/ 保存两张原图、还原素材和最终提示词；旧布局封面保留。

已用新增的 publish-workshop.ps1 -MediaOnly 更新条目 3838955514 的主展示图，并同步 english/schinese 简介中的图片说明。两次 Steam 回调均为 k_EResultOK，无需接受协议，自动结果 submitted；没有上传运行文件、修改版本或可见性，不覆盖原运行文件上传回执。VERSION 保持 0.1.0，运行载荷未变。

新增媒体更新模式后上传工具编译 0 警告、0 错误；PowerShell 脚本语法和 UTF8 BOM 已核对。未新增或运行测试，未部署/启动游戏、修改材料/存档/订阅缓存或原化学助手；未发布 GitHub。游戏内实图来自玩家，完整游戏内验收清单仍待玩家确认。
媒体回执：WorkshopUpload-BottleAndMachineIcon/upload-media-0.1.0-20261113-220238.json；对比图 SHA256：66639C45B4AF1DA4408E67ED0F95ABF5EA19C4D84F1CEE6EF7974C6696ED26D0。

## 2026-11-13 · 0.1.0 已发布独立工坊条目

玩家澄清“发布”为上传工坊、订阅使用；保留已误发的 GitHub Release，后续仅发布工坊。已在 AppID 4348910 下创建新公开条目 3838955514：https://steamcommunity.com/sharedfiles/filedetails/?id=3838955514 。english 运行文件/封面/标题简介及 schinese 标题简介均收到 k_EResultOK，均不要求接受新协议，结果为 submitted；未做发布后远端复查。

独立上传工作区为仓库内 WorkshopUpload-BottleAndMachineIcon/（Git 忽略），未使用化学助手条目或其上传目录。运行文件只有 BottleAndMachineIcon.dll、manifest.xml、使用说明.txt。自动回执为 upload-result-0.1.0.json；条目编号保存在 docs/WorkshopItemId.txt，准备脚本会沿用该编号避免重复建项。新增 Tools/WorkshopPublisher 与 prepare-workshop/publish-workshop 脚本，使用当前 Steam 客户端会话，不启动游戏。

按玩家指定读取会话 01a1cfef-8fc1-7f72-a193-d2260fc1a121，采用已确认的 material-icon-layout.html 布局图作为工坊封面。docs/workshop-layout-source.html 保存来源 HTML，docs/workshop-preview.png 为渲染封面；明确标注非游戏截图，后续玩家补实图。没有修改游戏 UI 布局或运行时源码。

运行说明改为工坊订阅使用，随后重新 build.ps1：0 警告、0 错误，原生 ModScanner PASS（43 methods，capabilities none）。工坊 DLL SHA256 为 0B390E1F0A29E9942D2BADC950D2BE582C63B12F06CEEF2D0DEB451F997E30E4；三个上传文件与 build/validation.json 哈希一致。未新增或运行测试、部署、启动游戏、修改材料/存档/订阅缓存，也未修改原化学助手。游戏内验收仍待玩家完成；启用前确认其他模组同类绘制已停用。

## 2026-11-13 · 0.1.0 已发布 GitHub Release

用户手动推送提交 3bc0477b79d8ee41a5caaa5ed70de18275fa0f0c 后，明确要求继续发布。已创建并发布 v0.1.0，标签指向该提交，安装包与白名单源码包均已上传并核对附件状态和大小。

发布地址：https://github.com/KarlWang86/Probably-Stolen-BottleAndMachineIcon/releases/tag/v0.1.0 。本地附件及发布回执位于 releases/0.1.0-20261113-214101-596/，publish-receipt.json 记录 Release ID、附件 ID、大小及 SHA256。安装包 SHA256：6E4E04165958D1B65A164E779BA682672BB1D08DB3062A5D6A0260C2BD116BE7；源码包 SHA256：A1A91D3E81F3E1579854BFB05A095F993C45B7A6C6D34AFBF28CAFF542092D1F。

VERSION 保持 0.1.0。scripts/release.ps1 构建 0 警告、0 错误，原生 ModScanner PASS（43 methods，capabilities none）。DLL SHA256：ED4826A81078885B0201BEF43F0B1E4F5AE66FBE99B69022E52E9CDCE2DD6FDA；安装包内容已逐项对照扫描凭据核验。源码包不含游戏程序集、原生 IL、路径配置或旧助手二进制。

未新增或运行测试，未部署、启动游戏、修改存档/材料/订阅缓存或原化学助手，未上传工坊。尚无独立工坊条目，不沿用 3836818025 或其上传工作区。离线扫描不代表游戏内验收；玩家仍需按下方清单验收，启用前须确认其他模组同类绘制已停用。

## 2026-11-13 · 0.1.0 独立实现可构建，未发布

本轮按用户要求完成独立 mod 制作至可构建，发布留给新会话。VERSION 保持 0.1.0；开始时准备工作尚未提交，本轮未推进版本、提交或推送 Git。

运行时已完成：ModEntry 转交独立生命周期；IconRuntime 建立主线程 LateUpdate 节点，启用、禁用、加载存档及 PlayerStore 实例变化时清理；ItemReader 递归扫描玩家拥有物品、去重/深度保护并定位机器 container 槽；MaterialIcons 提取三类成分映射和图集绘制，无 ChemAssistPlus.dll 或 Harmony 依赖。

原布局算法和数值保留：容器中心纵排、机器本体左上横排、机器窗口容器覆盖、右上状态留白，读取原生图片边界/祖先裁切，实际图与拖影显隐及 alpha 同步。每 0.25 秒发现新对象，已显示对象逐帧检查成分和工作瓶变化。本轮未更改位置、方向、间距或缩放；尚未进入游戏检查裁切、缩放、旋转、拖动。

空蒸发器策略：只读 CHEMASSISTPLUS_EVAPORATOR_RECIPE_V1 已有标签；caffeine_pill → 咖啡豆，dream_dust/pink_alt_injector → 梦帽菇，nightmare_dust → 梦魇帽菇。仅无瓶或零液体时使用，未知/无标签不显示记忆，纯溶剂不回退。不创建/修改/清除标签，不迁入配方、自动加工、耗料、补瓶或混液确认。

最终 build.ps1 完成：0 警告、0 错误，原生 ModScanner PASS（43 methods，capabilities none）。构建位于 build/，运行文件 BottleAndMachineIcon.dll、manifest.xml、使用说明.txt；凭据 build/validation.json。DLL SHA256：ED4826A81078885B0201BEF43F0B1E4F5AE66FBE99B69022E52E9CDCE2DD6FDA。游戏程序集哈希仍为 725CB999D019DFF1FF31BED353C7F9BB8D81A7605A15DE1F80F5A3A6CF7B1D05。两个 SourceBaseline 快照哈希未变。初次沙箱构建无法读取用户 NuGet.Config，经权限复核运行标准构建成功。

未新增或运行测试、部署、打包、上传、启动游戏、操作材料、修改存档或订阅缓存；原化学助手仓库只读查阅，未修改。离线 PASS 不代表游戏内验收。

新会话从这里继续：

1. 本 mod 尚无工坊条目，不得沿用化学助手条目 3836818025 或上传工作区。发布需新条目和独立工作区。
2. 若要专项部署/游戏内验收，先记录同类模组状态，协调停用或移除旧助手图标；旧助手目前仍带旧绘制，本轮未处理。
3. 由玩家验收容器本体、机器本体、机器窗口中单种/多种原料，空瓶/溶剂、倒液、换瓶、干湿变化、旋转拖动、窗口裁切/缩放、禁用重启和切档。若要调整布局，按 AGENTS.md 先展示预览并获玩家确认。
4. Git 工作区仍含准备阶段及本轮未提交文件；推进新版本前先完成 0.1.0 提交。

## 2026-11-13 · 0.1.0 开发准备

用户要求将化学助手的容器与机器图标拆成独立 mod，以便并行开发。本轮先迁移所需文档、脚本和工具，原化学助手后续再移除实现，本轮未修改该仓库。

BottleAndMachineIcon/ 为独立骨架，ID bottle_and_machine_icon，版本 0.1.0。ModEntry 生命周期为空，图标尚未接入。构建、扫描、查询、部署和打包脚本已适配本项目，部署目标 Mods/BottleAndMachineIcon。未迁入绑定原条目的工坊脚本。

MaterialIcons.cs 和原开发说明在 Research/SourceBaseline/，已核对 SHA256；图标原生 IL 只保留本地，保持忽略。接口短结论在 NATIVE_API.md，来源及耦合点见 MIGRATION.md。

下一步按迁移清单提取只读物品扫描、槽位、成分映射及独立生命周期，明确空蒸发器配方记忆兼容策略，再接入现有布局。替代前协调原助手停用/移除旧绘制，避免重复。

已完成 build.ps1：0 警告、0 错误，原生 ModScanner PASS（6 methods，capabilities none）。DLL SHA256 为 C2760433198820164488E6B1CC9C30164105F3AB935C07CDE245B79F51CD5F3D。query-api.ps1 成功查询 GameItem.GetTagReadonly；所有脚本语法解析与 UTF8 BOM 检查通过。

本机游戏目录从 Steam 库配置确认位于 E:\SteamLibrary\steamapps\common\Probably Stolen，已写入忽略的 GameRoot.local.txt；游戏程序集 SHA256 为 725CB999D019DFF1FF31BED353C7F9BB8D81A7605A15DE1F80F5A3A6CF7B1D05。首次构建因沙箱无法读取用户 NuGet.Config 失败，标准构建与只读查询经权限复核后重试成功。

未新增或运行测试、部署、打包、上传、启动游戏、操作材料或修改存档/订阅缓存。未提交或推送 Git。离线 PASS 仅验证骨架与工具链，不代表图标游戏内验收。
