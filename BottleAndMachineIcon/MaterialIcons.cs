using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

namespace BottleAndMachineIcon
{
    internal static partial class IconRuntime
    {
        sealed class MaterialIconKind
        {
            public string Atlas, SpriteName;
            public string[] Liquids;
            public Sprite Sprite;
            public MaterialIconKind(string atlas, string sprite, params string[] liquids)
            { Atlas = atlas; SpriteName = sprite; Liquids = liquids; }
        }

        const string PlantAtlas = "Items/items_hydroponic_plant", MedicalAtlas = "Items/items_medical";
        const int UnknownMaterialIndex = 7;
        const int UnknownMaterialMask = 1 << UnknownMaterialIndex;
        const string ExpansionId = "vanilla_chem_ext";
        const int CrackineMask = 1 << (UnknownMaterialIndex + 2), LargeCrackineMask = 1 << (UnknownMaterialIndex + 7);
        const int WineMask = 1 << (UnknownMaterialIndex + 8), BeerMask = 1 << (UnknownMaterialIndex + 9);
        const int ChlorineTabletsMask = 1 << (UnknownMaterialIndex + 10);
        static LoadedMod expansion;
        // One entry per source route, including every confirmed intermediate stage.
        // Native HandleNomoreReaction converts dream_cap_extract into nomore.
        static readonly MaterialIconKind[] materialIconKinds = {
            new MaterialIconKind(PlantAtlas, "coffee_bean", "coffee_mush", "caffeine"),
            new MaterialIconKind(PlantAtlas, "dream_cap", "dream_cap_mush", "dream_cap_extract", "nomore"),
            new MaterialIconKind(PlantAtlas, "nightmare_cap", "nightmare_cap_mush", "nightmare_extract"),
            new MaterialIconKind(MedicalAtlas, "oxycodone_pill", "methylol", "fanta"),
            new MaterialIconKind(MedicalAtlas, "items_medical_12", "zyanide"),
            new MaterialIconKind(MedicalAtlas, "items_medical_15", "contraceptive"),
            new MaterialIconKind("Items/items_reload", "gun_powder", "black_powder"),
            new MaterialIconKind(null, null),
            new MaterialIconKind(ExpansionId, "dream_toxin_injector", "dream_toxin"),
            new MaterialIconKind(ExpansionId, "vce_crackine_vial", "vce_crackine_powder"),
            new MaterialIconKind(ExpansionId, "vce_incapacitant_vial", "vce_lantern_ester"),
            new MaterialIconKind(ExpansionId, "vce_antibiotic", "vce_cephalosporin"),
            new MaterialIconKind(ExpansionId, "vce_dynamite", "vce_tnt"),
            new MaterialIconKind(ExpansionId, "nc_pu_ampoule", "nc_plutonium"),
            new MaterialIconKind(ExpansionId, "vce_crackine_vial_l"),
            new MaterialIconKind("Items/items_winemaking", "wine_bottle"),
            new MaterialIconKind(ExpansionId, "ia_beer_keg"),
            new MaterialIconKind("Items/items_amenities", "water_tablet_container")
        };
        // Background components never create a source route or an unknown-material badge.
        static readonly HashSet<string> nonMaterialLiquids = new HashSet<string>(StringComparer.Ordinal) {
            "water", "alcohol", "acid", "base", "reducing_agent", "stabilizing_agent",
            "chlorine", "lipobond_agent", "heavy_metal", "microbe", "organic_waste",
            "mineral", "chemical_contaminant", "physical_contaminant", "microplastic",
            "debris", "plant_matter", "protein", "fat", "starch", "sugar"
        };
        static readonly HashSet<string> knownMaterialLiquids = new HashSet<string>(
            materialIconKinds.Take(UnknownMaterialIndex).SelectMany(kind => kind.Liquids), StringComparer.Ordinal);
        static Texture2D unknownMaterialTexture;

