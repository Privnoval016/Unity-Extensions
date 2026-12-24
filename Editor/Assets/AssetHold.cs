using System;
using System.Collections.Generic;
using Object = UnityEngine.Object;

namespace Extensions.EditorTools
{
    /**
     * <summary>
     * Keeps assets loaded while a long Editor operation works on them. Unity unloads assets nothing holds (as a scene
     * closes, on <c>UnloadUnusedAssets</c>) and doesn't count a method's own variables as holding them, so an asset an
     * operation is halfway through can be destroyed under it. Hold what it works on for as long as it runs:
     * <c>using var held = new AssetHold(plan, technique);</c> Whatever those assets reference stays loaded with them.
     * </summary>
     */
    public sealed class AssetHold : IDisposable
    {
        /** <summary>Every hold not yet let go: a static, which Unity does count.</summary> */
        private static readonly HashSet<AssetHold> Live = new();

        private readonly List<Object> _assets = new();

        /** <summary>Holds <paramref name="assets" />; null ones are left out.</summary> */
        public AssetHold(params Object[] assets)
        {
            foreach (var asset in assets) Add(asset);
            Live.Add(this);
        }

        /** <summary>Holds <paramref name="asset" /> too; nothing for null.</summary> */
        public void Add(Object asset)
        {
            if (asset != null) _assets.Add(asset);
        }

        /** <summary>Lets go of everything held.</summary> */
        public void Dispose()
        {
            Live.Remove(this);
            _assets.Clear();
        }
    }
}
