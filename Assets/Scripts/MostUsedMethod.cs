using UnityEngine;
using System.Collections;
using System.Collections.Generic;

#if UNITY_EDITOR
using UnityEditor;
using System.ComponentModel;
#endif

using System.IO;

public class MostUsedMethod : MonoBehaviour
{
	
    private static MostUsedMethod current;

    // Android id com.vectorsportsgames.soccer3d
    #if UNITY_EDITOR
    [ReadOnly] 
    #endif 
	 public  bool isAmazon;
    //change this if building for amazon
    #if UNITY_EDITOR
    [ReadOnly] 
    #endif 
	public  bool isAdsOn;
    //change this if building for amazon

    #if UNITY_EDITOR
    [ReadOnly] 
    #endif 
	public string playStoreDeveloperName = "Sabasoft";


    #if UNITY_EDITOR
    [ReadOnly] 
    #endif 
	public string iosMoreAppLink = "https://itunes.apple.com/us/developer/vector-labs-limited/id1213774149";
    #if UNITY_EDITOR
    [ReadOnly] 
    #endif 

	public  string iosRateUsLink = "https://itunes.apple.com/us/app/voxefy-3d-color-by-number/id1343703287?ls=1&mt=8";

    #if UNITY_EDITOR
    [ReadOnly] 
    #endif 
	 public  string amazonRateUsLink = "amzn://apps/android?p=";

    #if UNITY_EDITOR
    [ReadOnly] 
    #endif 
	 public  string amazonRateUsLinkHttp = "http://www.amazon.com/gp/mas/dl/android?p=";

    #if UNITY_EDITOR
    [ReadOnly] 
    #endif 
	 public  string playRateUsLink = "market://details?id=";

    #if UNITY_EDITOR
    [ReadOnly] 
    #endif 
	 public  string playRateUsLinkHttp = "https://play.google.com/store/apps/details?id=";


    #if UNITY_EDITOR
    [ReadOnly] 
    #endif 
	 public  string playMoreAppLink = "market://search?q=pub:";

    #if UNITY_EDITOR
    [ReadOnly] 
    #endif 
	 public  string playMoreAppLinkHttp = "http://play.google.com/store/search?q=pub:";

    #if UNITY_EDITOR
    [ReadOnly] 
    #endif 
	 public  string amazonMoreAppLink = "amzn://apps/android?p=x&showAll=1";

    #if UNITY_EDITOR
    [ReadOnly] 
    #endif 
	 public  string amazonMoreAppLinkHttp = "http://www.amazon.com/gp/mas/dl/android?p=x&showAll=1";


    #if UNITY_EDITOR
    [ReadOnly] 
    #endif 
	 public  string fb = "fb://page/101406375385969";

    #if UNITY_EDITOR
    [ReadOnly] 
    #endif 
	 public  string facebook = "https://www.facebook.com/Margala-Games-101406375385969";


    //// ios ad ids

    #if UNITY_EDITOR
	  [ReadOnly] 
    #endif 
	 public  string screenShotName = "screentoshare.png";


    #if UNITY_EDITOR
    [ReadOnly] 
    #endif 
	public  string IosBannerId = "YOUR_ADMOB_AD_UNIT_ID";
    #if UNITY_EDITOR
    [ReadOnly] 
    #endif 
	public  string IosInterId = "YOUR_ADMOB_AD_UNIT_ID";

    #if UNITY_EDITOR
    [ReadOnly] 
    #endif 
	public  string IosVideoId = "YOUR_ADMOB_AD_UNIT_ID";

    //// android ad ids

    #if UNITY_EDITOR
	[ReadOnly] 
    #endif 

	public  string androidBannerId = "YOUR_ADMOB_AD_UNIT_ID";

    #if UNITY_EDITOR
    [ReadOnly] 
    #endif 


	public  string androidInterId = "YOUR_ADMOB_AD_UNIT_ID";

    #if UNITY_EDITOR
    [ReadOnly] 
    #endif 

	public  string androidVideoId = "YOUR_ADMOB_AD_UNIT_ID";

    void Start()
    {
        isAmazon = GlobalValues.isAmazon;
        isAdsOn = GlobalValues.isAdsOn;
    }

    public string getAdmobBannerId()
    {
        #if UNITY_IOS 
		return IosBannerId;
        #elif UNITY_ANDROID
        return androidBannerId;
        #else
		return "";
        #endif 
    }

    public string getAdmobInterId()
    {
        #if UNITY_IOS 
		return IosInterId;
        #elif UNITY_ANDROID
        return androidInterId;
        #else
		return "";
        #endif 
    }

    public string getAdmobVideoId()
    {
        #if UNITY_IOS 
		return IosVideoId;
        #elif UNITY_ANDROID
        return androidVideoId;
        #else
		return "";
        #endif 
    }

    public static MostUsedMethod Instance
    {
        get
        {
            if (current == null)
            {
			
                GameObject go = new GameObject();
                current	= go.AddComponent<MostUsedMethod>();
                go.name = "MostUsedMethod";
                DontDestroyOnLoad(go);
            }

            return current;
        }
        set
        {
            //not allowed
        }
    }

	
    public string getRateUsLink()
    {
        #if UNITY_IOS
		return iosRateUsLink;
        #else
        if (isAmazon)
        {
            if (checkPackageAppIsPresent("com.amazon.venezia"))
                return (amazonRateUsLink + Application.identifier);
            else
                return (amazonRateUsLinkHttp + Application.identifier);
        }
        else
        {
//            if (checkPackageAppIsPresent("com.android.vending") || checkPackageAppIsPresent("com.google.market"))
//                return (playRateUsLink + Application.identifier);
//            else
                return (playRateUsLinkHttp + Application.identifier);
        }
        #endif
    }

