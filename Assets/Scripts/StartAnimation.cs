using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class StartAnimation : MonoBehaviour
{
    public Animator anim;
    public string triggerName = "Play";

    void Awake()
    {
        anim = GetComponent<Animator>();
    }
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        { 
            anim.SetTrigger(triggerName);
        }
    }
}
