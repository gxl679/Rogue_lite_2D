using System;
using Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;

public class Gunshooting : MonoBehaviour
{
    [SerializeField]private  GameObject bulletPrefab;
    [SerializeField]private Transform bulletmuzzle;
    [SerializeField]private float bulletspeed=10.0f;
    [SerializeField]private shootingPattern shootpattern;
    [SerializeField]private float fireRate=0.3f;
    [SerializeField]private SpriteRenderer gunSprite;
    [SerializeField]private FlipController flip;
    [SerializeField]private CinemachineImpulseSource impulseSource;
    private bool isVisible=false;
    private bool isShooting=false;
    private PlayerInput gunInput;
    private InputAction shootAction;
    private InputAction gunAction;
    private float shootTimer=0.0f;//追踪上次射击后的时间间隔
    void Awake()
    {
        impulseSource=GetComponent<CinemachineImpulseSource>();
        gunInput = GetComponent<PlayerInput>();
        shootAction = gunInput.actions["Shoot"];
        gunAction = gunInput.actions["GunKey"];
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(shootTimer>0)
        {
            shootTimer-=Time.deltaTime;
        }
        Shooting();
        gunVisible();
    }
    void gunVisible()
    {
        if (gunAction.WasPerformedThisFrame())
        {
            isVisible=!isVisible;
            gunSprite.enabled=isVisible;
        }
    }
    void Shooting()
    {
        if (isVisible)
        {
            if (shootAction.IsPressed() && shootTimer <= 0)
            {
                Ammunition.AmmoCount--; 
                isShooting=true;
                shootTimer=fireRate;
                shoot();
            }else if(shootAction.WasReleasedThisFrame())
            {
                isShooting=false;
            }
            else
            {
                return ;
            }            
        }
    }
    void shoot()
    {
        if(shootpattern!=null)
        {
            shootpattern.Fire(bulletPrefab,bulletmuzzle,bulletspeed);
        }
        ScreenShake();
    }
    void ScreenShake()
    {   
        if(impulseSource!=null){
            impulseSource.GenerateImpulse();
        }
        
    }
}
