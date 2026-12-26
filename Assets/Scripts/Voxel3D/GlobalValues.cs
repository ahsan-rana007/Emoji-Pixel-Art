//using UnityEngine;
//using System.Collections;
//using System.Collections.Generic;
//using UnityEngine.UI;

//namespace VoxelProject
//{
//    public class GlobalValues
//    {




//        public static bool isGrayScale = true;
//        public static string[] categories = { "Angry", "Funny", "Happy", "Love", "Sad", "Surprised", "Other" };
//        public static int[] totalModels = { 8, 25, 17, 15, 16, 7, 28 };
//        public static int[] selectedModelsIndex = new int[] { 0, 0, 0, 0, 0, 0, 0 };
//        public static int currentCategory = 0;
//        public static int totalCells;
//        public static int currentModel;
//        public static bool isScriptPrefabInstantiated = false;
//        public static GameObject character;
//        public static Transform hintChild;
//        public static Transform voxelEffectsParent;
//        public static int voxelEffectIdentifier = 0;
//        public static float time;
//        public static ParticleSystem longPressEffect;
//        public static Brush brush;
//        public static bool isGestureUnlock = true;
//        public static bool isDone = false;
//        public static bool isPanelOpen = false;
//        public static Image colorProgressBar;
//        public static Image modelProgressBar;
//        public static List<List<Sprite>> listofList = new List<List<Sprite>>();
//        public static GameObject paintBucket;

//        public static bool isPurchaserInstantiate = false;
//        public static int totalIcons = 0;
//        public static bool isModelLoadingFromJson = false;
//        public static bool isCategoryScene = true;
//        public static int unlockCoins = 10;
//        public static int unlocktexture = 1500;
//        public static int linkLimit = 29;
//        public static List<string> appUrls;
//        public static void initializeListOfList()
//        {
//            for (int i = 0; i < totalModels.Length; i++)
//            {
//                listofList.Add(new List<Sprite>());
//            }
//        }

//        public static int AlreadyGiven
//        {
//            get
//            {
//                return PlayerPrefs.GetInt("AlreadyGiven_" + currentCategory + "_" + currentModel, 0);
//            }
//            set
//            {
//                PlayerPrefs.SetInt("AlreadyGiven_" + currentCategory + "_" + currentModel, value);
//            }
//        }
//        public static int removeAds
//        {
//            get
//            {
//                return PlayerPrefs.GetInt("IsSubscriptionValid", 0); /// 0 means locked
//            }
//            set
//            {
//                PlayerPrefs.SetInt("IsSubscriptionValid", value);
//                PlayerPrefs.Save();
//            }
//        }
//        public static int ColoredButton
//        {
//            get
//            {
//                return PlayerPrefs.GetInt("ColoredButton", 0);
//            }
//            set
//            {
//                PlayerPrefs.SetInt("ColoredButton", value);
//            }
//        }

//        // public static string videoID = "";
//        public static ParticleSystem requiredVoxelEffect()
//        {
//            return voxelEffectsParent.GetChild(voxelEffectIdentifier).GetComponent<ParticleSystem>();
//        }

//    }
//}