        sealed class BottleMaterialIcons
        {
            public GameItemElement Item;
            public int Mask;
            public readonly List<TreeNodeRender> Main = new List<TreeNodeRender>(), Drag = new List<TreeNodeRender>();
        }
        static readonly Dictionary<GameItemElement, BottleMaterialIcons> bottleMaterialIcons = new Dictionary<GameItemElement, BottleMaterialIcons>();
        static readonly Dictionary<GameItemElement, BottleMaterialIcons> machineMaterialIcons = new Dictionary<GameItemElement, BottleMaterialIcons>();
        static readonly Dictionary<Transform, bool> activeMaterialMasks = new Dictionary<Transform, bool>();
        static readonly Vector3[] materialIconCorners = new Vector3[4];
        static float nextMaterialIconScan;

        // Native batch transfers write state with skipValidate=true. GetTagReadonly reads
        // modifiedState, which can still describe the previous contents. Never mutate either here.
        static int LiveLiquidAmount(GameItem item, string id)
        {
            if (item?.state?.dict == null) return 0;
            return item.state.dict.TryGetValue(Liquid.GetCurrentPartFromId(id), out var tag) ? Math.Max(0, tag.GetInt()) : 0;
        }
        static bool HasLiveLiquid(GameItem item)
        {
            foreach (var liquid in Liquid.Liquids)
                if (LiveLiquidAmount(item, liquid.identifier) > 0) return true;
            return false;
        }
        static bool HasExpansion => expansion != null && expansion.IsEnabled;

        static int MaterialMask(GameItem item)
        {
            if (item == null || !item.IsTag(WaterHelper.LIQUID_CONTAINER_TAG)) return 0;
            int mask = 0;
            int routeLimit = HasExpansion ? materialIconKinds.Length : UnknownMaterialIndex;
            for (int i = 0; i < routeLimit; i++)
                foreach (var id in materialIconKinds[i].Liquids)
                {
                    if (LiveLiquidAmount(item, id) == 0) continue;
                    // No verified cross-route combination has a unique product yet.
                    if (mask != 0) return 0;
                    mask = 1 << i;
                    break;
                }
            if (mask != 0) return mask;
            // Unmapped material is not another *known* route. Only use '?' when no
            // known route is present; ordinary solvents, nutrients and dirt are excluded.
            foreach (var liquid in Liquid.Liquids)
                if (!knownMaterialLiquids.Contains(liquid.identifier) && !nonMaterialLiquids.Contains(liquid.identifier)
                    && LiveLiquidAmount(item, liquid.identifier) > 0) return UnknownMaterialMask;
            return 0;
        }

        static Sprite MaterialSprite(int index)
        {
            var kind = materialIconKinds[index];
            if (kind.Atlas == ExpansionId)
                return HasExpansion && expansion.Sprites.TryGetValue(kind.SpriteName, out var sprite) ? sprite : null;
            if (kind.Sprite == null)
            {
                if (index != UnknownMaterialIndex)
                    kind.Sprite = RenderHandler.TryLoadFromAtlas(kind.Atlas, kind.SpriteName);
                else
                {
                    // Own pixel glyph, with a dark outline for light native containers.
                    // Uses the same icon rectangle and geometry as native atlas sprites.
                    string[] glyph = { "01110", "11011", "00011", "00110", "00100", "00000", "00100" };
                    const int width = 7, height = 9;
                    var pixels = new Color[width * height];
                    for (int y = 0; y < glyph.Length; y++)
                    for (int x = 0; x < glyph[y].Length; x++)
                    {
                        if (glyph[y][x] != '1') continue;
                        int px = x + 1, py = height - y - 2;
                        for (int dy = -1; dy <= 1; dy++)
                        for (int dx = -1; dx <= 1; dx++) pixels[(py + dy) * width + px + dx] = Color.black;
                    }
                    for (int y = 0; y < glyph.Length; y++)
                    for (int x = 0; x < glyph[y].Length; x++)
                        if (glyph[y][x] == '1') pixels[(height - y - 2) * width + x + 1] = Color.white;
                    unknownMaterialTexture = new Texture2D(width, height, TextureFormat.RGBA32, false);
                    unknownMaterialTexture.filterMode = FilterMode.Point;
                    unknownMaterialTexture.SetPixels(pixels);
                    unknownMaterialTexture.Apply(false, true);
                    kind.Sprite = Sprite.Create(unknownMaterialTexture, new Rect(0, 0, width, height), new Vector2(0.5f, 0.5f));
                }
            }
            return kind.Sprite;
        }

