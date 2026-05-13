using UnityEngine;
using TMPro;
public class AmmoUI : MonoBehaviour
{
    [SerializeField]private TextMeshProUGUI ammoText;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        ammoText.text = Ammunition.AmmoCount.ToString();
    }
}
