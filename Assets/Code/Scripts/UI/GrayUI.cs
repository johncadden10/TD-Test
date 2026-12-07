using UnityEngine;
using UnityEngine.UI;

public static class GrayUI
{
    private static Material mat;
    private static bool warned;

    private static Material Mat
    {
        get
        {
            if (mat != null) return mat;

            mat = Resources.Load<Material>("UIGrayscale");

            if (mat == null)
            {
                Shader s = Shader.Find("UI/Grayscale");
                if (s != null) mat = new Material(s);
            }

            if (mat == null && !warned)
            {
                warned = true;
                Debug.LogError("GrayUI: no grayscale material. Save one as Assets/Resources/UIGrayscale.mat, using the UI/Grayscale shader.");
            }
            return mat;
        }
    }

    public static void Apply(Image img, bool gray)
    {
        if (img == null)
        {
            Debug.LogWarning("GrayUI.Apply: the Image field is not assigned.");
            return;
        }

        Material m = Mat;
        if (m != null) img.material = gray ? m : null;
        else img.color = gray ? new Color(0.5f, 0.5f, 0.5f) : Color.white;
    }

    // grays every Image under a root, skipping any with a NoGray component
    public static void ApplyAll(GameObject root, bool gray)
    {
        foreach (Image img in root.GetComponentsInChildren<Image>(true))
        {
            if (img.GetComponent<NoGray>() != null) continue;
            Apply(img, gray);
        }
    }
}