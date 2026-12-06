using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class selectButtonNav : MonoBehaviour
{
    private Button thisButton;
    private bool noObjSelected;

    // Start is called before the first frame update
    void Start()
    {
        thisButton = GetComponent<Button>();
        thisButton.Select();
    }

    // Update is called once per frame
    void Update()
    {
        noObjSelected = EventSystem.current.currentSelectedGameObject == null;
        if (noObjSelected && Mathf.Abs(Input.GetAxis("Horizontal")) > .25 || noObjSelected && Mathf.Abs(Input.GetAxis("Vertical")) > .25)
        {
            thisButton.Select();
        }
    }
}
