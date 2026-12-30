using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Elevator : MonoBehaviour
{
    public float height;
    public float max_height = 0;
    public float moveSpeed = 1;

    public Transform childTransformOne;
    public Transform childTransformTwo;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
        Vector3 currentPosition = transform.position;

        float newY = currentPosition.y + (Time.deltaTime * moveSpeed);

        Vector3 newPosition = new Vector3(currentPosition.x, newY, currentPosition.z);

        height = currentPosition.y;

        if (height < max_height)
            {
            transform.position = newPosition;
            }   
            
        if (height >= max_height)
        {
            if (childTransformOne.position.x < 3.3)
            {
                childTransformOne.position = new Vector3(childTransformOne.position.x + 1f * Time.deltaTime, childTransformOne.position.y, childTransformOne.position.z);
            }

            if (childTransformTwo.position.x > -3)
            {
                childTransformTwo.position = new Vector3(childTransformTwo.position.x - 1f * Time.deltaTime, childTransformTwo.position.y, childTransformTwo.position.z);
            }
            
        }
    }
}
