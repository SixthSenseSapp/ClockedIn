using UnityEngine;
using TMPro; // 1. Add this at the top

public class GlobalCash : MonoBehaviour {

    public static int CashCount;
    public TextMeshProUGUI cashDisplay; // 2. Change 'Text' to 'TextMeshProUGUI'

    void Update() {
        // 3. This stays mostly the same, but now talks to the TMP component
        cashDisplay.text = "$" + CashCount.ToString();
    }
}
