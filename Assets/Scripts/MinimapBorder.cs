using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Camera))]
public class MinimapBorder : MonoBehaviour
{
    [Header("Thiet lap vien minimap")]
    [Tooltip("Do rong cua vien tinh bang pixels.")]
    [SerializeField] private float borderWidth = 5f;
    [Tooltip("Mau vien minimap.")]
    [SerializeField] private Color borderColor = Color.white;
    [Tooltip("Do phan giai cua minimap texture.")]
    [SerializeField] private int textureResolution = 512;
    [Tooltip("Neu la true, thi se tim mot Canvas da ton tai. Neu la false, se tao mot Canvas moi.")]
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
        // 1. 'Capture' viewport rect hien tai (noi user dat camera tren man hinh)
        // Su dung thong tin nay de dat UI element vao cung vi tri chinh xac.
        Rect viewportRect = _miniCamera.rect;

        // 2. Tao RenderTexture
        if (_miniCamera.targetTexture != null)
        {
            _renderTexture = _miniCamera.targetTexture;
        }
        else
        {
            // Tinh toan ti le khung hinh tu viewport man hinh de tranh bien dang
            float rectWidth = Screen.width * viewportRect.width;
            float rectHeight = Screen.height * viewportRect.height;
            float aspect = (rectHeight > 0) ? rectWidth / rectHeight : 1f;

            // Dieu chinh chieu rong cua RT (RenderTexture) de phu hop ti le man hinh
            int rtHeight = textureResolution;
            int rtWidth = Mathf.RoundToInt(textureResolution * aspect);

            _renderTexture = new RenderTexture(rtWidth, rtHeight, 16);
            _miniCamera.targetTexture = _renderTexture;
        }

        // QUAN TRONG: Reset camera rect ve full de ve toan bo texture
        _miniCamera.rect = new Rect(0, 0, 1, 1);

        // 3. Tim hoac tao Canvas
        Canvas canvas = null;
        
        // Thu tim mot Canvas ScreenSpaceOverlay cu the, de tranh Canvas WorldSpace hoac ScreenSpaceCamera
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
            // Dat layer thanh UI
            int uiLayer = LayerMask.NameToLayer("UI");
            if (uiLayer > -1) canvasObj.layer = uiLayer;
            
            canvas = canvasObj.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 100; // Dam bao no o tren cung cua phan lon cac doi tuong UI khac trong canvas
            
            CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            
            canvasObj.AddComponent<GraphicRaycaster>();
        }

        // 4. Tao vien (nen) minimap
        GameObject borderObj = new GameObject("MinimapBorder");
        // Dat layer thanh UI
        int layerUI = LayerMask.NameToLayer("UI");
        if (layerUI > -1) borderObj.layer = layerUI;
        
        borderObj.transform.SetParent(canvas.transform, false);
        // Dam bao no o tren cung cua cac doi tuong UI khac trong cung mot canvas
        borderObj.transform.SetAsLastSibling(); 
        
        _borderImage = borderObj.AddComponent<Image>();
        _borderImage.color = borderColor;

        // Dat vi tri Border su dung Anchors de phu hop voi Viewport Rect goc
        // Viewport Rect la 0-1. Anchors cung la 0-1.
        RectTransform borderRect = _borderImage.rectTransform;
        borderRect.anchorMin = viewportRect.min;
        borderRect.anchorMax = viewportRect.max;
        borderRect.offsetMin = Vector2.zero;
        borderRect.offsetMax = Vector2.zero;

        // 5. Tao RawImage (Man hinh hien thi ban do)
        GameObject rawImageObj = new GameObject("MinimapImage");
        if (layerUI > -1) rawImageObj.layer = layerUI;
        
        rawImageObj.transform.SetParent(borderObj.transform, false);
        
        _rawImage = rawImageObj.AddComponent<RawImage>();
        _rawImage.texture = _renderTexture;

        // Chen RawImage vao trong border voi khoang cach borderWidth de hien thi vien
        RectTransform rawRect = _rawImage.rectTransform;
        rawRect.anchorMin = Vector2.zero;
        rawRect.anchorMax = Vector2.one;
        
        // offsetMin co gia tri duong thi di chuyen Right/Up. Negative offsetMax thi di chuyen Left/Down.
        rawRect.offsetMin = new Vector2(borderWidth, borderWidth);
        rawRect.offsetMax = new Vector2(-borderWidth, -borderWidth);
    }
    
    void OnDestroy()
    {
        // Don dep RT neu da tao ra no
        if (_renderTexture != null && _miniCamera != null && _miniCamera.targetTexture == _renderTexture)
        {
            _miniCamera.targetTexture = null;
            _renderTexture.Release();
        }
    }
}
