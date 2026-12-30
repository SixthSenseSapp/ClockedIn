using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FlipChecker : MonoBehaviour
{
    public Vector3 targetPosition = new Vector3(-3f, 1.1f, -17f);
    private Rigidbody rb;
    public ParticleSystem particleEffect;
    public Vector3 startPosition;
    public float delayTime = 2.0f;
    
    public GameObject textGameObject;
    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        textGameObject.SetActive(false);
    }

    void Respawn()
    {
        rb.freezeRotation = true;
        transform.position = startPosition;
        transform.localEulerAngles = new Vector3(0, 0, 0);
        rb.freezeRotation = false;
        textGameObject.SetActive(false);
    }

    
    // Update is called once per frame
    void Update()
    {
        float localZRotation = transform.localEulerAngles.z;
        Debug.Log("Local Z Rotation: " + localZRotation);
        targetPosition = new Vector3(transform.position.x, transform.position.y, transform.position.z);

        if (localZRotation > 250 && localZRotation < 270)
        {
            PlayEffect();
            
        }

        if (localZRotation > 80 && localZRotation < 100)
        {
            PlayEffect();
           
                
        }
    }
    public void PlayEffect()
    {
        if (particleEffect != null)
        {
            particleEffect.Play();
            textGameObject.SetActive(true);
            Invoke(nameof(Respawn), delayTime);
        }
    }
}
