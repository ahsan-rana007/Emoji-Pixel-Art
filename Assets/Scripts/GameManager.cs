using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.IO;
using UnityEngine.SceneManagement;
using System.Net;
using GameAnalyticsSDK;
using System.Collections;
using System.Linq;

namespace PixelArtProject
{
    public class GameManager : MonoBehaviour
    {

        [SerializeField] private GameObject rewardObject;
        [SerializeField]
        GameObject getpainthintPanel;
        [SerializeField]
        public Texture2D icon;
        public Transform canvas;
        public GameObject textPrefab;
        public GameObject colorButtonPrefab;
        public Transform colorButtonList;
        public GameObject grid;
        public Transform spriteController;


        public GameObject topIcons;
        public GameObject middleIcons;
        public GameObject bottomIcons;
        public GameObject adsPanel;

        private string timerString;
        public Text hintText;
        public Text paintbucketText;
        public GameObject brush;
        public Text alertMessage;
        public GameObject videoPlayer;
        public Transform background;
        public Transform progressBar;
        public Image completeProgress;
        public Text achievementTextPrefab;


        public GameObject confeti;
        public GameObject displayBackground;


        private int currentIndex = 0;
        private float currentColorCounter = 0f;
        private Color currentColor;
        private Transform currentColorButton;
        private List<int> currentList;

        private Texture2D originalTexture2D;
        private Texture2D greyTexture2D;
        private Texture2D colorTexture2D;
        private Texture2D highlightedTexture2D;

        private Dictionary<Color, int> colorTrack = new Dictionary<Color, int>();
        private List<List<int>> mapping = new List<List<int>>();
        private List<int> colorCountList = new List<int>();
        private int totalPixels = 0;
        private int totalColorPixels = 0;
        private Vector2 textureSize;
        private Vector2 offset;
        private float time;
        private Vector3 initialMousePosition;
        private string check = "";
        private Color highlightColor = new Color(215 / 255f, 215 / 255f, 215 / 255f, 1f);

        private bool canReset = true;
        private Vector3 initialPosition;
        private float initialZoom;
        private bool isDone;
        private bool isColorTexture2DExist;
        private CameraHandler cameraHandler;
        private int perviousHintIndex = -1;
        string fileName = null;
        private bool IsUserColorTheTexture;
        private bool isTextureComplete;

        private string playPrefName;
        private Text bonusText;
        AnimationManager animationManager = new AnimationManager();
        public GameObject onAdposition, OffAdPosition, ScrollerBar;
        public Button watchad;
        private void Start()
        {

            //GameAnalytics.NewDesignEvent(Application.productName + ":" + Application.version + "CategoryyName: " + GlobalValues.categories[GlobalValues.currentCategory] + " ImageNo: " + GlobalValues.currentModel);
            GameAnalytics.NewDesignEvent(Application.productName + ":" + Application.version + ":ImageStart:" + GlobalValues.categories[GlobalValues.currentCategory] + ":" + GlobalValues.currentModel);
            GameAnalytics.NewProgressionEvent(GAProgressionStatus.Start, GlobalValues.categories[GlobalValues.currentCategory], GlobalValues.currentModel);
        }

        private void Awake()
        {
            if (PlayerPrefs.GetInt("IsSubscriptionValid", 0) == 1)
            {
                hintText.transform.parent.gameObject.SetActive(false);
                paintbucketText.transform.parent.gameObject.SetActive(false);
                //subscriptionButton.SetActive(false);
            }
            if (GlobalValues.isCameraSelected)
                fileName = Application.persistentDataPath + "/Camera/List/" + (GlobalValues.cameraListTrack[GlobalValues.currentModel] + "c.png");
            else
                fileName = Application.persistentDataPath + "/List/" + GlobalValues.currentCategory + "/" + (GlobalValues.currentModel + "c.png");
            cameraHandler = GetComponent<CameraHandler>();
            initialPosition = spriteController.position;
            initilization();

            gridMapping();

        }

        public void Update()
        {

            if (EventSystem.current.currentSelectedGameObject == null)
            {
                coloringDetection();
            }
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                if (adsPanel.activeInHierarchy == true)
                {
                    closeAdsPanel();
                }
                else
                {
                    back();
                }


            }
            if (Ads_Script.current.isBannerVisible)
            {
                iTween.MoveTo(ScrollerBar, iTween.Hash("position", onAdposition.transform.position, "time", 0.5f, "easetype", iTween.EaseType.linear));
            }
            else
            {
                iTween.MoveTo(ScrollerBar, iTween.Hash("position", OffAdPosition.transform.position, "time", 0.5f, "easetype", iTween.EaseType.linear));

            }
            if (Ads_Script.current.IsRewardAdReady())
            {
                watchad.interactable = true;
                watchad.transition = Selectable.Transition.Animation;
            }
            else
            {
                watchad.interactable = false;
                watchad.transition = Selectable.Transition.ColorTint;
            }

        }