        static TreeNodeRender MaterialNode(List<TreeNodeRender> nodes, int index, TreeNodeRender parent)
        {
            while (nodes.Count <= index) nodes.Add(null);
            var node = nodes[index];
            if (node == null)
            {
                node = TreeNodeRender.Instantiate().SetParent(parent);
                node.gameObject.name = "BottleAndMachineIcon.MaterialIcon";
                node.image.raycastTarget = false;
                node.image.type = Image.Type.Simple;
                node.image.preserveAspect = true;
                var rect = node.rectTransform;
                rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0.5f, 0.5f);
                nodes[index] = node;
            }
            else if (node.parent != parent) node.SetParent(parent);
            return node;
        }

        static void MaterialBounds(RectTransform rect, Transform parent, out Vector2 min, out Vector2 max)
        {
            rect.GetWorldCorners(materialIconCorners);
            min = max = parent.InverseTransformPoint(materialIconCorners[0]);
            for (int i = 1; i < materialIconCorners.Length; i++)
            {
                Vector2 point = parent.InverseTransformPoint(materialIconCorners[i]);
                min = Vector2.Min(min, point); max = Vector2.Max(max, point);
            }
        }

        static void HideMaterialNodes(List<TreeNodeRender> nodes)
        {
            foreach (var node in nodes) if (node != null) node.image.enabled = false;
        }

        static void DrawMaterialIcons(BottleMaterialIcons icons, bool dragging, bool machine)
        {
            var item = icons.Item;
            var parent = dragging ? item.fakeMiddle : item.middle;
            var background = dragging ? item.fakeBackground : item.background;
            var nodes = dragging ? icons.Drag : icons.Main;
            var image = background == null ? null : background.image;
            if (parent == null || image == null || !image.isActiveAndEnabled)
            {
                HideMaterialNodes(nodes);
                return;
            }
            int count = 0;
            for (int i = 0; i < materialIconKinds.Length; i++) if ((icons.Mask & (1 << i)) != 0) count++;
            if (count == 0) return;
            // Slots scale/center the native image independently of the inventory grid.
            // Use its actual rendered bounds, including rotation/flip, in the unrotated overlay parent.
            MaterialBounds(background.rectTransform, parent.rectTransform, out var min, out var max);
            for (Transform ancestor = background.rectTransform.parent; ancestor != null; ancestor = ancestor.parent)
            {
                if (!activeMaterialMasks.TryGetValue(ancestor, out bool clips))
                {
                    var rectMask = ancestor.GetComponent<RectMask2D>();
                    var mask = ancestor.GetComponent<Mask>();
                    clips = (rectMask != null && rectMask.isActiveAndEnabled) || (mask != null && mask.isActiveAndEnabled);
                    activeMaterialMasks.Add(ancestor, clips);
                }
                if (!clips) continue;
                MaterialBounds((RectTransform)ancestor, parent.rectTransform, out var clipMin, out var clipMax);
                min = Vector2.Max(min, clipMin); max = Vector2.Min(max, clipMax);
            }
            float width = max.x - min.x, height = max.y - min.y;
            if (width <= 4 || height <= 4) { HideMaterialNodes(nodes); return; }
            float grid = UISettings.current.gridSize;
            // Keep the original machine icon size at every anchor.
            float statusSpace = machine ? Mathf.Min(grid, width * 0.5f) : 0;
            float size = Mathf.Max(1, machine
                ? Mathf.Min(grid, height - 4, (width - 4 - statusSpace - (count - 1)) / count)
                : Mathf.Min(grid, width - 4, (height - 4 - (count - 1)) / count));
            float stackLength = count * size + count - 1;
            var center = (min + max) * 0.5f;
            if (machine)
            {
                float horizontalInset = 2 + stackLength * 0.5f;
                float verticalInset = 2 + size * 0.5f;
                center.x = Mathf.Lerp(min.x + horizontalInset, max.x - horizontalInset, machineAnchor.x);
                center.y = Mathf.Lerp(max.y - verticalInset, min.y + verticalInset, machineAnchor.y);
            }
            int row = 0;
            for (int i = 0; i < materialIconKinds.Length; i++)
            {
                if ((icons.Mask & (1 << i)) == 0) continue;
                var node = MaterialNode(nodes, row, parent);
                node.image.sprite = MaterialSprite(i);
                node.image.color = new Color(1, 1, 1, image.color.a);
                node.image.enabled = node.image.sprite != null;
                var rect = node.rectTransform;
                var dimensions = new Vector2(size, size);
                float offset = row * (size + 1) - (stackLength - size) * 0.5f;
                var position = machine
                    ? new Vector3(center.x + offset, center.y, 0)
                    : new Vector3(center.x, center.y - offset, 0);
                if (!rect.sizeDelta.Equals(dimensions)) rect.sizeDelta = dimensions;
                if (!rect.localPosition.Equals(position)) rect.localPosition = position;
                if (rect.GetSiblingIndex() != parent.rectTransform.childCount - 1) rect.SetAsLastSibling();
                row++;
            }
            for (int i = row; i < nodes.Count; i++) if (nodes[i] != null) nodes[i].image.enabled = false;
        }

