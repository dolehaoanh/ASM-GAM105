using UnityEngine;
using UnityEditor;
using TMPro;

public class FontDiagnostic : MonoBehaviour
{
#if UNITY_EDITOR
    [MenuItem("Debug/Find Missing Fonts")]
    public static void FindMissingFonts()
    {
        TMP_Text[] textComponents = FindObjectsByType<TMP_Text>(FindObjectsSortMode.None);
        int count = 0;
        foreach (var text in textComponents)
        {
            if (text.font == null)
            {
                Debug.LogError($"[Missing Font] GameObject: '{text.name}' (Parent: '{text.transform.parent?.name}') has no Font Asset assigned!", text.gameObject);
                count++;
            }
        }

        if (count == 0)
        {
            Debug.Log("No TextMeshPro components with missing fonts found in the current scene.");
        }
        else
        {
            Debug.LogWarning($"Found {count} components with missing fonts.");
        }
    }
#endif
}
