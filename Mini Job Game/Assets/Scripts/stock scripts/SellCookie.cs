using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro; // 1. Add this at the top
public class SellCookie : MonoBehaviour {
   
    public GameObject textBox;
    public GameObject statusBox;

    public void ClickTheButton() {

        if (GlobalCookies.CookieCount == 0)
        {
            statusBox.GetComponent<TextMeshProUGUI>().text = "You don't have any stocks to sell!";
            statusBox.GetComponent<Animation>().Play("StatusAnim");
        }
        else
        {
            GlobalCookies.CookieCount -= 1;
            GlobalCash.CashCount += 1; 
        }

    }
    
}
