using UnityEngine;

public static class PlayerHealth 
{
    private static float health = 12f;//显示的心数量
    public static int clampedHealth=12;
    public static float Health
    {
        get=> health;
        set=>health = Mathf.Clamp(value,0,clampedHealth);
    }
}
