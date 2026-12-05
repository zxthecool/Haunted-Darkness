using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class crackedWall : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if(other.tag == "Explode")
        {
            Destroy(gameObject);
        }
    }
}
