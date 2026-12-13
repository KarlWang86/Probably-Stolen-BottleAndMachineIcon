using System;
using UnityEngine;

namespace BottleAndMachineIcon
{
    internal static partial class IconRuntime
    {
        static ModLog log;
        static GameObject pump;
        static PlayerStore store;
        static readonly string[] machinePositions = {
            "1 左上", "2 上中", "3 右上",
            "4 左中", "5 居中", "6 右中",
            "7 左下", "8 下中", "9 右下"
        };
        static Vector2 machineAnchor;
        internal static bool Enabled { get; private set; }

        internal static void Init(ModManifest manifest)
        {
            log = new ModLog(manifest);
            var position = ModConfig.For(manifest.ID).Define(
                "machineIconPosition", machinePositions[0], "图标位置", () => "机器本体图标位置",
                choices: machinePositions, requiresRestart: false);
            SetMachineAnchor(position.Value);
            position.OnChanged += SetMachineAnchor;
            log.Log("容器与机器图标 " + typeof(IconRuntime).Assembly.GetName().Version.ToString(3) + " 初始化。");
        }

        static void SetMachineAnchor(string position)
        {
            // Rows run from top to bottom. Unknown saved values use the original top-left anchor.
            int index = Math.Max(0, Array.IndexOf(machinePositions, position));
            machineAnchor = new Vector2((index % 3) * 0.5f, (index / 3) * 0.5f);
        }

        internal static void Enable()
        {
            if (Enabled) return;
            ResetSession();
            Enabled = true;
            ModHook.OnGameLoadedNormal += ResetSession;
            pump = new GameObject("BottleAndMachineIcon.Pump");
            UnityEngine.Object.DontDestroyOnLoad(pump);
            pump.AddComponent<IconPump>();
            log?.Log("已启用只读图标；请先停用其他模组的同类绘制，避免重复。");
        }

        internal static void Disable()
        {
            Enabled = false;
            ModHook.OnGameLoadedNormal -= ResetSession;
            ResetSession();
            if (pump != null) UnityEngine.Object.Destroy(pump);
            pump = null;
        }

        static void ResetSession()
        {
            ClearMaterialIcons();
            store = null;
        }

        internal static void Tick()
        {
            if (!Enabled) return;
            var current = PlayerStore.IsInstanceExist() ? PlayerStore.Instance : null;
            if (!ReferenceEquals(current, store))
            {
                ResetSession();
                store = current;
            }
            if (current != null) TickMaterialIcons();
        }

        internal static void Recover(Exception error)
        {
            ResetSession();
            Debug.LogWarning("[BottleAndMachineIcon] 图标刷新失败，稍后重试：" + error.Message);
        }
    }

    public sealed class IconPump : MonoBehaviour
    {
        float retryAt;
        // LateUpdate reads the native image's final transform/visibility for this frame.
        void LateUpdate()
        {
            if (!IconRuntime.Enabled || Time.unscaledTime < retryAt) return;
            try { IconRuntime.Tick(); }
            catch (Exception error)
            {
                retryAt = Time.unscaledTime + 5f;
                IconRuntime.Recover(error);
            }
        }
    }
}
