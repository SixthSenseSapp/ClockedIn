using UnityEngine;
using System.Collections;
public class spawnObjects : MonoBehaviour
{
    public GameObject prefab;
    public float delaySeconds = 3f;
    public float maxDistance = 1f;
    public float verticalOffset = 1.0f;
    private bool canSpawn = true;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetMouseButton(0) && canSpawn)
        {
            StartCoroutine(SpawnAfterDelay());
        }
    }


    IEnumerator SpawnAfterDelay()
    {
        canSpawn = false;

        yield return new WaitForSeconds(delaySeconds);
        
        Ray ray = Camera.main.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0));
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, maxDistance))
            {
                Vector3 spawnPos = hit.point + new Vector3(0, verticalOffset, 0);

                Instantiate(prefab, spawnPos, Quaternion.identity);

                yield return new WaitForSeconds(delaySeconds);
            }
        canSpawn = true;


        
    }

        
}

