using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GlobalAmmo : MonoBehaviour
{
    public static int boomstickAmmoCount;
    public static int maxAmmo;

    [SerializeField] private int startingAmmo = 10;
    [SerializeField] private int maxAmmoSetting = 30;
    [SerializeField] GameObject ammoDisplay;

    private TMPro.TextMeshProUGUI display;

    void Awake()
    {
        boomstickAmmoCount = startingAmmo;
        maxAmmo = maxAmmoSetting;
        display = ammoDisplay.GetComponent<TMPro.TextMeshProUGUI>();
    }

    void Update()
    {
        display.text = "" + boomstickAmmoCount + "/" + maxAmmo;
    }
}