using UnityEngine;
using System.Collections.Generic;
using TMPro; // Assuming TextMeshPro for UI

public class Stonks_Game : MonoBehaviour
{
    public float playerMoney = 1000f;
    public TMP_Text moneyText;
    public TMP_Text stockText;

    public class Stock
    {
        public string name;
        public float price;
        public int owned;
        public Stock(string n, float p)
        {
            name = n;
            price = p;
            owned = 0;
        }
    }

    public List<Stock> stocks = new List<Stock>();

    void Start()
    {
        stocks.Add(new Stock("Apple", 150f));
        stocks.Add(new Stock("Google", 2800f));
        stocks.Add(new Stock("Tesla", 200f));
        UpdateUI();
    }

    void Update()
    {
        // Simulate price changes every second
        if (Time.time % 1 < Time.deltaTime)
        {
            foreach (var stock in stocks)
            {
                stock.price += Random.Range(-5f, 5f);
                stock.price = Mathf.Max(0, stock.price);
            }
            UpdateUI();
        }

        // Input for buying/selling
        if (Input.GetKeyDown(KeyCode.Alpha1)) BuyStock(0);
        if (Input.GetKeyDown(KeyCode.Alpha2)) BuyStock(1);
        if (Input.GetKeyDown(KeyCode.Alpha3)) BuyStock(2);
        if (Input.GetKeyDown(KeyCode.Q)) SellStock(0);
        if (Input.GetKeyDown(KeyCode.W)) SellStock(1);
        if (Input.GetKeyDown(KeyCode.E)) SellStock(2);
    }

    void BuyStock(int index)
    {
        if (index < stocks.Count && playerMoney >= stocks[index].price)
        {
            playerMoney -= stocks[index].price;
            stocks[index].owned++;
            UpdateUI();
        }
    }

    void SellStock(int index)
    {
        if (index < stocks.Count && stocks[index].owned > 0)
        {
            playerMoney += stocks[index].price;
            stocks[index].owned--;
            UpdateUI();
        }
    }

    void UpdateUI()
    {
        if (moneyText != null) moneyText.text = $"Money: ${playerMoney:F2}";
        if (stockText != null)
        {
            stockText.text = "";
            for (int i = 0; i < stocks.Count; i++)
            {
                stockText.text += $"{stocks[i].name}: ${stocks[i].price:F2} (Owned: {stocks[i].owned})\n";
            }
        }
    }
}