        public void initilization()
        {

            if (PlayerPrefs.GetInt("IsUserLearning", 0) == 0)
            {

                PlayerPrefs.SetInt("IsUserLearning", 1);
                //           GameObject videoPlayerObject = Instantiate(videoPlayer, background);
                //            videoPlayerObject.GetComponent<VideoTutorial>().openingTutorialPanel();

            }


            int numberofBucketPaint = PlayerPrefs.GetInt("numberofBucketPaint", 10);
            if (numberofBucketPaint == 0)
                paintbucketText.text = "Ad";
            else
                paintbucketText.text = numberofBucketPaint.ToString();

            int numberofHint = PlayerPrefs.GetInt("numberofHint", 10);
            if (numberofHint == 0)
                hintText.text = "Ad";
            else
                hintText.text = numberofHint.ToString();


            if (GlobalValues.isCameraSelected)
            {
                greyTexture2D = new Texture2D(1, 1, TextureFormat.ARGB32, false);
                greyTexture2D.filterMode = FilterMode.Point;
                originalTexture2D = new Texture2D(1, 1, TextureFormat.ARGB32, false);
                originalTexture2D.filterMode = FilterMode.Point;

                byte[] bytes = File.ReadAllBytes(Application.persistentDataPath + "/Camera/Greyscale/" + GlobalValues.cameraListTrack[GlobalValues.selectedCameraModelIndex] + ".png");
                if (bytes.Length > 0)
                {
                    greyTexture2D.LoadImage(bytes);
                    spriteController.GetComponent<SpriteRenderer>().sprite = Sprite.Create(greyTexture2D, new Rect(0, 0, greyTexture2D.width, greyTexture2D.height), new Vector2(0.5f, 0.5f), 1);
                }
                bytes = File.ReadAllBytes(Application.persistentDataPath + "/Camera/Color/" + GlobalValues.cameraListTrack[GlobalValues.selectedCameraModelIndex] + ".png");
                if (bytes.Length > 0)
                {
                    originalTexture2D.LoadImage(bytes);
                }
            }
            else
            {
                spriteController.GetComponent<SpriteRenderer>().sprite = Resources.Load("List/" + GlobalValues.currentCategory + "/Grey/" + GlobalValues.currentModel, typeof(Sprite)) as Sprite;
                greyTexture2D = spriteController.GetComponent<SpriteRenderer>().sprite.texture;
                originalTexture2D = Resources.Load("List/" + GlobalValues.currentCategory + "/Color/" + GlobalValues.currentModel, typeof(Texture2D)) as Texture2D;
            }


            textureSize = new Vector2(originalTexture2D.width, originalTexture2D.height);
            if (textureSize.x > 15f || textureSize.y > 20f)   // change Orthographic Size if texture size is big.
            {
                float difference = 0f;
                if (textureSize.x > 15f)
                {
                    difference = ((textureSize.x - 15f) * (Screen.height / (float)Screen.width));
                }
                if (textureSize.y > 20f)
                {
                    difference += (textureSize.y - 20f);
                }
                Camera.main.orthographicSize += (difference / 2f);
            }
            initialZoom = Camera.main.orthographicSize;
            offset = new Vector2((textureSize.x / 2), (textureSize.y / 2));

            highlightedTexture2D = new Texture2D((int)textureSize.x, (int)textureSize.y, TextureFormat.ARGB32, false);
            highlightedTexture2D.filterMode = FilterMode.Point;
            spriteController.GetChild(1).GetComponent<SpriteRenderer>().sprite = Sprite.Create(highlightedTexture2D, new Rect(0, 0, highlightedTexture2D.width, highlightedTexture2D.height), new Vector2(0.5f, 0.5f), 1);

            colorTexture2D = new Texture2D((int)textureSize.x, (int)textureSize.y, TextureFormat.ARGB32, false);
            colorTexture2D.filterMode = FilterMode.Point;
            loadColorTexture2D();

            GetComponent<CameraHandler>().enabled = true;


        }
        public void texutreReading()
        {
            bool isIndexingDone = true;
            int listCounter = 0;
            int index = 0;
            int textCounter = 0;
            int key = 0;
            string text = null;


            spriteController.GetChild(0).GetComponent<SpriteRenderer>().sprite = Sprite.Create(colorTexture2D, new Rect(0, 0, colorTexture2D.width, colorTexture2D.height), new Vector2(0.5f, 0.5f), 1);
            Color originaColor;
            Color color;
            GameObject currentGameobject = null;
            for (int y = 0; y < textureSize.y; y++)
            {
                if (key / 2500 == textCounter)
                {
                    if (currentGameobject != null)
                    {
                        currentGameobject.GetComponent<Text>().text = text;
                    }
                    currentGameobject = Instantiate(textPrefab, canvas);
                    currentGameobject.name = "Font";
                    currentGameobject.transform.position = new Vector2(0f, .285f) - new Vector2(offset.x, offset.y - y);
                    text = null;
                    textCounter++;
                }
                for (int x = 0; x < textureSize.x; x++)
                {
                    key = ((y * (int)textureSize.x) + x);
                    highlightedTexture2D.SetPixel(x, y, Color.clear);
                    originaColor = originalTexture2D.GetPixel(x, y);

                    color = colorTexture2D.GetPixel(x, y);

#if UNITY_EDITOR
                    if (isIndexingDone)
                    {
                        if (originaColor.a >= 0.1f && originaColor.a <= 0.9f)
                        {
                            isIndexingDone = false;
                        }
                    }
#endif
                    if (originaColor.a >= 0.5f)
                    {


                        originaColor.r = (Mathf.Round(originaColor.r * 10f) / 10f);
                        originaColor.g = (Mathf.Round(originaColor.g * 10f) / 10f);
                        originaColor.b = (Mathf.Round(originaColor.b * 10f) / 10f);
                        originaColor.a = (Mathf.Round(originaColor.a * 10f) / 10f);

                        color.r = (Mathf.Round(color.r * 10f) / 10f);
                        color.g = (Mathf.Round(color.g * 10f) / 10f);
                        color.b = (Mathf.Round(color.b * 10f) / 10f);
                        color.a = (Mathf.Round(color.a * 10f) / 10f);



                        if (!isColorTexture2DExist)
                        {
                            colorTexture2D.SetPixel(x, y, Color.clear);
                            color = Color.clear;
                        }

                        if (colorTrack.ContainsKey(originaColor))
                        {
                            index = colorTrack[originaColor];
                        }
                        else
                        {

                            index = listCounter;
                            colorTrack.Add(originaColor, index);
                            mapping.Add(new List<int>());
                            colorCountList.Add(0);

                            GameObject colorButton = Instantiate(colorButtonPrefab, colorButtonList);
                            colorButton.GetComponent<Image>().color = originaColor;
                            colorButton.GetComponent<Button>().onClick.AddListener(colorSelection);
                            Text currentText = colorButton.transform.GetChild(0).GetComponent<Text>();
                            currentText.text = index.ToString();
                            currentText.color = fontColorCalculation(originaColor);
                            listCounter++;

                        }
                        totalPixels += 1;
                        colorCountList[index] += 1;
                        if (!(originaColor.Equals(color)))  // We  are only interested to create  text for those pixels which are not colored.
                        {
                            mapping[index].Add(key);

                            if (index > 9 && index < 100)
                                text += " " + index + " ";
                            else if (index >= 100)
                                text += index;

                            else
                                text += "  " + index + "  ";
                        }
                        else
                        {
                            totalColorPixels++;
                            text += "      ";           //  This pixel is already colored
                        }
                    }
                    else
                    {
                        text += "      ";
                        if (!isColorTexture2DExist)
                        {
                            colorTexture2D.SetPixel(x, y, Color.white);
                            color = Color.white;
                        }
                    }
                }
                text += "\n";
            }
#if UNITY_EDITOR
            if (isIndexingDone == false)
            {
                Debug.LogError("Indexing not done");
            }


#endif
            currentGameobject.GetComponent<Text>().text = text;
            highlightedTexture2D.Apply();
            if (!isColorTexture2DExist)
            {
                colorTexture2D.Apply();
            }
            isTextureComplete = true;
            for (int i = 0; i < mapping.Count; i++)
            {
                if (mapping[i].Count == 0)
                {
                    Transform colorButton = colorButtonList.GetChild(i);
                    colorButton.GetChild(0).GetComponent<Text>().text = check;
                    colorButton.GetChild(0).GetComponent<Text>().fontSize = 40;
                }
                else
                {
                    if (isTextureComplete)    // For the selection of color button
                    {
                        progressBar.gameObject.SetActive(true);
                        currentColorButton = colorButtonList.GetChild(i);
                        selectcurrentColorNumbers();
                        isTextureComplete = false;
                    }
                }
            }
            if (isTextureComplete)
            {

                done(false);
            }
            completeProgress.fillAmount = ((totalColorPixels * 1f) / totalPixels);

        }

