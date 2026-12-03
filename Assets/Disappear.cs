using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Disappear : MonoBehaviour
{
    public bool inactive;

    // Start is called before the first frame update
    void Start()
    {
        if(inactive){
            gameObject.SetActive(false);
        }
    }
}
