using UnityEngine;
using System.Collections.Generic;

public class DoubleGunPowerManager : MonoBehaviour
{
    public static DoubleGunPowerManager Instance { get; private set; }

    public bool IsActive { get; private set; }

    [Header("UI References")]
    [Tooltip("Prefab containing PowerUpIcon script.")]
    [SerializeField] private GameObject uiPrefab;

    private PowerUpIcon uiInstance;

    // List sung se them khi activate DoubleGunPowerUp
    private List<GameObject> extraGuns = new List<GameObject>();

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    public void Enable()
    {
        if (IsActive) return;

        // 1. Tao UI neu can thiet
        if (uiInstance == null && uiPrefab != null && PowerUpTray.Instance != null)
        {
            GameObject obj = Instantiate(uiPrefab, PowerUpTray.Instance.transform);
            uiInstance = obj.GetComponent<PowerUpIcon>();
        }

        // 2. Kich hoat sung moi
        ActivateExtraGuns();

        // 3. Dat trang thai
        IsActive = true;

        // 4. Cap nhat UI
        if (uiInstance != null)
        {
            uiInstance.SetFillAmount(1f);
            uiInstance.SetFillColor(Color.white);
            uiInstance.SetFillAlpha(1f);
            uiInstance.SetBackgroundVisible(true);
        }
    }



    private void ActivateExtraGuns()
    {
        // Neu da co danh sach, chi can kich hoat lai
        if (extraGuns.Count > 0)
        {
            foreach (var gun in extraGuns)
            {
                if (gun != null) gun.SetActive(true);
            }
            return;
        }

        // Neu ko thi tim va kich hoat sung moi
        if (PlayerController.Instance != null && PlayerController.Instance.weaponsContainer != null)
        {
            // Lay tat ca cac script gun trong children (bao gom ca nhung gun bi an)
            PlayerGunGAM105[] allGuns = PlayerController.Instance.weaponsContainer.GetComponentsInChildren<PlayerGunGAM105>(true);

            foreach (var gun in allGuns)
            {
                // Neu sung hien tai bi an --> no la sung de them
                if (!gun.gameObject.activeSelf)
                {
                    gun.gameObject.SetActive(true);
                    extraGuns.Add(gun.gameObject);
                }
            }
        }
    }
}
