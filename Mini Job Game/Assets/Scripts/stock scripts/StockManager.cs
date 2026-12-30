using UnityEngine;
using TMPro;
using System.Collections.Generic;

public class StockManager : MonoBehaviour
{
    [Header("UI Displays")]
    public TextMeshProUGUI priceDisplay;
    public TextMeshProUGUI cashDisplay;
    public TextMeshProUGUI sharesDisplay;

    [Header("Stock Settings")]
    public float currentPrice = 100.00f;
    public float volatility = 0.02f; 
    public float updateInterval = 1.0f;

    [Header("Player Portfolio")]
    public float playerCash = 1000.00f;
    public int sharesOwned = 0;

    [Header("Graph Settings")]
    public LineRenderer lineRenderer;
    public int maxPoints = 30;
    public float spacing = 0.5f;
    public float graphHeightMultiplier = 0.0005f;
    private List<float> priceHistory = new List<float>();

    [Header("Chaotic Settings")]
    public float maxSwing = 0.5f; // Up to 50% change per update
    public float shockChance = 0.1f; // 10% chance for a massive crash or boom

    void Start()
    {
        UpdateUI();
        InvokeRepeating("UpdatePrice", 0, updateInterval);
        
        if (lineRenderer != null)
            lineRenderer.positionCount = 0;
    }

    void UpdatePrice()
    {
        // 1. Regular wild fluctuation
        float changePercent = Random.Range(-maxSwing, maxSwing);
        
        // 2. "Market Shock" - Occasionally multiply or divide the price massively
        if (Random.value < shockChance)
        {
            // Randomly choose between a 2x boom or a 0.5x crash
            float shockFactor = Random.Range(0.5f, 2.0f);
            currentPrice *= shockFactor;
        }
        else
        {
            currentPrice += currentPrice * changePercent;
        }

        // Prevent price from becoming $0
        if (currentPrice < 1.0f) currentPrice = Random.Range(5f, 15f);

        UpdateUI();
        DrawGraph();
    }

    // --- THESE ARE THE BUTTON FUNCTIONS ---
    
    public void PerformBuy()
    {
        if (playerCash >= currentPrice)
        {
            playerCash -= currentPrice;
            sharesOwned++;
            UpdateUI();
        }
    }

    public void PerformSell()
    {
        if (sharesOwned > 0)
        {
            playerCash += currentPrice;
            sharesOwned--;
            UpdateUI();
        }
    }

    // ---------------------------------------

    public void UpdateUI()
    {
        if (priceDisplay != null) priceDisplay.text = "Stock Price: $" + currentPrice.ToString("F2");
        if (cashDisplay != null) cashDisplay.text = "Cash: $" + playerCash.ToString("F2");
        if (sharesDisplay != null) sharesDisplay.text = "Shares: " + sharesOwned;
    }

    void DrawGraph()
    {
        if (lineRenderer == null) return;

        lineRenderer.positionCount = priceHistory.Count;
        for (int i = 0; i < priceHistory.Count; i++)
        {
            // We subtract the 'i' from a total to make it "scroll"
            float xPos = i * spacing; 
            float yPos = priceHistory[i] * graphHeightMultiplier;
            
            lineRenderer.SetPosition(i, new Vector3(xPos, yPos, 0));
        }
    }
}
