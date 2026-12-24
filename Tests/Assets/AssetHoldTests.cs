using Extensions.EditorTools;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Extensions.Tests
{
    /** <summary>An asset held stays loaded through an unload of everything unused; let go, it doesn't.</summary> */
    public sealed class AssetHoldTests
    {
        private const string Folder = "Assets/AssetHoldTestTemp";

        /** <summary>Before and after each test, so a run that died midway leaves nothing for the next to find.</summary> */
        [SetUp, TearDown]
        public void Clear() => AssetDatabase.DeleteAsset(Folder);

        private static TestIdentifiedAsset Saved(string name)
        {
            var asset = ScriptableObject.CreateInstance<TestIdentifiedAsset>();
            AssetDatabase.CreateAsset(asset, $"{AssetQuery.EnsureFolder(Folder)}/{name}.asset");
            AssetDatabase.SaveAssets();
            return asset;
        }

        [Test]
        public void AHeldAsset_OutlivesAnUnload_AndIsUnloadedOnceLetGo()
        {
            var asset = Saved("Held");

            using (new AssetHold(asset, null))
            {
                EditorUtility.UnloadUnusedAssetsImmediate();
                Assert.That(asset != null, Is.True, "held: still loaded");
            }

            EditorUtility.UnloadUnusedAssetsImmediate();
            Assert.That(asset == null, Is.True, "let go: a variable alone doesn't keep it");
        }

        [Test]
        public void AnAssetAddedLater_IsHeldToo()
        {
            var asset = Saved("Later");

            using var held = new AssetHold();
            held.Add(asset);
            EditorUtility.UnloadUnusedAssetsImmediate();

            Assert.That(asset != null, Is.True);
        }
    }
}