        private void loadColorTexture2D()
        {
            if (File.Exists(fileName))
            {
                IsUserColorTheTexture = true;
                byte[] bytes = File.ReadAllBytes(fileName);
                if (bytes.Length > 0)
                {
                    isColorTexture2DExist = true;
                    colorTexture2D.LoadImage(bytes);
                }
            }
            texutreReading();
        }

        public Button endTurnButton;


        IEnumerator TimeoutEndTurnButton()
        {
            endTurnButton.interactable = false;
            yield return new WaitForSeconds(2f);
            endTurnButton.interactable = true;
        }

        private Color fontColorCalculation(Color color)
        {
            Color tempColor;
            if ((((color.r * 299) + (color.g * 587) + (color.b * 114)) / 1000) > 0.5)
                tempColor = Color.black;
            else
                tempColor = Color.white;
            return tempColor;
        }

        public void gridMapping()
        {
            grid.transform.localScale = new Vector3(textureSize.x, textureSize.y, grid.transform.localScale.z);
            grid.GetComponent<MeshRenderer>().sharedMaterial.mainTextureScale = textureSize;

        }

        private void coloringDetection()
        {
            if (Input.GetMouseButton(0) && Input.touchCount != 2)
            {

                if (cameraHandler.mouseGesture != CameraHandler.MouseGesture.gesture)
                {

                    if (cameraHandler.mouseGesture == CameraHandler.MouseGesture.consectiveColoring)
                    {
                        pixelColoring();
                    }
                    else if (cameraHandler.mouseGesture == CameraHandler.MouseGesture.nothing)
                    {
                        if (Input.GetMouseButtonDown(0))
                        {

                            initialMousePosition = Input.mousePosition;
                        }
                        else
                        {
                            Vector2 distance = Camera.main.ScreenToViewportPoint(initialMousePosition - Input.mousePosition);
                            if ((Mathf.Abs(distance.x) < 0.008f) && (Mathf.Abs(distance.y) < 0.008f))
                            {
                                time += Time.deltaTime;
                                if (time >= 0.32f)
                                {
                                    cameraHandler.mouseGesture = CameraHandler.MouseGesture.consectiveColoring;

                                    brush.SetActive(true);
                                    iTween.PunchScale(brush, Vector3.one, 1f);

                                }
                            }
                            else
                            {
                                cameraHandler.mouseGesture = CameraHandler.MouseGesture.gesture;
                            }
                        }
                    }
                }
            }
            if (Input.GetMouseButtonUp(0))
            {
                if (cameraHandler.mouseGesture == CameraHandler.MouseGesture.nothing)
                {
                    pixelColoring();
                }
                brush.SetActive(false);
                cameraHandler.mouseGesture = CameraHandler.MouseGesture.nothing;
                time = 0f;
            }
        }


