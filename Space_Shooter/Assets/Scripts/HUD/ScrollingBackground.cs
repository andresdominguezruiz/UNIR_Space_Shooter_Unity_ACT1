using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using Image = UnityEngine.UI.Image;

public class ScrollingBackground : MonoBehaviour
{
    public float speed=0.1f;
    private SpriteRenderer background;

    // Update is called once per frame
    void Start(){
        background=this.GetComponent<SpriteRenderer>();
    }
    void Update()
    {
        background.material.mainTextureOffset-=new Vector2(speed*Time.deltaTime,0);
    }
}
