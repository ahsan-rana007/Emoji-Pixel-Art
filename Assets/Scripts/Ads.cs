using UnityEngine;
using System.Collections;

public class Ads : MonoBehaviour
{

    public GameObject myAds;


    public void Start()
    {

        if (!GlobalValues.adsActive)
        {
            GameObject ads = Instantiate(myAds);
            ads.name = "Ads";
            DontDestroyOnLoad(ads);
            GlobalValues.adsActive = true;
        }
    }

}
