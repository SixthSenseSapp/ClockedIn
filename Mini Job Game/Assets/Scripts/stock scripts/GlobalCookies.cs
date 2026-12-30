using UnityEngine;
using TMPro; // 1. Add this at the top

public class GlobalCookies : MonoBehaviour {

    public static int CookieCount;
    public TextMeshProUGUI cookieDisplay; // 2. Change 'Text' to 'TextMeshProUGUI'

    void Update() {
        // 3. This stays mostly the same, but now talks to the TMP component
        cookieDisplay.text = "Stocks: " + CookieCount.ToString();
    }
}
