
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;
using System.Collections;
using UnityEngine.UI;
using EnhancedScrollerDemos.SuperSimpleDemo;
using GameAnalyticsSDK;
using UnityEngine.UI.Extensions;
using System.IO;
using System.Linq;
using System.Collections.Generic;

public class ListManager : MonoBehaviour
{

    public GameObject cameraObject, canvasObject, eventObject;
    [Header("Panels")]
    public GameObject currentPanel;
    public GameObject backgroundPanel, subscriptionPanel
        , loadingBarPanel, resumePanel, ratingPanel, settingPanel, exitPanel;

    [Header("Important References")]
    public Sprite[] sprites;
    public ScrollRect scrollRect;
    public Transform scroller;
    public AdsManager adsManager;
    public SimpleDemo simpleDemo;
    public Transform categoryList;
    public Transform myWorkList;
    public Texture2D Appicon;
    public HorizontalScrollSnap HSN;
    public GameObject currentMode;
    public GameObject[] discountGameObjectArray;

    [Header("Prefabs")]
    public GameObject categroyPrefab;
    public GameObject musicPrefab;
    //public GameObject purchaser;

    [Header("Music")]
    public Sprite[] musicSprites;
    public Sprite[] soundSprites;
    public Image musicImage, soundImage;

    [Header("Colors")]
    public Color highightedColor;
    public Color unHighlightedColor;

    private Transform currentCell;
    private int currentCellNumber = 0;
    private Transform currentCategory;
    private Transform currentMyWorkOption;
    private int currentCategoryNumber = 0;

    private int requiredCompletedImages;
    private int dynamicBarCounter = 0;
    public GameObject MusicCollection;
    public static ListManager instance;
    private void Awake()
    {
        requiredCompletedImages = Random.Range(2, 7);
    }

    void Start()
    {
        instance = this;
        PlayerPrefs.SetInt("IsSubscriptionValid", 1);
        Debug.LogError(Application.persistentDataPath);
        GameAnalytics.Initialize();

        GlobalValues.cameraGameObject = cameraObject;
        GlobalValues.canvasGameObject = canvasObject;
        GlobalValues.eventGameObject = eventObject;


        GameObject music = Instantiate(musicPrefab);
        music.name = "Music";

        categoryCreation();
        musicImage.sprite = musicSprites[PlayerPrefs.GetInt("IsMusicOn", 1)];
        soundImage.sprite = soundSprites[PlayerPrefs.GetInt("IsSoundOn", 1)];

        loadingBarPanel.SetActive(true);
        iTween.ValueTo(gameObject, iTween.Hash("from", 0, "to", 1, "onupdate", "loadingBarAnimation", "time", 1.2f, "easetype", iTween.EaseType.linear, "looptype", iTween.LoopType.loop));
        Invoke("dynamicBarAnimation", Random.Range(10, 30f));
        discountAnimation();
        progressRecord();
        //int p = PlayerPrefs.GetInt("MusicCollection", 0);
        //MusicCollection.transform.GetChild(p).GetChild(1).GetChild(0).gameObject.SetActive(true);
        //MusicManager.controller.changeMusic(p);
    }
    public void BGMusicSelection()
    {
        int n = EventSystem.current.currentSelectedGameObject.transform.GetSiblingIndex();
        int p = PlayerPrefs.GetInt("MusicCollection", 0);
        MusicCollection.transform.GetChild(p).GetChild(1).GetChild(0).gameObject.SetActive(false);
        PlayerPrefs.SetInt("MusicCollection", n);
        MusicCollection.transform.GetChild(n).GetChild(1).GetChild(0).gameObject.SetActive(true);
        MusicManager.controller.changeMusic(n);
    }

    public void progressRecord()
    {
        GlobalValues.progressString = PlayerPrefs.GetString("Progress", "");
        if (!(string.IsNullOrEmpty(GlobalValues.progressString)))
        {
            GlobalValues.trackList = GlobalValues.progressString.Split(',').ToList();
        }
    }