        private void pixelColoring()
        {
            if (!isDone)
            {
                Vector2 mouseWorldPosition = Camera.main.ScreenToWorldPoint(new Vector3(Input.mousePosition.x, Input.mousePosition.y, 100f));
                mouseWorldPosition += offset;
                Vector2 pixelPosition = mouseWorldPosition - new Vector2(spriteController.position.x, spriteController.position.y);

                pixelPosition.x = Mathf.Floor(pixelPosition.x);
                pixelPosition.y = Mathf.Floor(pixelPosition.y);


                if ((pixelPosition.x >= 0 && pixelPosition.y >= 0) && (pixelPosition.x < textureSize.x && pixelPosition.y < textureSize.y)) // If user click inside the texture
                {
                    Color color = originalTexture2D.GetPixel((int)pixelPosition.x, (int)pixelPosition.y);
                    Color greyColor = colorTexture2D.GetPixel((int)pixelPosition.x, (int)pixelPosition.y);


                    color.r = (Mathf.Round(color.r * 10f) / 10f);
                    color.g = (Mathf.Round(color.g * 10f) / 10f);
                    color.b = (Mathf.Round(color.b * 10f) / 10f);
                    color.a = (Mathf.Round(color.a * 10f) / 10f);

                    greyColor.r = (Mathf.Round(greyColor.r * 10f) / 10f);
                    greyColor.g = (Mathf.Round(greyColor.g * 10f) / 10f);
                    greyColor.b = (Mathf.Round(greyColor.b * 10f) / 10f);
                    greyColor.a = (Mathf.Round(greyColor.a * 10f) / 10f);

                    if (color.a >= 0.5f)
                    {
                        if (color.Equals(currentColor))
                        {
                            if (!(color.Equals(greyColor)))    // We are interested to color those pixels that are not colored already
                            {


                                IsUserColorTheTexture = true;
                                colorTexture2D.SetPixel((int)pixelPosition.x, (int)pixelPosition.y, color);
                                colorTexture2D.Apply();
                                highlightedTexture2D.SetPixel((int)pixelPosition.x, (int)pixelPosition.y, Color.clear);
                                int key = (int)((pixelPosition.y * originalTexture2D.width) + pixelPosition.x);
                                currentList.Remove(key);
                                totalColorPixels++;
                                progressBar.GetChild(0).GetComponent<Image>().fillAmount = (currentColorCounter - currentList.Count) / currentColorCounter;
                                completeProgress.fillAmount = ((totalColorPixels * 1f) / totalPixels);

                                if (currentList.Count == 0)
                                {
                                    currentColorButton.GetChild(0).GetComponent<Text>().text = check;
                                    currentColorButton.GetChild(0).GetComponent<Text>().fontSize = 40;
                                    isTextureCompletlyColor();

                                }
                            }
                        }
                    }
                }
            }
        }
        public void achievements()
        {
            GlobalValues.ColoredButton += 1;
            PlayerPrefs.SetInt("numberofColorButtonCompleted", (PlayerPrefs.GetInt("numberofColorButtonCompleted", 0) + 1));
            int counter = PlayerPrefs.GetInt("numberofColorButtonCompleted", 0);
            if (counter % 23 == 0 || (counter % 31 == 0 && PlayerPrefs.GetInt("IsSubscriptionValid", 0) == 0))
            {
                Text achievementText = Instantiate(achievementTextPrefab, background);
                Text requiredText = null;
                achievementText.transform.localScale = Vector3.one * 0.33f;
                int offset = 0;

                if (counter % 23 == 0)
                {
                    requiredText = paintbucketText;
                    offset = 100;
                    PlayerPrefs.SetInt("numberofBucketPaint", (PlayerPrefs.GetInt("numberofBucketPaint", 10) + 1));
                    requiredText.text = PlayerPrefs.GetInt("numberofBucketPaint", 10).ToString();
                }

                else
                {
                    if ((counter % 31 == 0))
                    {
                        requiredText = hintText;
                        offset = -100;
                        PlayerPrefs.SetInt("numberofHint", (PlayerPrefs.GetInt("numberofHint", 10) + 1));
                        requiredText.text = PlayerPrefs.GetInt("numberofHint", 10).ToString();
                    }
                }

                iTween.PunchScale(requiredText.transform.parent.parent.gameObject, Vector3.one * 0.5f, 2.5f);
                achievementText.transform.position = requiredText.transform.position;
                iTween.MoveTo(achievementText.gameObject, iTween.Hash("y", requiredText.transform.position.y + offset, "time", 1f, "delay", 0.8f, "onstart", "onStartAchievement", "onstarttarget", gameObject, "onstartparams", achievementText, "oncomplete", "onCompleteAchievement", "oncompletetarget", gameObject, "oncompleteparams", achievementText));
                iTween.ScaleTo(achievementText.gameObject, iTween.Hash("scale", Vector3.one * .85f, "time", 1f, "delay", 0.8f));
            }
        }

        public void onStartAchievement(Text achievementText)
        {
            achievementText.enabled = true;
        }
        public void onCompleteAchievement(Text achievementText)
        {
            Destroy(achievementText.gameObject);
        }

