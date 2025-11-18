using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class Target : MonoBehaviour
{
    public TMP_InputField inputX;
    public TMP_InputField inputY;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void SetDestination()
    {
        float newX = float.Parse(inputX.text);
        float newY = float.Parse(inputY.text);
        transform.position = new Vector2(newX, newY);
    }
}