    public void loadingBarAnimation(float value)
    {
        loadingBarPanel.transform.GetChild(0).GetComponent<Image>().fillAmount = value;
    }
    private void OnEnable()
    {
        PlayerPrefs.SetInt("numberofBucketPaint", 5);

        if (PlayerPrefs.GetInt("remindLater", 0) == 0 && (GlobalValues.completedImages == requiredCompletedImages))
        {
            GlobalValues.completedImages++;
            openPanel(ratingPanel);
        }
        if (currentCell != null)
        {
            if (GlobalValues.myWork)
            {
                StartCoroutine("loadData");
            }
            else
            {
                if (GlobalValues.comingfromVoxelScene)
                {
                    float percentage = PlayerPrefs.GetFloat("V" + GlobalValues.currentCategory + "-" + GlobalValues.currentVoxelModel.ToString(), 0f);
                    if (percentage > 0f)
                    {
                        currentCell.GetChild(0).GetComponent<Image>().sprite = GlobalValues.sprite;

                    }
                    else
                    {

                        currentCell.GetChild(0).GetComponent<Image>().sprite = Resources.Load("Images/" + GlobalValues.currentCategory + "/" + GlobalValues.currentVoxelModel, typeof(Sprite)) as Sprite;
                    }
                    GlobalValues.comingfromVoxelScene = false;

                }
                else
                {
                    float percentage = PlayerPrefs.GetFloat("P" + currentCategoryNumber + "-" + currentCellNumber.ToString(), 0f);
                    if (percentage > 0)
                    {
                        if (percentage == 100f)
                        {
                            currentCell.GetChild(0).GetComponent<Image>().sprite = Resources.Load("List/" + GlobalValues.currentCategory + "/Color/" + GlobalValues.currentModel, typeof(Sprite)) as Sprite;
                        }
                        else
                        {
                            currentCell.GetChild(0).GetComponent<Image>().sprite = GlobalValues.sprite;
                        }
                    }
                }
            }
        }

    }

