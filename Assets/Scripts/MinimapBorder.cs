using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Camera))]
public class MinimapBorder : MonoBehaviour
{
    [Header("Border Settings")]
    [Tooltip("Width of the border in pixels.")]
    [SerializeField] private float borderWidth = 5f;
    [Tooltip("Color of the border.")]
    [SerializeField] private Color borderColor = Color.white;
    [Tooltip("Resolution of the minimap texture.")]
    [SerializeField] private int textureResolution = 512;
    [Tooltip("If true, attempts to find an existing Canvas. If false, creates a new one.")]
    [SerializeField] private bool useExistingCanvas = true;

    private Camera _miniCamera;
    private RenderTexture _renderTexture;
    private Image _borderImage;
    private RawImage _rawImage;

    void Start()
    {
        _miniCamera = GetComponent<Camera>();
        SetupMinimapUI();
    }

    void SetupMinimapUI()
    {
        // 1. Capture current viewport rect (Where the user placed the camera on screen)
        // We use this to position our UI element in the exact same spot.
        Rect viewportRect = _miniCamera.rect;

        // 2. Create RenderTexture
        if (_miniCamera.targetTexture != null)
        {
            _renderTexture = _miniCamera.targetTexture;
        }
        else
        {
            // FIX: Calculate aspect ratio from the screen viewport to prevent distortion
            float rectWidth = Screen.width * viewportRect.width;
            float rectHeight = Screen.height * viewportRect.height;
            float aspect = (rectHeight > 0) ? rectWidth / rectHeight : 1f;

            // Adjust RT width to match the screen aspect ratio
            int rtHeight = textureResolution;
            int rtWidth = Mathf.RoundToInt(textureResolution * aspect);

            _renderTexture = new RenderTexture(rtWidth, rtHeight, 16);
            _miniCamera.targetTexture = _renderTexture;
        }

        // IMPORTANT: Reset camera rect to full so it draws to the entire texture
        _miniCamera.rect = new Rect(0, 0, 1, 1);

        // 3. Find or Create Canvas
        Canvas canvas = null;
        
        // Try to find a ScreenSpaceOverlay canvas specifically, to avoid WorldSpace canvases
        if (useExistingCanvas)
        {
            Canvas[] allCanvases = FindObjectsByType<Canvas>(FindObjectsSortMode.None);
            foreach (var c in allCanvases)
            {
                if (c.renderMode == RenderMode.ScreenSpaceOverlay && c.gameObject.activeInHierarchy)
                {
                    canvas = c;
                    break;
                }
            }
        }

        if (canvas == null)
        {
            GameObject canvasObj = new GameObject("MinimapCanvas");
            // Set layer to UI
            int uiLayer = LayerMask.NameToLayer("UI");
            if (uiLayer > -1) canvasObj.layer = uiLayer;
            
            canvas = canvasObj.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 100; // Ensure it's on top of most things
            
            CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            
            canvasObj.AddComponent<GraphicRaycaster>();
        }

        // 4. Create Border (Background)
        GameObject borderObj = new GameObject("MinimapBorder");
        // Set layer to UI
        int layerUI = LayerMask.NameToLayer("UI");
        if (layerUI > -1) borderObj.layer = layerUI;
        
        borderObj.transform.SetParent(canvas.transform, false);
        // Ensure it draws on top of other UI elements in the same canvas
        borderObj.transform.SetAsLastSibling(); 
        
        _borderImage = borderObj.AddComponent<Image>();
        _borderImage.color = borderColor;

        // Position Border using Anchors to match the original Viewport Rect
        // Viewport Rect is 0-1. Anchors are 0-1. Perfect match.
        RectTransform borderRect = _borderImage.rectTransform;
        borderRect.anchorMin = viewportRect.min;
        borderRect.anchorMax = viewportRect.max;
        borderRect.offsetMin = Vector2.zero;
        borderRect.offsetMax = Vector2.zero;

        // 5. Create RawImage (The Map Display)
        GameObject rawImageObj = new GameObject("MinimapImage");
        if (layerUI > -1) rawImageObj.layer = layerUI;
        
        rawImageObj.transform.SetParent(borderObj.transform, false);
        
        _rawImage = rawImageObj.AddComponent<RawImage>();
        _rawImage.texture = _renderTexture;

        // Inset RawImage by borderWidth to reveal the border
        RectTransform rawRect = _rawImage.rectTransform;
        rawRect.anchorMin = Vector2.zero;
        rawRect.anchorMax = Vector2.one;
        
        // Positive offsetMin moves Right/Up. Negative offsetMax moves Left/Down.
        rawRect.offsetMin = new Vector2(borderWidth, borderWidth);
        rawRect.offsetMax = new Vector2(-borderWidth, -borderWidth);
    }
    
    void OnDestroy()
    {
        // Clean up RT if we created it
        if (_renderTexture != null && _miniCamera != null && _miniCamera.targetTexture == _renderTexture)
        {
            _miniCamera.targetTexture = null;
            _renderTexture.Release();
        }
    }
}