        static void RemoveBottleMaterials(BottleMaterialIcons icons)
        {
            foreach (var node in icons.Main.Concat(icons.Drag))
                if (node != null) { node.image.enabled = false; UnityEngine.Object.Destroy(node.gameObject); }
        }

        static void ClearMaterialIcons()
        {
            foreach (var icons in bottleMaterialIcons.Values) RemoveBottleMaterials(icons);
            foreach (var icons in machineMaterialIcons.Values) RemoveBottleMaterials(icons);
            bottleMaterialIcons.Clear(); machineMaterialIcons.Clear(); nextMaterialIconScan = 0;
            activeMaterialMasks.Clear();
            expansion = null;
            // Atlas sprites belong to the game; only release our own fallback glyph.
            var unknown = materialIconKinds[UnknownMaterialIndex];
            if (unknown.Sprite != null) UnityEngine.Object.Destroy(unknown.Sprite);
            unknown.Sprite = null;
            if (unknownMaterialTexture != null) UnityEngine.Object.Destroy(unknownMaterialTexture);
            unknownMaterialTexture = null;
        }

        static int MachineMaterialMask(GameItemElement machine, GameItem pot, out int slotMask)
        {
            int mask = MaterialMask(pot);
            slotMask = 0;
            if (HasExpansion && machine.IsID("chem_finisher"))
            {
                const string recipeTag = "SELECTED_CHEM_ID_TAG";
                if (machine.IsTag(recipeTag))
                {
                    switch (machine.GetTagReadonly(recipeTag).GetString())
                    {
                        case "ia.blended_wine": return WineMask;
                        case "ia.beer_keg": return BeerMask;
                        case "vce_crackine_vial_l":
                            if (mask == CrackineMask) return slotMask = LargeCrackineMask;
                            break;
                        case "vce_chlorine_tablets":
                            if (pot != null && pot.IsID("vce_gas_canister") && pot.state?.dict != null
                                && pot.state.dict.TryGetValue("VCE_GAS_CL2_INT", out var chlorine) && chlorine.GetInt() > 0)
                                return slotMask = ChlorineTabletsMask;
                            break;
                    }
                }
            }
            // An empty remembered evaporator keeps its material marker so its assigned line is visible.
            if (mask == 0 && machine.IsID("evaporator") && (pot == null || !HasLiveLiquid(pot)))
            {
                // Read compatibility only: never create/update the assistant's assignment tag.
                string remembered = machine.GetTagReadonly("CHEMASSISTPLUS_EVAPORATOR_RECIPE_V1").GetString();
                switch (remembered)
                {
                    case "caffeine_pill": mask = 1; break;
                    case "dream_dust":
                    case "pink_alt_injector": mask = 2; break;
                    case "nightmare_dust": mask = 4; break;
                    case "fanta_pill": mask = 8; break;
                    case "zyanide_pill": mask = 16; break;
                    case "birth_control_pill": mask = 32; break;
                }
            }
            return mask;
        }