    IEnumerator loadData()
    {
        yield return new WaitForEndOfFrame();
        GlobalValues.myWorkScrollPosition[0] = simpleDemo.scroller.ScrollPosition;
        simpleDemo.loadData();
        if (PlayerPrefs.GetFloat("P" + GlobalValues.currentCategory + "-" + GlobalValues.currentModel.ToString(), 0f) == 0)
        {
            simpleDemo.scroller.ScrollPosition = GlobalValues.myWorkScrollPosition[0];
        }
    }
    public const float MIN_SWIPE_DISTANCE = 0.17f;
    bool swipedRight = false;
    bool swipedLeft = false;
    static bool swiped;
    public const float MAX_SWIPE_TIME = 0.5f;
    Vector2 startPos;
    float startTime;
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (currentPanel.activeInHierarchy)
            {
                closepanel(currentPanel);
            }
            else
            {
                openPanel(exitPanel);
            }
        }
        //swiped = false;
        //swipedRight = false;
        //swipedLeft = false;

        //if (Input.touches.Length > 0)
        //{
        //    Touch t = Input.GetTouch(0);
        //    if (t.phase == TouchPhase.Began)
        //    {
        //        startPos = new Vector2(t.position.x / (float)Screen.width, t.position.y / (float)Screen.width);
        //        startTime = Time.time;
        //    }
        //    if (t.phase == TouchPhase.Ended)
        //    {
        //        if (Time.time - startTime > MAX_SWIPE_TIME) // press too long
        //            return;

        //        Vector2 endPos = new Vector2(t.position.x / (float)Screen.width, t.position.y / (float)Screen.width);

        //        Vector2 swipe = new Vector2(endPos.x - startPos.x, endPos.y - startPos.y);

        //        if (swipe.magnitude < MIN_SWIPE_DISTANCE) // Too short swipe
        //            return;

        //        if (Mathf.Abs(swipe.x) > Mathf.Abs(swipe.y))
        //        { // Horizontal swipe
        //            if (!GlobalValues.myWork)
        //            {
        //                if (swipe.x > 0)
        //                {
        //                    swipedRight = true;
        //                    if (GlobalValues.currentCategory > 0)
        //                    {
        //                        MusicManager.controller.click();
        //                        categorySelectionOnSwipe(GlobalValues.currentCategory - 1);
        //                    }
        //                }
        //                else
        //                {
        //                    swipedLeft = true;
        //                    if (GlobalValues.currentCategory < GlobalValues.categories.Length)
        //                    {
        //                        MusicManager.controller.click();
        //                        categorySelectionOnSwipe(GlobalValues.currentCategory + 1);
        //                    }
        //                }
        //            }
        //            else
        //            {
        //                if (swipe.x > 0)
        //                {
        //                    if (GlobalValues.myWorkOption == GlobalValues.MyWorkOption.Completed)
        //                        myWorkOptionSelectionOnSwipe(1);
        //                    else if (GlobalValues.myWorkOption == GlobalValues.MyWorkOption.InProgress)
        //                    {
        //                        myWorkOptionSelectionOnSwipe(0);
        //                    }
        //                }
        //                else
        //                {
        //                    if (GlobalValues.myWorkOption == GlobalValues.MyWorkOption.All)
        //                        myWorkOptionSelectionOnSwipe(1);
        //                    else if (GlobalValues.myWorkOption == GlobalValues.MyWorkOption.InProgress)
        //                    {
        //                        myWorkOptionSelectionOnSwipe(2);
        //                    }
        //                }


        //            }
        //        }
        //    }
        //}


    }

    public void setting()
    {
        MusicManager.controller.click();
        openPanel(settingPanel);
    }

    public void dynamicBarAnimation()
    {

        HSN.ChangePage((++dynamicBarCounter) % 5);
        Invoke("dynamicBarAnimation", Random.RandomRange(10, 30f));
    }

    public void categoryCreation()
    {
        for (int i = 0; i < GlobalValues.categories.Length; i++)
        {

            GameObject cat = Instantiate(categroyPrefab, categoryList);
            if (i == 0)
            {
                cat.transform.localScale = Vector3.one;
                cat.GetComponent<Text>().color = highightedColor;
                cat.transform.GetChild(0).gameObject.SetActive(true);
            }
            cat.name = i.ToString();
            cat.GetComponent<Button>().onClick.AddListener(categorySelection);
            cat.GetComponent<Text>().text = GlobalValues.categories[i];
        }
        GameObject rec = Instantiate(categroyPrefab, categoryList);
        rec.GetComponent<Text>().text = "Recommend";
        rec.GetComponent<Button>().onClick.AddListener(categorySelection);
        if (PlayerPrefs.GetInt("currentCategory", 0) == 0)
        {

        }
        else
        {
            categorySelectionOnSwipe(PlayerPrefs.GetInt("currentCategory", 0));
        }

    }

    public void musicController()
    {

        if (PlayerPrefs.GetInt("IsMusicOn", 1) == 1)  // 1 means true 
        {
            MusicManager.controller.music(true);
            PlayerPrefs.SetInt("IsMusicOn", 0);
            musicImage.sprite = musicSprites[0];
        }
        else
        {
            MusicManager.controller.music(false);
            PlayerPrefs.SetInt("IsMusicOn", 1);
            musicImage.sprite = musicSprites[1];
        }
    }
    public void soundController()
    {

        if (PlayerPrefs.GetInt("IsSoundOn", 1) == 1)  // 1 means true 
        {
            MusicManager.controller.sound(true);
            PlayerPrefs.SetInt("IsSoundOn", 0);
            soundImage.sprite = soundSprites[0];
        }
        else
        {
            MusicManager.controller.sound(false);
            PlayerPrefs.SetInt("IsSoundOn", 1);
            soundImage.sprite = soundSprites[1];
        }
    }

    public void openRatingPanel()
    {
        openPanel(ratingPanel);
    }

    public void selection()
    {

        MusicManager.controller.click();
        currentCell = EventSystem.current.currentSelectedGameObject.transform;
        currentCellNumber = (System.Convert.ToInt32(currentCell.name));
        if (GlobalValues.myWork)
        {
            string key = null;
            if (GlobalValues.myWorkOption == GlobalValues.MyWorkOption.All)
            {
                key = GlobalValues.trackList[currentCellNumber];
            }
            else
            {
                key = GlobalValues.subtrackList[currentCellNumber];
            }

            if (key.Substring(0, 1) == "V")
            {
                key = key.Remove(0, 1);
                string[] keys = key.Split('-');
                GlobalValues.currentCategory = System.Convert.ToInt32(keys[0]);
                GlobalValues.currentVoxelModel = System.Convert.ToInt32(keys[1]);
            }
            else
            {
                string[] keys = key.Split('-');
                GlobalValues.currentCategory = System.Convert.ToInt32(keys[0]);
                GlobalValues.currentModel = System.Convert.ToInt32(keys[1]);
            }


            resumePanel.transform.GetChild(1).GetChild(0).GetComponent<Image>().sprite = currentCell.GetChild(0).GetComponent<Image>().sprite;
            openPanel(resumePanel);
        }
        else
        {
            if (currentCell.tag == "Ads")
            {
                adsManager.adsSelection(currentCell);
            }
            else if (currentCell.tag == "Voxel")
            {

                GlobalValues.currentVoxelModel = currentCellNumber;
                GlobalValues.scrollPosition[currentCategoryNumber] = simpleDemo.scroller.ScrollPosition;
                StartCoroutine(loadingAsynVoxelScene());
            }
            else
            {

                GlobalValues.currentModel = currentCellNumber;
                GlobalValues.scrollPosition[currentCategoryNumber] = simpleDemo.scroller.ScrollPosition;
                if (currentCell.GetChild(1).gameObject.activeInHierarchy)
                {
                    watchVideoAd();
                }
                else
                {
                    StartCoroutine(loadingAsynScene());
                }
            }
        }
    }

    IEnumerator loadingAsynScene()
    {

        iTween.Stop(gameObject);
        loadingBarPanel.SetActive(true);
        iTween.ValueTo(gameObject, iTween.Hash("from", 0, "to", 1, "onupdate", "loadingBarAnimation", "time", 1f, "easetype", iTween.EaseType.linear, "looptype", iTween.LoopType.loop));

        AsyncOperation async = SceneManager.LoadSceneAsync("Main", LoadSceneMode.Additive);
        while (!async.isDone)
        {
            yield return null;
        }

        loadingBarPanel.SetActive(false);
        cameraObject.SetActive(false);
        canvasObject.SetActive(false);
        eventObject.SetActive(false);

    }

    IEnumerator loadingAsynVoxelScene()
    {


        iTween.Stop(gameObject);
        loadingBarPanel.SetActive(true);
        iTween.ValueTo(gameObject, iTween.Hash("from", 0, "to", 1, "onupdate", "loadingBarAnimation", "time", 1f, "easetype", iTween.EaseType.linear, "looptype", iTween.LoopType.loop));

        AsyncOperation async = SceneManager.LoadSceneAsync("Voxel", LoadSceneMode.Additive);
        while (!async.isDone)
        {
            yield return null;
        }

        loadingBarPanel.SetActive(false);
        cameraObject.SetActive(false);
        canvasObject.SetActive(false);
        eventObject.SetActive(false);

    }

    public void continueColoring()
    {
        MusicManager.controller.click();
        GameAnalytics.NewDesignEvent(Application.productName + ":" + Application.version + ":" + GlobalValues.categories[GlobalValues.currentCategory] + ":" + GlobalValues.currentModel + ":" + "Continue Coloring");
        // string name = PlayerPrefs.GetString("M" + GlobalValues.currentCategory + "-" + GlobalValues.currentModel.ToString());

        resumePanel.SetActive(false);
        resumePanel.transform.parent.gameObject.SetActive(false);
        Debug.LogError(currentCell.tag);
        if (currentCell.tag == "Voxel")
        {
            StartCoroutine(loadingAsynVoxelScene());
        }
        else
        {
            StartCoroutine(loadingAsynScene());
        }

    }

    public void deleteImage()
    {
        MusicManager.controller.click();
        GameAnalytics.NewDesignEvent(Application.productName + ":" + Application.version + ":" + GlobalValues.categories[GlobalValues.currentCategory] + ":" + GlobalValues.currentModel + ":" + "Delete Image");
        if (currentCell.tag == "Voxel")
        {
            string fileName = Application.persistentDataPath + "/List/" + GlobalValues.currentCategory + "/Voxel/" + (GlobalValues.currentVoxelModel + ".png");
            File.Delete(fileName);
            File.Delete(fileName.Remove((fileName.Length - 5), 1));
            PlayerPrefs.DeleteKey("V" + GlobalValues.currentCategory + "-" + GlobalValues.currentVoxelModel);
            PlayerPrefs.DeleteKey("S" + GlobalValues.currentCategory + "-" + GlobalValues.currentVoxelModel);
            resumePanel.SetActive(false);
            resumePanel.transform.parent.gameObject.SetActive(false);
            GlobalValues.trackList.Remove("V" + GlobalValues.currentCategory + "-" + GlobalValues.currentVoxelModel);
            GlobalValues.progressString = string.Join(",", GlobalValues.trackList);
            PlayerPrefs.SetString("Progress", GlobalValues.progressString);
        }
        else
        {
            string fileName = Application.persistentDataPath + "/List/" + GlobalValues.currentCategory + "/" + (GlobalValues.currentModel + "c.png");
            File.Delete(fileName);
            File.Delete(fileName.Remove((fileName.Length - 5), 1));
            PlayerPrefs.DeleteKey("P" + GlobalValues.currentCategory + "-" + GlobalValues.currentModel);
            resumePanel.transform.parent.gameObject.SetActive(false);
            GlobalValues.trackList.Remove(GlobalValues.currentCategory + "-" + GlobalValues.currentModel);
            GlobalValues.progressString = string.Join(",", GlobalValues.trackList);
            PlayerPrefs.SetString("Progress", GlobalValues.progressString);

        }
        GlobalValues.myWorkScrollPosition[0] = simpleDemo.scroller.ScrollPosition;
        simpleDemo.loadData();
        simpleDemo.scroller.ScrollPosition = GlobalValues.myWorkScrollPosition[0];

    }

    public void restartColoring()
    {
        MusicManager.controller.click();
        GameAnalytics.NewDesignEvent(Application.productName + ":" + Application.version + ":" + GlobalValues.categories[GlobalValues.currentCategory] + ":" + GlobalValues.currentModel + ":" + "Restart Coloring");
        if (currentCell.tag == "Voxel")
        {
            string fileName = Application.persistentDataPath + "/List/" + GlobalValues.currentCategory + "/Voxel/" + (GlobalValues.currentVoxelModel + ".png");
            File.Delete(fileName);
            File.Delete(fileName.Remove((fileName.Length - 5), 1));
            PlayerPrefs.DeleteKey("V" + GlobalValues.currentCategory + "-" + GlobalValues.currentVoxelModel);
            PlayerPrefs.DeleteKey("S" + GlobalValues.currentCategory + "-" + GlobalValues.currentVoxelModel);
            resumePanel.SetActive(false);
            resumePanel.transform.parent.gameObject.SetActive(false);
            GlobalValues.trackList.Remove("V" + GlobalValues.currentCategory + "-" + GlobalValues.currentVoxelModel);
            GlobalValues.progressString = string.Join(",", GlobalValues.trackList);
            PlayerPrefs.SetString("Progress", GlobalValues.progressString);
            StartCoroutine(loadingAsynVoxelScene());
        }
        else
        {
            string fileName = Application.persistentDataPath + "/List/" + GlobalValues.currentCategory + "/" + (GlobalValues.currentModel + "c.png");
            File.Delete(fileName);
            File.Delete(fileName.Remove((fileName.Length - 5), 1));
            PlayerPrefs.DeleteKey("P" + GlobalValues.currentCategory + "-" + GlobalValues.currentModel);
            resumePanel.SetActive(false);
            resumePanel.transform.parent.gameObject.SetActive(false);
            GlobalValues.trackList.Remove(GlobalValues.currentCategory + "-" + GlobalValues.currentModel);
            GlobalValues.progressString = string.Join(",", GlobalValues.trackList);
            PlayerPrefs.SetString("Progress", GlobalValues.progressString);
            StartCoroutine(loadingAsynScene());
        }

    }


    public void watchVideoAd()
    {


        GameAnalytics.NewAdEvent(GAAdAction.Clicked, GAAdType.RewardedVideo, "admob", GlobalValues.videoID);

        if (Ads_Script.current.ShowRewardedVideoAd())
        {

            GameAnalytics.NewAdEvent(GAAdAction.Show, GAAdType.RewardedVideo, "admob", GlobalValues.categories[currentCategoryNumber] + ":" + currentCellNumber);
            GoogleMobileAdsDemoScript.VideoDone += rewardofWatchingVideoAds;

        }
        else
        {
            GameAnalytics.NewAdEvent(GAAdAction.FailedShow, GAAdType.RewardedVideo, "admob", GlobalValues.categories[currentCategoryNumber] + ":" + currentCellNumber);
            Toast.current.Show("Ad Not Available");

        }


    }
    public void rewardofWatchingVideoAds(bool isdone)
    {
        if (isdone)
        {
            GameAnalytics.NewAdEvent(GAAdAction.RewardReceived, GAAdType.RewardedVideo, "admob", GlobalValues.categories[currentCategoryNumber] + ":" + currentCellNumber);
            PlayerPrefs.SetInt("U" + currentCategoryNumber + "-" + currentCellNumber, 1);
            currentCell.GetChild(1).gameObject.SetActive(false);
        }
        else
        {
            GameAnalytics.NewAdEvent(GAAdAction.Undefined, GAAdType.RewardedVideo, "admob", GlobalValues.categories[currentCategoryNumber] + ":" + currentCellNumber);
        }
        GoogleMobileAdsDemoScript.VideoDone -= rewardofWatchingVideoAds;
    }

    public void openSubscriptionPanel()
    {
        MusicManager.controller.click();
        openPanel(subscriptionPanel);
    }

    public void closeSubscriptionPanel()
    {
        MusicManager.controller.click();
        //    iTween.ScaleTo(currentMode, Vector3.one , 0.5f);
        closepanel(subscriptionPanel);
    }

    public void hideLocks()
    {
        simpleDemo.loadData();
        closepanel(subscriptionPanel);
    }


    public void removeAds()
    {
        Ads_Script.current.HideBanner();
    }


    public void TryPremium(int type)
    {
        Purchaser purchaser = FindObjectOfType<Purchaser>();

        switch (type)
        {
            case 0:
                purchaser.BuyWeek();
                break;
            case 1:
                purchaser.BuyMonth();
                break;
            case 2:
                purchaser.BuyThreeMonth();
                break;
            case 3:
                purchaser.BuyYear();
                break;
            default:
                Debug.LogError("No Matching Subscription Available");
                break;
        }
    }

    public void RestorePurchase()
    {
        //FindObjectOfType<Purchaser>().RestorePurchases();
    }

    public void discountAnimation()
    {
        for (int i = 0; i < discountGameObjectArray.Length; i++)
        {
            iTween.RotateTo(discountGameObjectArray[i], iTween.Hash("z", 15f, "time", Random.Range(1f, 1.2f), "Delay", Random.Range(0.1f, 0.25f), "looptype", iTween.LoopType.pingPong, "easetype", iTween.EaseType.linear));
        }
    }

    public void yes()
    {
        MusicManager.controller.click();
        Application.Quit();

    }
    public void no()
    {
        MusicManager.controller.click();
        closepanel(currentPanel);
    }


    public void noRating()
    {
        closepanel(ratingPanel);
    }

    public void yesRating()
    {
        Application.OpenURL(MostUsedMethod.Instance.getRateUsLink());
        closepanel(ratingPanel);
        PlayerPrefs.SetInt("remindLater", 1);
    }




    public void PrivacyPolicy()
    {
        Application.OpenURL("https://nexttechgames.com/privacypolicy/");
    }

    public void TermsOfuse()
    {
        Application.OpenURL("https://nexttechgames.com/terms-of-service/");
    }

    public void openPanel(GameObject panel)
    {
        currentPanel = panel;
        panel.SetActive(true);
        panel.transform.parent.gameObject.SetActive(true);
        panel.transform.localScale = Vector3.one * .5f;
        iTween.ScaleTo(panel, iTween.Hash("time", 0.35f, "scale", Vector3.one, "easetype", iTween.EaseType.easeOutBack));
    }

    public void closepanel(GameObject panel)
    {
        iTween.ScaleTo(panel, iTween.Hash("scale", Vector3.zero, "time", 0.3f, "oncomplete", "deactivePanel", "oncompletetarget", gameObject, "oncompleteparams", panel, "easetype", iTween.EaseType.easeInBack));
    }

    public void deactivePanel(GameObject panel)
    {
        panel.transform.parent.gameObject.SetActive(false);
        panel.SetActive(false);
    }

    public void categorySelection()
    {
        MusicManager.controller.click();
        currentCategory = EventSystem.current.currentSelectedGameObject.transform;
        if (currentCategory.GetSiblingIndex() != currentCategoryNumber)
        {
            PlayerPrefs.SetInt("currentCategory", currentCategory.GetSiblingIndex());
            currentCategory.localScale = Vector3.one;
            currentCategory.GetChild(0).gameObject.SetActive(true);
            currentCategory.GetComponent<Text>().color = highightedColor;

            categoryList.GetChild(currentCategoryNumber).localScale = Vector3.one * 0.95f;
            categoryList.GetChild(currentCategoryNumber).GetChild(0).gameObject.SetActive(false);
            categoryList.GetChild(currentCategoryNumber).GetComponent<Text>().color = unHighlightedColor;
            GlobalValues.scrollPosition[currentCategoryNumber] = simpleDemo.scroller.ScrollPosition;

            GlobalValues.currentCategory = currentCategoryNumber = currentCategory.GetSiblingIndex();
            simpleDemo.loadData();
            simpleDemo.scroller.ScrollPosition = GlobalValues.scrollPosition[currentCategoryNumber];

            float from = scrollRect.horizontalNormalizedPosition;
            float to = ((currentCategoryNumber * 1f) / GlobalValues.categories.Length) * 1.1f;
            to = Mathf.Clamp(to, 0f, 1f);
            iTween.ValueTo(gameObject, iTween.Hash("from", from, "to", to, "onupdate", "moveScroller", "time", 0.3f, "easetype", iTween.EaseType.linear));

        }
    }
    public void categorySelectionOnSwipe(int current)
    {

        currentCategory = categoryList.GetChild(current).transform;
        if (currentCategory.GetSiblingIndex() != currentCategoryNumber)
        {
            PlayerPrefs.SetInt("currentCategory", currentCategory.GetSiblingIndex());
            currentCategory.localScale = Vector3.one;
            currentCategory.GetChild(0).gameObject.SetActive(true);
            currentCategory.GetComponent<Text>().color = highightedColor;

            categoryList.GetChild(currentCategoryNumber).localScale = Vector3.one * 0.95f;
            categoryList.GetChild(currentCategoryNumber).GetChild(0).gameObject.SetActive(false);
            categoryList.GetChild(currentCategoryNumber).GetComponent<Text>().color = unHighlightedColor;
            GlobalValues.scrollPosition[currentCategoryNumber] = simpleDemo.scroller.ScrollPosition;

            GlobalValues.currentCategory = currentCategoryNumber = currentCategory.GetSiblingIndex();
            simpleDemo.loadData();
            simpleDemo.scroller.ScrollPosition = GlobalValues.scrollPosition[currentCategoryNumber];

            float from = scrollRect.horizontalNormalizedPosition;
            float to = ((currentCategoryNumber * 1f) / GlobalValues.categories.Length) * 1.1f;
            to = Mathf.Clamp(to, 0f, 1f);
            iTween.ValueTo(gameObject, iTween.Hash("from", from, "to", to, "onupdate", "moveScroller", "time", 0.3f, "easetype", iTween.EaseType.linear));

        }
    }
    //    // Google Play Store-specific product identifier subscription product.
    //    private static string kProductNameGoogleWeek = "com.nexttechgamesstudio.emoji.pixel.art.weekly.premium";
    //    private static string kProductNameGoogleMonth = "com.nexttechgamesstudio.emoji.pixel.art.monthly.premium";
    //    private static string kProductNameGoogleThreeMonth = "com.nexttechgamesstudio.emoji.pixel.art.threemonths.premium";
    //    private static string kProductNameGoogleYear = "com.nexttechgamesstudio.emoji.pixel.art.yearly.premium";
    public void myWorkOptionSelection()
    {
        MusicManager.controller.click();
        currentMyWorkOption = EventSystem.current.currentSelectedGameObject.transform;
        int currentMyWorkOptionNumber = (int)GlobalValues.myWorkOption;
        if (currentMyWorkOption.GetSiblingIndex() != currentMyWorkOptionNumber)
        {
            currentMyWorkOption.localScale = Vector3.one;
            currentMyWorkOption.GetChild(0).gameObject.SetActive(true);
            currentMyWorkOption.GetComponent<Text>().color = highightedColor;

            myWorkList.GetChild(currentMyWorkOptionNumber).localScale = Vector3.one * 0.95f;
            myWorkList.GetChild(currentMyWorkOptionNumber).GetChild(0).gameObject.SetActive(false);
            myWorkList.GetChild(currentMyWorkOptionNumber).GetComponent<Text>().color = unHighlightedColor;
            GlobalValues.myWorkScrollPosition[currentMyWorkOptionNumber] = simpleDemo.scroller.ScrollPosition;

            GlobalValues.myWorkOption = (GlobalValues.MyWorkOption)currentMyWorkOption.GetSiblingIndex();
            simpleDemo.loadData();
            simpleDemo.scroller.ScrollPosition = GlobalValues.myWorkScrollPosition[currentMyWorkOption.GetSiblingIndex()];

        }

    }
    public void myWorkOptionSelectionOnSwipe(int WorkOption)
    {
        MusicManager.controller.click();
        currentMyWorkOption = myWorkList.GetChild(WorkOption).transform; ;
        int currentMyWorkOptionNumber = (int)GlobalValues.myWorkOption;

        if (currentMyWorkOption.GetSiblingIndex() != currentMyWorkOptionNumber)
        {
            currentMyWorkOption.localScale = Vector3.one;
            currentMyWorkOption.localScale = Vector3.one;
            currentMyWorkOption.GetChild(0).gameObject.SetActive(true);
            currentMyWorkOption.GetComponent<Text>().color = highightedColor;

            myWorkList.GetChild(currentMyWorkOptionNumber).localScale = Vector3.one * 0.95f;
            myWorkList.GetChild(currentMyWorkOptionNumber).GetChild(0).gameObject.SetActive(false);
            myWorkList.GetChild(currentMyWorkOptionNumber).GetComponent<Text>().color = unHighlightedColor;
            GlobalValues.myWorkScrollPosition[currentMyWorkOptionNumber] = simpleDemo.scroller.ScrollPosition;

            GlobalValues.myWorkOption = (GlobalValues.MyWorkOption)currentMyWorkOption.GetSiblingIndex();
            simpleDemo.loadData();
            simpleDemo.scroller.ScrollPosition = GlobalValues.myWorkScrollPosition[currentMyWorkOption.GetSiblingIndex()];

        }

    }
    public void moveScroller(float pos)
    {
        scrollRect.horizontalNormalizedPosition = pos;
    }

    public void likeUs()
    {
        GameAnalytics.NewDesignEvent(Application.productName + ":" + Application.version + ": Like us");
        MusicManager.controller.click();
        Application.OpenURL(MostUsedMethod.Instance.getlikeUsLink());
    }

    public void rateUs()
    {
        GameAnalytics.NewDesignEvent(Application.productName + ":" + Application.version + ": Rate us");
        MusicManager.controller.click();
        Application.OpenURL(MostUsedMethod.Instance.getRateUsLink());
    }

    public void shareUs()
    {

        MusicManager.controller.click();
        GameAnalytics.NewDesignEvent(Application.productName + ":" + Application.version + ": Share");
        Sharing.sharing.ShareScreenshotWithText(Appicon);
    }

    public void Library(GameObject libGameObject)
    {
        MusicManager.controller.click();

        GlobalValues.currentCategory = currentCategoryNumber;
        GlobalValues.myWork = false;
        GlobalValues.myWorkScrollPosition[0] = simpleDemo.scroller.ScrollPosition;
        simpleDemo.loadData();

        simpleDemo.scroller.ScrollPosition = GlobalValues.scrollPosition[currentCategoryNumber];

        currentMode.transform.GetChild(0).GetComponent<Text>().color = unHighlightedColor;
        libGameObject.transform.GetChild(0).GetComponent<Text>().color = highightedColor;

        currentMode.GetComponent<Button>().interactable = true;
        currentMode = libGameObject;
        categoryList.gameObject.SetActive(true);
        categoryList.parent.GetChild(1).gameObject.SetActive(false);
        libGameObject.GetComponent<Button>().interactable = false;

    }

    public void myWork(GameObject myWorkGameObject)
    {
        MusicManager.controller.click();

        GlobalValues.myWork = true;
        GlobalValues.scrollPosition[currentCategoryNumber] = simpleDemo.scroller.ScrollPosition;
        simpleDemo.loadData();

        simpleDemo.scroller.ScrollPosition = GlobalValues.myWorkScrollPosition[0];

        currentMode.transform.GetChild(0).GetComponent<Text>().color = unHighlightedColor;
        myWorkGameObject.transform.GetChild(0).GetComponent<Text>().color = highightedColor;


        currentMode.GetComponent<Button>().interactable = true;
        currentMode = myWorkGameObject;
        categoryList.gameObject.SetActive(false);
        categoryList.parent.GetChild(1).gameObject.SetActive(true);

        myWorkGameObject.GetComponent<Button>().interactable = false;

    }

    public void premium(GameObject PremiumGameObject)
    {
        openSubscriptionPanel();
        //iTween.ScaleTo(currentMode, Vector3.one * .78f, 0.5f);
        //iTween.ScaleTo(PremiumGameObject, Vector3.one, 0.5f);
    }
}
