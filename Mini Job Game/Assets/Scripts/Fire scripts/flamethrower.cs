using UnityEngine;

public class flamethrower : MonoBehaviour
{

    public ParticleSystem particleEffect;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            particleEffect.Play();
        }
        if (Input.GetMouseButtonUp(0))
        {
            particleEffect.Stop();
        }
    }

   
}