        public void isTextureCompletlyColor()
        {
            isTextureComplete = true;
            int length = mapping.Count;
            for (int i = 0; i < length; i++)
            {
                if (mapping[(currentIndex + i) % length].Count != 0)
                {
                    unSlectPerviousColorNumbers();
                    currentColorButton = colorButtonList.GetChild((currentIndex + i) % length);
                    selectcurrentColorNumbers();
                    isTextureComplete = false;
                    break;
                }

            }
            if (isTextureComplete)
            {
                done(false);
                MusicManager.controller.successSound();
            }
            else
            {
                MusicManager.controller.completionSound();
                achievements();
            }
        }

        public void colorSelection()
        {
            MusicManager.controller.colorButtonSound();
            unSlectPerviousColorNumbers();
            currentColorButton = EventSystem.current.currentSelectedGameObject.transform;
            selectcurrentColorNumbers();
        }

        public void unSlectPerviousColorNumbers()
        {
            if (currentColorButton != null)
            {
                foreach (int value in currentList)
                {
                    highlightedTexture2D.SetPixel(value % (int)textureSize.x, value / (int)textureSize.x, Color.clear);
                }
                currentColorButton.localScale = Vector2.one;
            }
        }
        public void selectcurrentColorNumbers()
        {

            currentIndex = currentColorButton.GetSiblingIndex();

            currentColor = progressBar.GetChild(0).GetComponent<Image>().color = currentColorButton.GetComponent<Image>().color;
            currentIndex = currentColorButton.GetSiblingIndex();

            currentList = mapping[currentIndex];
            currentColorCounter = colorCountList[currentIndex];
            foreach (int value in currentList)
            {
                highlightedTexture2D.SetPixel(value % (int)textureSize.x, value / (int)textureSize.x, highlightColor);
            }
            highlightedTexture2D.Apply();
            currentColorButton.localScale = Vector2.one * 0.85f;
            progressBar.SetParent(currentColorButton, false);
            progressBar.GetChild(0).GetComponent<Image>().fillAmount = (currentColorCounter - currentList.Count) / currentColorCounter;
        }

        public void hint(float time)
        {

            if (canReset)
            {
                MusicManager.controller.click();
                if (PlayerPrefs.GetInt("numberofHint", 10) > 0 || (PlayerPrefs.GetInt("IsSubscriptionValid", 0) == 1))
                {
                    Vector2 pixelPosition = new Vector2(currentList[0] % (int)textureSize.x, currentList[0] / (int)textureSize.x);
                    Vector2 worldPosition = (offset - pixelPosition);
                    worldPosition = worldPosition - (Vector2.one / 2f);

                    iTween.MoveTo(spriteController.gameObject, iTween.Hash("x", worldPosition.x, "y", worldPosition.y, "time", time, "easetype", iTween.EaseType.linear));
                    iTween.ValueTo(gameObject, iTween.Hash("from", Camera.main.orthographicSize, "to", 8f, "onupdate", "changeOrthographicSize", "time", time, "oncomplete", "nowYoucanReset", "easetype", iTween.EaseType.linear));
                    canReset = false;

                    highlightedTexture2D.SetPixel((int)pixelPosition.x, (int)pixelPosition.y, new Color(currentColor.r, currentColor.g, currentColor.b, 0.4f));
                    highlightedTexture2D.Apply();

                    if (perviousHintIndex != currentList[0] && (PlayerPrefs.GetInt("IsSubscriptionValid", 0) == 0))
                    {

                        int numberofHint = (PlayerPrefs.GetInt("numberofHint", 10) - 1);
                        PlayerPrefs.SetInt("numberofHint", numberofHint);

                        if (numberofHint == 0)
                            hintText.text = "Ad";
                        else
                            hintText.text = numberofHint.ToString();
                    }
                    perviousHintIndex = currentList[0];
                }
                else
                {
                    playPrefName = "numberofHint";
                    bonusText = hintText;
                    getpaintBucketsOrHintsOnWatchingAd();
                    //adsPanel.transform.GetChild(0).GetChild(0).GetComponent<Image>().sprite = EventSystem.current.currentSelectedGameObject.GetComponent<Image>().sprite; ;
                    //adsPanel.SetActive(true);
                    //animationManager.panelOpenAnimation(adsPanel);
                }
            }

        }

