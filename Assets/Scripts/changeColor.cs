using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class changeColor : MonoBehaviour
{
    public GameObject cube;

    public TMP_Dropdown dropdown;
    
    // Start is called before the first frame update
    void Start()
    {
    }

    // Update is called once per frame
    void Update()
    {
        if (dropdown.options[dropdown.value].text == "Blue")
        {
            cube.GetComponent<Renderer>().material.color = Color.blue;
        }
        else if (dropdown.options[dropdown.value].text == "Red")
        {
            cube.GetComponent<Renderer>().material.color = Color.red;
        }
        if (dropdown.options[dropdown.value].text == "Green")
        {
            cube.GetComponent<Renderer>().material.color = Color.green;
        }
    }
}