    public string getMoreAppLink()
    {

        #if UNITY_EDITOR && UNITY_ANDROID

        if (string.IsNullOrEmpty(playStoreDeveloperName))
        {

            Debug.LogError("Error: playStoreDeveloperName not provided in MostUsedMethode script");

            if (!isAmazon)
                Debug.Break();

        }

        #endif


        #if UNITY_IOS
		return iosMoreAppLink;
        #else

        if (isAmazon)
        {
            if (checkPackageAppIsPresent("com.amazon.venezia"))
                return (amazonMoreAppLink.Replace("x", Application.identifier));
            else
                return (amazonMoreAppLinkHttp.Replace("x", Application.identifier));
        }
        else
        {
            if (checkPackageAppIsPresent("com.android.vending") || checkPackageAppIsPresent("com.google.market"))
                return (playMoreAppLink + playStoreDeveloperName);
            else
                return (playMoreAppLinkHttp + playStoreDeveloperName);
        }
        #endif
    }

    public string getlikeUsLink()
    {
        #if UNITY_ANDROID
        if (checkPackageAppIsPresent("com.facebook.katana"))
            return fb;
        else
            return facebook;

        #else
		return facebook;
        #endif

    }

    public string getshareUsLink()
    {

        #if UNITY_IOS
		return iosRateUsLink;
        #else
        if (isAmazon)
        {
            return (amazonRateUsLinkHttp + Application.identifier);
        }
        else
        {
            return (playRateUsLinkHttp + Application.identifier);
        }
        #endif
    }


    public static bool checkPackageAppIsPresent(string package)
    {
        try
        {
            AndroidJavaClass up = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
            AndroidJavaObject ca = up.GetStatic<AndroidJavaObject>("currentActivity");
            AndroidJavaObject packageManager = ca.Call<AndroidJavaObject>("getPackageManager");

            //take the list of all packages on the device
            AndroidJavaObject appList = packageManager.Call<AndroidJavaObject>("getInstalledPackages", 0);
            int num = appList.Call<int>("size");
            for (int i = 0; i < num; i++)
            {
                AndroidJavaObject appInfo = appList.Call<AndroidJavaObject>("get", i);
                string packageNew = appInfo.Get<string>("packageName");

                if (packageNew.CompareTo(package) == 0)
                {
                    return true;
                }
            }
            return false;
        }
        catch (System.Exception ex)
        {
            return false;
        }
        
    }

    public struct DataReturned
    {

        private int dataReturned_int;
        private List<string> dataReturned_list;

        public 	int count
        {
            get
            {
                return dataReturned_int;
            }
            set
            {
                dataReturned_int = value;
            }
        }

        public List<string> Packages
        {
            get
            {
                return dataReturned_list;
            }
            set
            {
                dataReturned_list = value;
            }
        }
    }

    public void shareMethod(string url = "", string message = "", bool takeScreenShot = true)
    {
        Debug.Log("OnShareCalled");

        if (string.IsNullOrEmpty(message))
            message = "This Game is Awsome Play it.";
        if (string.IsNullOrEmpty(url))
            url = getshareUsLink();


        #if UNITY_ANDROID

        #endif

        #if UNITY_IOS
		if(takeScreenShot){
		TakeScreenShotandSave();
		}
		iOSBridge.AddSharing(message,url);
        #endif
    }

    public static bool isTakenAlread = false;

    public void TakeScreenShotandSave()
    {

        #if UNITY_IOS
		try{
			iOSBridge.TakeScreenShot();
		}
		catch{

		}
        #else
        ScreenCapture.CaptureScreenshot(screenShotName);
        #endif

        isTakenAlread = true;
    }



    public bool shouldShowRemoveAdsButton()
    {
        #if UNITY_ANDROID
        if (GlobalValues.isAmazon && GlobalValues.isAdsOn)
        {
            return true;
        }
        else
        {
            return false;
        }
        #else
		return true;
        #endif
    }

    public int gamePlayedCount
    {
        get
        {
            return PlayerPrefs.GetInt("gpcount", 0);
        }
        set
        {
            PlayerPrefs.SetInt("gpcount", value);
        }
    }

    public bool isRated
    {

        get
        {
            return PlayerPrefs.GetInt("israted1", 0) == 0 ? false : true;
        }
        set
        {
            int bti = value ? 1 : 0;
            PlayerPrefs.SetInt("israted1", bti);
        }
    }

    public bool ShouldShowRate()
    {
        if (gamePlayedCount > 5)
        {
            return !isRated;	
        }
        else
        {
            return false;
        }
    }

    public bool shouldShowLeaderboard()
    {
        #if UNITY_ANDROID
        return false;
        #else
		return true;
        #endif
    }

    //public  bool isRating=false;

    public void YesRateUs()
    {
        isRated = true;
        Application.OpenURL(getRateUsLink());

    }

		

    #if UNITY_EDITOR

    public class ReadOnlyAttribute : PropertyAttribute
    {

    }

    [CustomPropertyDrawer(typeof(ReadOnlyAttribute))]
    public class ReadOnlyDrawer : PropertyDrawer
    {
        public override float GetPropertyHeight(SerializedProperty property,
                                                GUIContent label)
        {
            return EditorGUI.GetPropertyHeight(property, label, true);
        }

        public override void OnGUI(Rect position,
                                   SerializedProperty property,
                                   GUIContent label)
        {
            GUI.enabled = false;
            EditorGUI.PropertyField(position, property, label, true);
            GUI.enabled = true;
        }


    }
    #endif

}