        public void paintbucket()
        {
            MusicManager.controller.click();
            if (PlayerPrefs.GetInt("numberofBucketPaint", 10) > 0 || (PlayerPrefs.GetInt("IsSubscriptionValid", 0) == 1))///////////////////////////
            {
                if (currentList.Count > 0)
                {
                    IsUserColorTheTexture = true;
                    for (int i = (currentList.Count - 1); i >= 0; i--)
                    {
                        colorTexture2D.SetPixel(currentList[i] % (int)textureSize.x, currentList[i] / (int)textureSize.x, currentColor);
                        totalColorPixels++;
                        currentList.RemoveAt(i);
                    }
                    colorTexture2D.Apply();
                    currentColorButton.GetChild(0).GetComponent<Text>().text = check;
                    currentColorButton.GetChild(0).GetComponent<Text>().fontSize = 40;
                    isTextureCompletlyColor();
                    if ((PlayerPrefs.GetInt("IsSubscriptionValid", 0) == 0))
                    {
                        int numberofBucketPaint = (PlayerPrefs.GetInt("numberofBucketPaint", 10) - 1);
                        PlayerPrefs.SetInt("numberofBucketPaint", numberofBucketPaint);

                        if (numberofBucketPaint == 0)
                            paintbucketText.text = "Ad";
                        else
                            paintbucketText.text = numberofBucketPaint.ToString();
                    }

                    completeProgress.fillAmount = ((totalColorPixels * 1f) / totalPixels);
                }
                else
                {
                    Toast.current.Show("Already colored ", 1.5f);
                }
            }
            else
            {
                //      MusicManager.musicController.click();
                playPrefName = "numberofBucketPaint";
                bonusText = paintbucketText;
                getpaintBucketsOrHintsOnWatchingAd();
                //adsPanel.transform.GetChild(0).GetChild(0).GetComponent<Image>().sprite = EventSystem.current.currentSelectedGameObject.GetComponent<Image>().sprite;
                //adsPanel.SetActive(true);
                //animationManager.panelOpenAnimation(adsPanel);
            }
        }
        public void getpaintBucketsOrHintsOnWatchingAd()
        {


            if (Ads_Script.current != null)
            {
                GameAnalytics.NewAdEvent(GAAdAction.Clicked, GAAdType.RewardedVideo, "admob", GlobalValues.videoID);
                if (Ads_Script.current.ShowRewardedVideoAd())
                {
                    GameAnalytics.NewAdEvent(GAAdAction.Show, GAAdType.RewardedVideo, "admob", GlobalValues.videoID);
                    GoogleMobileAdsDemoScript.VideoDone += rewardofWatchingVideoAds;
                }
                else
                {
                    GameAnalytics.NewAdEvent(GAAdAction.FailedShow, GAAdType.RewardedVideo, "admob", GlobalValues.videoID);
                    Toast.current.Show("Ad is not available", 1.5f);

                }
            }

        }
        public void rewardofWatchingVideoAds(bool isdone)
        {
            if (isdone)
            {
                PlayerPrefs.SetInt(playPrefName, 2);
                bonusText.text = PlayerPrefs.GetInt(playPrefName, 10).ToString();
                GameAnalytics.NewAdEvent(GAAdAction.RewardReceived, GAAdType.RewardedVideo, "admob", GlobalValues.videoID);

            }
            else
            {
                GameAnalytics.NewAdEvent(GAAdAction.Undefined, GAAdType.RewardedVideo, "admob", GlobalValues.videoID);
            }

            GoogleMobileAdsDemoScript.VideoDone -= rewardofWatchingVideoAds;
        }
        public void resetButtonClick(float time)
        {
            MusicManager.controller.click();
            resetWithAnimation(time);
        }

        public void resetWithAnimation(float time)
        {
            if (canReset == true)
            {
                iTween.MoveTo(spriteController.gameObject, iTween.Hash("position", initialPosition, "time", time, "easetype", iTween.EaseType.linear));
                iTween.ValueTo(gameObject, iTween.Hash("from", Camera.main.orthographicSize, "to", initialZoom, "onupdate", "changeOrthographicSize", "time", time, "oncomplete", "nowYoucanReset", "easetype", iTween.EaseType.linear));
                canReset = false;
            }
        }
        public void nowYoucanReset()
        {
            canReset = true;
        }
        public void changeOrthographicSize(float value)
        {
            Camera.main.orthographicSize = value;
            cameraHandler.smoothTransition(value);
            cameraHandler.UpdateTheLimit();

        }

        public void done(bool status)
        {
            isDone = status;
            setIconsVisibility(false);
            resetWithAnimation(0.5f);
            if (isTextureComplete)
            {
                Debug.LogError("a");
                confeti.SetActive(true);
                GameAnalytics.NewDesignEvent(Application.productName + ":" + Application.version + ":Image Completed:" + GlobalValues.categories[GlobalValues.currentCategory] + ":" + GlobalValues.currentModel);
                grid.gameObject.SetActive(false);
                canvas.gameObject.SetActive(false);
            }
            else
            {
                MusicManager.controller.click();
            }

        }

        public void setIconsVisibility(bool isVisible)
        {
            for (int i = 1; i < topIcons.transform.childCount; i++)
            {
                topIcons.transform.GetChild(i).gameObject.SetActive(isVisible);


            }
            rewardObject.SetActive(isVisible);
            spriteController.GetChild(1).gameObject.SetActive(isVisible);
            middleIcons.SetActive(isVisible);
            colorButtonList.parent.gameObject.SetActive(isVisible);
            //  displayBackground.SetActive(!isVisible);
            bottomIcons.transform.localScale = ((Vector3.one) * (System.Convert.ToInt32(!isVisible)));

            if (isVisible == false)
            {
                iTween.MoveFrom(bottomIcons.gameObject, iTween.Hash("x", -500f, "time", 1f, "easetype", iTween.EaseType.spring));

            }

        }

        public void reset()
        {
            spriteController.position = initialPosition;
            Camera.main.orthographicSize = (initialZoom);
        }

        public void back()
        {
            MusicManager.controller.click();
            if (isDone == false)
            {
                if (GlobalValues.ColoredButton > 15 && PlayerPrefs.GetInt("IsSubscriptionValid", 0) == 0)
                {
                    Ads_Script.current.ShowInterstitialAd();
                }

                if (IsUserColorTheTexture)
                {
                    if (GlobalValues.isCameraSelected)
                    {
                        saveTextureToFile(colorTexture2D, "Camera/List/", GlobalValues.cameraListTrack[GlobalValues.currentModel].ToString() + "c");
                        saveTextureToFile(combineTwoTexture(), "Camera/List/", GlobalValues.cameraListTrack[GlobalValues.currentModel].ToString());
                    }
                    else
                    {
                        saveTextureToFile(colorTexture2D, "List/" + GlobalValues.currentCategory, GlobalValues.currentModel.ToString() + "c");
                        saveTextureToFile(combineTwoTexture(), "List/" + GlobalValues.currentCategory, GlobalValues.currentModel.ToString());
                    }
                    progressRecord();
                }

                moveToHomeScreen();
            }
            else
            {
                isDone = false;
                setIconsVisibility(true);
            }
        }