        static void RefreshMachineMaterials(GameItemElement machine, HashSet<GameItemElement> live,
            Dictionary<GameItem, int> slotMasks)
        {
            if (machine.IsDestroyed() || machine.isDebugMenu || machine.middle == null) return;
            var pot = ItemReader.WorkPot(machine, HasExpansion);
            int mask = MachineMaterialMask(machine, pot, out int slotMask);
            if (mask == 0) return;
            live.Add(machine);
            if (!machineMaterialIcons.TryGetValue(machine, out var icons))
                machineMaterialIcons.Add(machine, icons = new BottleMaterialIcons { Item = machine });
            icons.Mask = mask;
            if (slotMask != 0) slotMasks[pot] = slotMask;
        }

        static void TickMaterialIcons()
        {
            // Discover items and refresh contents together at a fixed cadence. Active machines
            // can change every frame, so a content change must not trigger a full inventory scan.
            if (Time.unscaledTime >= nextMaterialIconScan)
            {
                nextMaterialIconScan = Time.unscaledTime + 0.25f;
                expansion = ModLoader.Mods.Find(mod => mod?.IsEnabled == true && mod.Manifest?.ID == ExpansionId);
                var all = ItemReader.Scan();
                var liveBottles = new HashSet<GameItemElement>();
                var liveMachines = new HashSet<GameItemElement>();
                var slotMasks = new Dictionary<GameItem, int>();
                foreach (var item in all)
                    if (item is GameItemElement machine && item.IsTag("MACHINE"))
                        RefreshMachineMaterials(machine, liveMachines, slotMasks);
                foreach (var item in all)
                {
                    if (item is GameItemElement element && !element.IsDestroyed() && !item.isDebugMenu)
                    {
                        if (!slotMasks.TryGetValue(item, out int mask)) mask = MaterialMask(item);
                        if (mask != 0 && element.middle != null)
                        {
                            liveBottles.Add(element);
                            if (!bottleMaterialIcons.TryGetValue(element, out var icons))
                                bottleMaterialIcons.Add(element, icons = new BottleMaterialIcons { Item = element });
                            icons.Mask = mask;
                        }
                    }
                }
                foreach (var item in bottleMaterialIcons.Keys.Where(x => !liveBottles.Contains(x)).ToArray())
                { RemoveBottleMaterials(bottleMaterialIcons[item]); bottleMaterialIcons.Remove(item); }
                foreach (var item in machineMaterialIcons.Keys.Where(x => !liveMachines.Contains(x)).ToArray())
                { RemoveBottleMaterials(machineMaterialIcons[item]); machineMaterialIcons.Remove(item); }
            }
            // Mirror native real/drag visibility each frame, so moving a bottle leaves no ghost badge.
            foreach (var icons in bottleMaterialIcons.Values)
            {
                if (icons.Item.IsDestroyed()) continue;
                DrawMaterialIcons(icons, false, false); DrawMaterialIcons(icons, true, false);
            }
            foreach (var icons in machineMaterialIcons.Values)
            {
                if (icons.Item.IsDestroyed()) continue;
                DrawMaterialIcons(icons, false, true); DrawMaterialIcons(icons, true, true);
            }
            activeMaterialMasks.Clear();
        }
    }
}
