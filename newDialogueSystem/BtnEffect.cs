using UnityEngine;
using UnityEngine.UI;

public class BtnEffect : MonoBehaviour
{
    public static BtnEffect instance;

    private void Awake()
    {
        if(instance == null)
        {
            instance = this;
            DonDestroyOnLoad(this.gameObject);
        }
        else Destroy(this.gameObject);
    }

    
}