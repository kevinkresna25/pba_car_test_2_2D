using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class Car : MonoBehaviour
{
    public TMP_InputField msText;
    public Transform target;
    float movespeed = 0.0f;

    // Start is called before the first frame update
    void Start()
    {
        movespeed = 0.0f;
    }

    // Update is called once per frame
    void Update()
    {
        float step = movespeed * Time.deltaTime;
        transform.position = Vector2.MoveTowards(transform.position, target.position, step);

        Vector3 targetDirection = target.position - transform.position;
        float angle = Mathf.Atan2(targetDirection.y, targetDirection.x) * Mathf.Rad2Deg;

        if (targetDirection.magnitude == 0)
        {
            movespeed = 0.0f;
        }
        else
        {
            transform.rotation = Quaternion.Euler(new Vector3(0, 0, angle));
        }
    }

    public void ChangeSpeed()
    {
        movespeed = float.Parse(msText.text);
    }
}
