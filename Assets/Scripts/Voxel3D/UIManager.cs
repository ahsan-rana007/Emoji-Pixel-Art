using System.Collections;
using System.IO;
using System.Net;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace VoxelProject
{
    public class UIManager : MonoBehaviour
    {
        public GameObject fireCrackersCamera;
        public GameObject backButton;
        public GameObject bottomIcons;
        public GameManager gameManager;
        public GameObject AdsPanel;
        public Text numberofHint;
        public Text alertMessage;
        private Color currentColor;


        private Texture2D texture = null;
        private Rect rect;


        void Start()
        {
            rect = new Rect(0, 0, Screen.width, Screen.height);
            texture = new Texture2D((int)rect.width, (int)rect.height, TextureFormat.RGB24, false);

        }

        void Update()
        {
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                if (gameManager.colorPallete.activeInHierarchy == true || AdsPanel.activeInHierarchy == true)
                {
                    if (gameManager.colorPallete.activeInHierarchy)
                    {
                        gameManager.saveColor();
                    }
                    else
                    {
                        closeAdsPanel();
                    }
                }
                else
                {
                    Ads_Script.current.ShowInterstitialAd();
                    if (gameManager.videoPlayerObject != null)
                    {
                        if (gameManager.videoPlayerObject.activeInHierarchy == true)
                            moveToHomeScreen();
                    }

                    else
                        gameManager.back();

                }
            }
        }
        private void moveToHomeScreen()
        {
            SceneManager.UnloadSceneAsync("Voxel");
            GlobalValues.cameraGameObject.SetActive(true);
            GlobalValues.canvasGameObject.SetActive(true);
            GlobalValues.eventGameObject.SetActive(true);
        }
        public void back()
        {
            MusicManager.controller.click();
            gameManager.back();
        }

        public void home()
        {
            MusicManager.controller.click();

            if (PlayerPrefs.GetInt("IsSubscriptionValid", 0) == 0)
            {
                Ads_Script.current.ShowInterstitialAd();

            }
            gameManager.setValues(1);

        }

        public void disapperUIbeforeScreenshot()
        {

            backButton.SetActive(false);
            bottomIcons.SetActive(false);
            fireCrackersCamera.SetActive(false);

            currentColor = Camera.main.backgroundColor;
            Camera.main.backgroundColor = Color.white;
        }

        public void apperUIAfterScreenshot()
        {
            backButton.SetActive(true);
            bottomIcons.SetActive(true);

            fireCrackersCamera.SetActive(true);
            Camera.main.backgroundColor = currentColor;
        }

        public void closeAdsPanel()
        {
            MusicManager.controller.click();
            AdsPanel.SetActive(false);
            GlobalValues.isPanelOpen = false;
        }

        public void getpaintBucket()
        {
            MusicManager.controller.click();
            if (CheckForInternet())
            {
                if (Ads_Script.current.ShowRewardedVideoAd())
                {
                    GoogleMobileAdsDemoScript.VideoDone += rewardofWatchingVideoAds;

                    ////////PlayerPrefs.SetInt("numberofBucketPaint", 2);
                    ////////numberofHint.text = PlayerPrefs.GetInt("numberofBucketPaint", 2).ToString();
                    ////////closeAdsPanel();
                }
                else
                {
                    showAlertMessage("Ads are not available.");
                }
            }
            else
            {
                showAlertMessage("Internet is not available.");
            }
        }
        public void rewardofWatchingVideoAds(bool isDone)
        {

            if (isDone)
            {
                PlayerPrefs.SetInt("numberofBucketPaint", 2);
                numberofHint.text = PlayerPrefs.GetInt("numberofBucketPaint", 2).ToString();
                closeAdsPanel();
            }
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

        public void share()
        {
            MusicManager.controller.click();
            disapperUIbeforeScreenshot();
            StartCoroutine("saveCustomizeScreenshot", 0);

        }


        public void downloadImageToGallery()
        {
            MusicManager.controller.click();
            disapperUIbeforeScreenshot();
            StartCoroutine("saveCustomizeScreenshot", 1);

        }

        IEnumerator saveCustomizeScreenshot(int identifer)
        {
            yield return new WaitForEndOfFrame();

            texture.ReadPixels(rect, 0, 0);
            texture.Apply();

            apperUIAfterScreenshot();

            if (identifer == 0)
            {
                Sharing.sharing.ShareScreenshotWithText(texture);
            }

            if (identifer == 1)
            {
                savetoGallery();
            }
        }

        public void savetoGallery()
        {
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

            if (NativeGallery.SaveImageToGallery(texture, Application.productName, Application.productName + "_" + System.DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss") + ".png") == NativeGallery.Permission.Granted)
            {
                Toast.current.Show("Saved to Gallery ", 1.5f);
            }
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
    }
}
