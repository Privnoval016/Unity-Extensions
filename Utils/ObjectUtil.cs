using UnityEngine;

namespace Extensions.Utils
{
    /** <summary>Helpers for Unity objects that work the same in play and in the Editor (previews, EditMode tests).</summary> */
    public static class ObjectUtil
    {
        /** <summary>Destroys <paramref name="target" /> at the end of the frame in play, and at once in the Editor, where the plain call is refused; nothing for null.</summary> */
        public static void Destroy(Object target)
        {
            if (target == null) return;

            if (Application.isPlaying) Object.Destroy(target);
            else Object.DestroyImmediate(target);
        }
    }
}
