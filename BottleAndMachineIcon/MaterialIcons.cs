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
        const int UnknownMaterialIndex = 6;
        const int UnknownMaterialMask = 1 << UnknownMaterialIndex;
        const string ExpansionId = "vanilla_chem_ext";
        const int CrackineMask = 1 << 8, LargeCrackineMask = 1 << 13;
        const int WineMask = 1 << 14, BeerMask = 1 << 15, ChlorineTabletsMask = 1 << 16;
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
            public GameItem WorkPot;
            public int Mask;
            public int SlotMask;
            public readonly List<TreeNodeRender> Main = new List<TreeNodeRender>(), Drag = new List<TreeNodeRender>();
        }
        static readonly Dictionary<GameItemElement, BottleMaterialIcons> bottleMaterialIcons = new Dictionary<GameItemElement, BottleMaterialIcons>();
        static readonly Dictionary<GameItemElement, BottleMaterialIcons> machineMaterialIcons = new Dictionary<GameItemElement, BottleMaterialIcons>();
        static readonly Vector3[] materialIconCorners = new Vector3[4];
        static float nextMaterialIconScan;

        // Native batch transfers write state with skipValidate=true. GetTagReadonly reads
        // modifiedState, which can still describe the previous contents. Never mutate either here.
        static int LiveLiquidAmount(GameItem item, string id)
        {
            if (item?.state?.dict == null) return 0;
            return item.state.dict.TryGetValue(Liquid.GetCurrentPartFromId(id), out var tag) ? Math.Max(0, tag.GetInt()) : 0;
        }
        static long LiveLiquidVolume(GameItem item) => Liquid.Liquids.Sum(x => (long)LiveLiquidAmount(item, x.identifier));
        static bool HasExpansion => expansion != null && expansion.IsEnabled;

        static int MaterialMask(GameItem item)
        {
            if (item == null || !item.IsTag(WaterHelper.LIQUID_CONTAINER_TAG)) return 0;
            int mask = 0;
            int routeLimit = HasExpansion ? materialIconKinds.Length : UnknownMaterialIndex;
            for (int i = 0; i < routeLimit; i++)
                if (materialIconKinds[i].Liquids.Any(id => LiveLiquidAmount(item, id) > 0)) mask |= 1 << i;
            // No verified cross-route combination has a unique product yet. Keep the
            // whitelist empty rather than inferring a product from proportions/reagents.
            if ((mask & (mask - 1)) != 0) return 0;
            if (mask != 0) return mask;
            // Unmapped material is not another *known* route. Only use '?' when no
            // known route is present; ordinary solvents, nutrients and dirt are excluded.
            return Liquid.Liquids.Any(liquid => !knownMaterialLiquids.Contains(liquid.identifier)
                && !nonMaterialLiquids.Contains(liquid.identifier)
                && LiveLiquidAmount(item, liquid.identifier) > 0) ? UnknownMaterialMask : 0;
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
            if (parent == null || background == null || background.image == null)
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
                var rectMask = ancestor.GetComponent<RectMask2D>();
                var mask = ancestor.GetComponent<Mask>();
                if ((rectMask != null && rectMask.isActiveAndEnabled) || (mask != null && mask.isActiveAndEnabled))
                {
                    MaterialBounds((RectTransform)ancestor, parent.rectTransform, out var clipMin, out var clipMax);
                    min = Vector2.Max(min, clipMin); max = Vector2.Min(max, clipMax);
                }
            }
            float width = max.x - min.x, height = max.y - min.y;
            if (width <= 4 || height <= 4) { HideMaterialNodes(nodes); return; }
            float grid = UISettings.current.gridSize;
            // Leave one cell (at most half the width) at the machine's top-right for status mods.
            float statusSpace = machine ? Mathf.Min(grid, width * 0.5f) : 0;
            float size = Mathf.Max(1, machine
                ? Mathf.Min(grid, height - 4, (width - 4 - statusSpace - (count - 1)) / count)
                : Mathf.Min(grid, width - 4, (height - 4 - (count - 1)) / count));
            float stackHeight = count * size + count - 1;
            var center = (min + max) * 0.5f;
            int row = 0;
            for (int i = 0; i < materialIconKinds.Length; i++)
            {
                if ((icons.Mask & (1 << i)) == 0) continue;
                var node = MaterialNode(nodes, row, parent);
                node.image.sprite = MaterialSprite(i);
                node.image.color = new Color(1, 1, 1, background.image.color.a);
                node.image.enabled = background.image.enabled && node.image.sprite != null;
                node.rectTransform.sizeDelta = new Vector2(size, size);
                node.rectTransform.localPosition = machine
                    ? new Vector3(min.x + 2 + size * 0.5f + row * (size + 1), max.y - 2 - size * 0.5f, 0)
                    : new Vector3(center.x, center.y + stackHeight * 0.5f - size * 0.5f - row * (size + 1), 0);
                node.rectTransform.SetAsLastSibling();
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
            if (mask == 0 && machine.IsID("evaporator") && (pot == null || LiveLiquidVolume(pot) == 0))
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
            machineMaterialIcons.TryGetValue(machine, out var icons);
            if (mask == 0) return;
            live.Add(machine);
            if (icons == null) machineMaterialIcons.Add(machine, icons = new BottleMaterialIcons { Item = machine });
            icons.Mask = mask;
            icons.WorkPot = pot;
            icons.SlotMask = slotMask;
            if (slotMask != 0) slotMasks[pot] = slotMask;
        }

        static void TickMaterialIcons()
        {
            if (!PlayerStore.IsInstanceExist())
            {
                if (bottleMaterialIcons.Count > 0 || machineMaterialIcons.Count > 0) ClearMaterialIcons();
                return;
            }
            // Watch existing displays every frame, so swaps/composition changes do not wait
            // for periodic discovery. The scan also discovers previously empty/hidden bottles.
            foreach (var pair in bottleMaterialIcons)
                if (pair.Key.IsDestroyed() || (pair.Value.SlotMask == 0 && MaterialMask(pair.Key) != pair.Value.Mask))
                    nextMaterialIconScan = 0;
            foreach (var pair in machineMaterialIcons)
            {
                var pot = ItemReader.WorkPot(pair.Key, HasExpansion);
                if (pair.Key.IsDestroyed() || pot != pair.Value.WorkPot
                    || MachineMaterialMask(pair.Key, pot, out int slotMask) != pair.Value.Mask || slotMask != pair.Value.SlotMask)
                    nextMaterialIconScan = 0;
            }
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
                        int mask = MaterialMask(item);
                        if (slotMasks.TryGetValue(item, out int slotMask)) mask = slotMask;
                        if (mask != 0 && element.middle != null)
                        {
                            liveBottles.Add(element);
                            if (!bottleMaterialIcons.TryGetValue(element, out var icons))
                                bottleMaterialIcons.Add(element, icons = new BottleMaterialIcons { Item = element });
                            icons.Mask = mask;
                            icons.SlotMask = slotMask;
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
        }
    }
}