        public void progressRecord()
        {
            string key = GlobalValues.currentCategory + "-" + GlobalValues.currentModel;
            PlayerPrefs.SetFloat("P" + key, (completeProgress.fillAmount * 100f));
            if (!GlobalValues.trackList.Contains(key))
            {
                if (GlobalValues.trackList.Count != 0)
                {
                    GlobalValues.progressString += ',';
                }
                GlobalValues.progressString += key;
                PlayerPrefs.SetString("Progress", GlobalValues.progressString);
                GlobalValues.trackList.Add(key);

            }
            else
            {

                GlobalValues.trackList.Remove(key);
                GlobalValues.trackList.Add(key);

                GlobalValues.progressString = string.Join(",", GlobalValues.trackList);
                PlayerPrefs.SetString("Progress", GlobalValues.progressString);
            }

        }

        public void home()
        {
            MusicManager.controller.click();
            if (GlobalValues.ColoredButton > 15 && PlayerPrefs.GetInt("IsSubscriptionValid", 0) == 0)
            {
                Ads_Script.current.ShowInterstitialAd();
            }
            if (IsUserColorTheTexture)
            {
                if (GlobalValues.isCameraSelected)
                {
                    saveTextureToFile(colorTexture2D, "Camera/List/", GlobalValues.cameraListTrack[GlobalValues.currentModel].ToString() + "c");
                    saveTextureToFile(combineTwoTexture(), "Camera/List/", GlobalValues.cameraListTrack[GlobalValues.currentModel].ToString());
                }
                else
                {
                    saveTextureToFile(colorTexture2D, "List/" + GlobalValues.currentCategory, GlobalValues.currentModel.ToString() + "c");
                    saveTextureToFile(combineTwoTexture(), "List/" + GlobalValues.currentCategory, GlobalValues.currentModel.ToString());
                }
                progressRecord();
            }

            moveToHomeScreen();

        }

        private void moveToHomeScreen()
        {

            SceneManager.UnloadSceneAsync("Main");
            GlobalValues.cameraGameObject.SetActive(true);
            GlobalValues.canvasGameObject.SetActive(true);
            GlobalValues.eventGameObject.SetActive(true);
        }

        public void closeAdsPanel()
        {
            //    MusicManager.musicController.click();
            panelCloseAnimation(adsPanel);
        }

        public void getpaintBucketAndHints()
        {
            GameAnalytics.NewDesignEvent("WatchVideoForHintsandBuckets", 0);
            //      MusicManager.musicController.click();


            if (Ads_Script.current.ShowRewardedVideoAd())
            {

                ClosegetPaintHintPanel();
                GoogleMobileAdsDemoScript.VideoDone += rewardedEvent;

            }



        }
        public void rewardedEvent(bool isdone)
        {

            if (isdone)
            {
                GameAnalytics.NewDesignEvent("RewardVideoForHintsandBuckets", 1);
                if (playPrefName == "numberofHint")
                {
                    Reward(0, 2);
                }
                else
                {
                    Reward(1, 2);
                }

            }

            GoogleMobileAdsDemoScript.VideoDone -= rewardedEvent;
        }
        public void Reward(int index, int amount)
        {

            if (adsPanel.activeInHierarchy)
            { ClosegetPaintHintPanel(); }


            Text achievementText = Instantiate(achievementTextPrefab, background);
            Text requiredText = null;
            achievementText.transform.localScale = Vector3.one * 0.33f;
            achievementText.text = "+" + amount.ToString();
            int offset = 0;
            if (index == 0)
            {
                AdHints(amount);
                requiredText = hintText;
                offset = 100;
                requiredText.text = PlayerPrefs.GetInt("numberofHint", 10).ToString();
            }

            else
            {
                AdPaintBucket(amount);
                requiredText = paintbucketText;
                offset = 100;
                requiredText.text = PlayerPrefs.GetInt("numberofBucketPaint", 10).ToString();
            }
            iTween.PunchScale(requiredText.transform.parent.parent.gameObject, Vector3.one * 0.5f, 2.5f);
            achievementText.transform.position = requiredText.transform.position;
            iTween.MoveTo(achievementText.gameObject, iTween.Hash("y", requiredText.transform.position.y + offset, "time", 1f, "delay", 0.8f, "onstart", "onStartAchievement", "onstarttarget", gameObject, "onstartparams", achievementText, "oncomplete", "onCompleteAchievement", "oncompletetarget", gameObject, "oncompleteparams", achievementText));
            iTween.ScaleTo(achievementText.gameObject, iTween.Hash("scale", Vector3.one * .85f, "time", 1f, "delay", 0.8f));
        }

        public void ClosegetPaintHintPanel()
        {
            getpainthintPanel.SetActive(false);
        }

        public void AdHints(int hints)
        {

            int totalHint = PlayerPrefs.GetInt("numberofHint", 10);
            totalHint += hints;
            PlayerPrefs.SetInt("numberofHint", totalHint);
            hintText.text = totalHint.ToString();

        }
        public void AdPaintBucket(int bucket)
        {

            int totalBucket = PlayerPrefs.GetInt("numberofBucketPaint", 10);
            totalBucket += bucket;
            PlayerPrefs.SetInt("numberofBucketPaint", totalBucket);
            paintbucketText.text = totalBucket.ToString();
        }
        public void showAlertMessage(string message)
        {
            alertMessage.text = message;
            alertMessage.enabled = true;
            CancelInvoke("hideAlertMessage");
            Invoke("hideAlertMessage", 1.5f);
        }
        public void hideAlertMessage()
        {
            alertMessage.enabled = false;
        }

