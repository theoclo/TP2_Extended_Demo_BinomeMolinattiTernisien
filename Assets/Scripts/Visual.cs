using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class Visual : MonoBehaviour
{
    
    public Canvas canvas;
    
    public TMP_Text text;

    // Start is called before the first frame update
    void Start()
    {
        canvas = GetComponent<Canvas>();
        canvas.enabled = false;
    }

    // Update is called once per frame
    void Update()
    {
        if (!canvas.enabled)
        {
            text.text = "";
        }
    }
    
    private void OnAfficher()
    {
        canvas.enabled = !canvas.enabled;
        text.text += "\n Bouton X appuyé";
    }

    private void OnSelect()
    {
        text.text += "\n Grip Button appuyé";
    }
}
