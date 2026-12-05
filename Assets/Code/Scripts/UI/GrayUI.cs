using UnityEngine;
using UnityEngine.UI;

public static class GrayUI
{
    private static Material mat;
    private static bool loaded;

    public static void Apply(Image img, bool gray)
    {
        if (img == null) return;

        if (!loaded) { mat = Resources.Load<Material>("UIGrayscale"); loaded = true; }

        if (mat != null) img.material = gray ? mat : null;   // null restores the default UI material
        else img.color = gray ? new Color(0.5f, 0.5f, 0.5f, 1f) : Color.white;  // fallback: darkened tint
    }
}