        public void onValuChanged()
        {

        }

        public void privacyPolicy()
        {

            Application.OpenURL("https://nexttechgames.com/privacypolicy/");
        }

        public void termofUse()
        {
            Application.OpenURL("https://nexttechgames.com/terms-of-service/");
        }

        public void share()
        {
            GameAnalytics.NewDesignEvent("ShareEvent", 0);
            MusicManager.controller.click();
            Sharing.sharing.ShareScreenshotWithText(combineTwoTexture());
        }
        public void shareFB(Texture2D texture)
        {
            GameAnalytics.NewDesignEvent("FaceBookShareEvent", 0);
            MusicManager.controller.click();
            Sharing.sharing.ShareScreenshotWithText(combineTwoTexture(), true);
        }
        public void savetoGallery()
        {
            GameAnalytics.NewDesignEvent("SaveToGallery", 0);
            AndroidRuntimePermissions.Permission result = AndroidRuntimePermissions.CheckPermission("android.permission.WRITE_EXTERNAL_STORAGE");
            if (result == AndroidRuntimePermissions.Permission.Granted)
            {
                MusicManager.controller.click();
                downloadToGallery();

            }
            else if (result == AndroidRuntimePermissions.Permission.ShouldAsk)
            {
                result = AndroidRuntimePermissions.RequestPermission("android.permission.WRITE_EXTERNAL_STORAGE");
                if (result == AndroidRuntimePermissions.Permission.Granted)
                {
                    downloadToGallery();
                }
            }
            else
            {
                AndroidRuntimePermissions.OpenSettings();
            }
        }
        public void downloadToGallery()
        {

            if (NativeGallery.SaveImageToGallery(combineTwoTexture(), Application.productName, Application.productName + "_" + System.DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss") + ".png") == NativeGallery.Permission.Granted)
            {
                Toast.current.Show("Saved to Gallery ", 1.5f);
            }
        }
        private Texture2D combineTwoTexture()
        {
            Texture2D requiredTexture2D = new Texture2D((int)textureSize.x, (int)textureSize.y, TextureFormat.ARGB32, false);
            requiredTexture2D.filterMode = FilterMode.Point;
            for (int y = 0; y < textureSize.y; y++)
            {
                for (int x = 0; x < textureSize.x; x++)
                {
                    if (colorTexture2D.GetPixel(x, y).a > 0.5f)
                    {
                        requiredTexture2D.SetPixel(x, y, colorTexture2D.GetPixel(x, y));
                    }
                    else
                    {
                        requiredTexture2D.SetPixel(x, y, greyTexture2D.GetPixel(x, y));
                    }
                }
            }
            requiredTexture2D.Apply();
            if (GlobalValues.isCameraSelected)
            {
                //    GlobalValues.sprite= Sprite.Create(requiredTexture2D, new Rect(0, 0, requiredTexture2D.width, requiredTexture2D.height), new Vector2(1.0f, 1.0f));
            }
            else
            {
                GlobalValues.sprite = Sprite.Create(requiredTexture2D, new Rect(0, 0, requiredTexture2D.width, requiredTexture2D.height), new Vector2(1.0f, 1.0f));
            }
            return requiredTexture2D;
        }

        private void saveTextureToFile(Texture2D texture, string folderName, string fileName)
        {
            DirectoryInfo dataDir = new DirectoryInfo(Application.persistentDataPath + "/" + folderName);

            if (dataDir.Exists == false)
            {
                dataDir.Create();
            }

            string path = Application.persistentDataPath + "/" + folderName + "/" + fileName + ".png";
            var bytes = texture.EncodeToPNG();
            File.WriteAllBytes(path, bytes);

        }

        private bool CheckForInternet()
        {
            string HtmlText = GetHtmlFromUri("http://google.com");
            if (HtmlText == "")
            {
                return false;
            }
            else
            {
                return true;
            }
        }

        public string GetHtmlFromUri(string resource)
        {
            string html = string.Empty;
            HttpWebRequest req = (HttpWebRequest)WebRequest.Create(resource);
            try
            {
                using (HttpWebResponse resp = (HttpWebResponse)req.GetResponse())
                {
                    bool isSuccess = (int)resp.StatusCode < 299 && (int)resp.StatusCode >= 200;
                    if (isSuccess)
                    {
                        using (StreamReader reader = new StreamReader(resp.GetResponseStream()))
                        {
                            //We are limiting the array to 80 so we don't have
                            //to parse the entire html document feel free to 
                            //adjust (probably stay under 300)
                            char[] cs = new char[80];
                            reader.Read(cs, 0, cs.Length);
                            foreach (char ch in cs)
                            {
                                html += ch;
                            }
                        }
                    }
                }
            }
            catch
            {
                return "";
            }
            return html;
        }

        public void panelCloseAnimation(GameObject panel)
        {
            iTween.ScaleTo(panel.transform.GetChild(0).gameObject, iTween.Hash("scale", Vector3.zero, "time", 0.2f, "easetype", iTween.EaseType.linear, "oncomplete", "setActiveFalse", "oncompletetarget", gameObject, "oncompleteparams", panel));

        }
        public void setActiveFalse(GameObject panel)
        {
            panel.gameObject.SetActive(false);
        }



    }
}
