using System;
using UnityEngine;
using UnityEngine.InputSystem;
public class weaponsRotation : MonoBehaviour
{
    [SerializeField] private SpriteRenderer sprite;
    private Vector3 mousePos;
    private Camera mainCamera;
    
    void Start()
    {
        mainCamera = GameObject.FindGameObjectWithTag("MainCamera").GetComponent<Camera>();
    }

    // Update is called once per frame
    void Update()
    {
        GunRotation();
    }
    void GunRotation()
    {
        Vector2 mouseScreenPos=Mouse.current.position.ReadValue();
        mousePos=mainCamera.ScreenToWorldPoint(new Vector3(mouseScreenPos.x,mouseScreenPos.y,0));
        Vector3 Rotation=mousePos-transform.position;
        float rotationZ=Mathf.Atan2(Rotation.y,Rotation.x)*Mathf.Rad2Deg;
        if(rotationZ>86||rotationZ<-86)
        {
            sprite.flipY=true;
        }
        else
        {
            sprite.flipY=false;
        }
        transform.rotation=Quaternion.Euler(0,0,rotationZ);
    }
}
