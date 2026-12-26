using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UI;


public class GlobalValues
{

    public static Sprite sprite;

    // <Most Used Method Variables>
    public static bool isAmazon = false;
    public static bool isAdsOn = true;
    public static bool isAdsintilize = false;
    // </Most Used Method Variables>

    public static GameObject canvasGameObject;
    public static GameObject eventGameObject;
    public static GameObject cameraGameObject;

    public static int completedImages = 0;
    public static float numberofCellsPerRow = 3;
    public static string[] categories = { "Angry", "Disappointed", "Funny", "Happy", "Sad", "Sick", "Surprised", "Others" };
    public static int[] totalModels = { 15, 16, 47, 80, 32, 9, 28, 29 };
    public static float[] scrollPosition = { 0f, 0f, 0f, 0f, 0f, 0f, 0f, 0f, 0f };
    public static float[] myWorkScrollPosition = { 0f, 0f, 0f };

    public static int currentCategory = 0;
    public static int linkLimit = 29;

    public static int currentModel;
    public static bool myWork = false;

    public static bool isGestureUnlock = true;
    public static bool isDone = false;

    public static Dictionary<string, Sprite> spritesDictionary = new Dictionary<string, Sprite>();
    public static List<string> trackList = new List<string>();
    public static List<string> subtrackList = new List<string>();
    public static string progressString;
    public static GameObject paintBucket;

    public static bool isPurchaserInstantiate = false;
    public static int totalIcons = 0;
    public static int numberofRows = 0;
    public static bool isModelLoadingFromJson = false;
    public enum MyWorkOption { All, InProgress, Completed };
    public static MyWorkOption myWorkOption;
    public static int VoxelOffset = 8;
    public static int VoxelCells;
    public static int totalCells;


    public static void requiredNumberofRow()
    {

        if (myWork == false)
        {
            if (currentCategory == categories.Length)
            {
                totalIcons = linkLimit;
            }
            else
            {
                int requiredCells = totalModels[currentCategory] + (totalModels[currentCategory] / VoxelOffset);
                VoxelCells = (requiredCells / VoxelOffset);
                totalCells = totalModels[currentCategory] + VoxelCells;
                totalIcons = totalCells;

                //totalIcons = totalModels[currentCategory];
            }
        }
        else
        {
            if (GlobalValues.myWorkOption == MyWorkOption.All)
            {
                totalIcons = trackList.Count;
            }
            else if (GlobalValues.myWorkOption == MyWorkOption.InProgress)
            {
                subtrackList.Clear();
                for (int i = 0; i < trackList.Count; i++)
                {
                    if (trackList[i].Substring(0, 1) == "V")
                    {
                        if (PlayerPrefs.GetFloat(trackList[i], 0f) != 100f)
                        {
                            subtrackList.Add(trackList[i]);
                        }


                    }
                    else
                    {
                        if (PlayerPrefs.GetFloat("P" + trackList[i], 0f) != 100f)
                        {
                            subtrackList.Add(trackList[i]);
                        }
                    }

                }
                totalIcons = subtrackList.Count;
            }
            else if (GlobalValues.myWorkOption == MyWorkOption.Completed)
            {
                subtrackList.Clear();
                for (int i = 0; i < trackList.Count; i++)
                {
                    if (trackList[i].Substring(0, 1) == "V")
                    {
                        if (PlayerPrefs.GetFloat(trackList[i], 0f) == 100f)
                        {
                            subtrackList.Add(trackList[i]);
                        }


                    }
                    else
                    {
                        if (PlayerPrefs.GetFloat("P" + trackList[i], 0f) == 100f)
                        {
                            subtrackList.Add(trackList[i]);
                        }
                    }

                }
                totalIcons = subtrackList.Count;

            }

        }
        numberofRows = Mathf.CeilToInt(totalIcons / numberofCellsPerRow);
    }
    public static bool adsActive = false;
    public static int removeAds
    {
        get
        {
            return PlayerPrefs.GetInt("removeAds", 0); /// 0 means locked
		}
        set
        {
            PlayerPrefs.SetInt("removeAds", value);
        }
    }

#if UNITY_ANDROID



    //YOUR_ADMOB_APP_ID
    public static string bannerID1 = "YOUR_ADMOB_AD_UNIT_ID";
    public static string bannerID2 = "YOUR_ADMOB_AD_UNIT_ID";
    public static string interstitialID = "YOUR_ADMOB_AD_UNIT_ID";
    public static string videoID = "YOUR_ADMOB_AD_UNIT_ID";
    public static string rewardedInterstitialID = "YOUR_ADMOB_AD_UNIT_ID";

#elif UNITY_IOS
	public static string bannerID1 = "YOUR_ADMOB_AD_UNIT_ID";
	public static string bannerID2 = "YOUR_ADMOB_AD_UNIT_ID";
	public static string interstitialID = "YOUR_ADMOB_AD_UNIT_ID";
#endif
    // public static string videoID = "";

    public static bool isCameraSelected = false;
    public static int selectedCameraModelIndex = 0;

    public static bool isMusicActive = false;
    public static float verticalPosition = 1f;

    public static List<Sprite> cameraList = new List<Sprite>();
    public static List<int> cameraListTrack = new List<int>();

    public static int ColoredButton
    {
        get
        {
            return PlayerPrefs.GetInt("ColoredButton", 0);
        }
        set
        {
            PlayerPrefs.SetInt("ColoredButton", value);
        }
    }
    //Voxel Data
    //public static List<List<Sprite>> listofList = new List<List<Sprite>>();
    //public static void initializeListOfList()
    //{
    //    for (int i = 0; i < totalModels.Length; i++)
    //    {
    //        listofList.Add(new List<Sprite>());
    //    }
    //}
    public static bool isGrayScale = true;
    public static bool isPanelOpen = false;
    public static GameObject character;
    public static Image colorProgressBar;
    public static Image modelProgressBar;
    public static Brush brush;
    public static Transform voxelEffectsParent;
    public static ParticleSystem longPressEffect;
    public static float time;
    public static int voxelEffectIdentifier = 0;
    public static int[] totalVoxelModels = { 15, 16, 47, 80, 32, 9, 28, 29 };
    public static int currentVoxelModel;
    public static bool comingfromVoxelScene = false;
    public static ParticleSystem requiredVoxelEffect()
    {
        return voxelEffectsParent.GetChild(voxelEffectIdentifier).GetComponent<ParticleSystem>();
    }
    public static int AlreadyGiven
    {
        get
        {
            return PlayerPrefs.GetInt("AlreadyGiven_" + currentCategory + "_" + currentVoxelModel, 0);
        }
        set
        {
            PlayerPrefs.SetInt("AlreadyGiven_" + currentCategory + "_" + currentVoxelModel, value);
        }
    }
    public static int ColoredVoxel
    {
        get
        {
            return PlayerPrefs.GetInt("ColoredVoxel", 0);
        }
        set
        {
            PlayerPrefs.SetInt("ColoredVoxel", value);
        }
    }
}

