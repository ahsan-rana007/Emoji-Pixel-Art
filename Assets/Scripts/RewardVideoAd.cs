using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using GameAnalyticsSDK;
using PixelArtProject;

public class RewardVideoAd : MonoBehaviour
{
    [SerializeField] private Sprite[] sprites;
    [SerializeField] private GameObject rewardObject;
    private GameManager gameManager;
    private float timer = 0f;
    int randomReward = 0;


    bool isRewardActive = false;

    private void Start()
    {
        GameAnalytics.Initialize();
        gameManager = Camera.main.GetComponent<GameManager>();
    }


    private void Update()
    {
        if (Ads_Script.current.IsRewardAdReady() && !Ads_Script.RemoveAds)
        {
            if (isRewardActive)
            {
                timer -= Time.deltaTime;
                if (timer <= -10)
                    HideReward();
            }
            else
            {
                timer += Time.deltaTime;
                if (timer >= 10)
                    ShowRandomReward();
            }
        }
    }


    private void ShowRandomReward()
    {
        isRewardActive = true;
        // rewardObject.SetActive(true);
        rewardObject.transform.localScale = Vector3.zero;
        randomReward = Random.Range(0, 2);
        rewardObject.transform.GetChild(0).GetComponent<Image>().sprite = sprites[randomReward];
        iTween.ScaleTo(rewardObject, iTween.Hash("scale", Vector3.one, "time", 0.5f, "easetype", iTween.EaseType.linear, "oncomplete", "OnCompleteShow", "oncompletetarget", gameObject));
    }


    public void OnCompleteShow()
    {
        iTween.PunchRotation(rewardObject, iTween.Hash("z", 10, "time", 1f, "easetype", iTween.EaseType.linear, "looptype", iTween.LoopType.pingPong));
    }


    public void GetReward()
    {
        GameAnalytics.NewDesignEvent("RandomRewardEvent", 0);
        if (Ads_Script.current.ShowRewardedVideoAd())
        {

            GoogleMobileAdsDemoScript.VideoDone += rewardedEvent;

        }
        else
        {
            Toast.current.Show("Ad Not Available");
        }
    }

    public void rewardedEvent(bool isdone)
    {

        if (isdone)
        {
            RewardVideoAds();
        }

        GoogleMobileAdsDemoScript.VideoDone -= rewardedEvent;
    }
    public void RewardVideoAds()
    {



        int offset = 0;
        if (randomReward == 0)
        {
            gameManager.Reward(0, 2);

        }

        else
        {
            gameManager.Reward(1, 2);
        }


        HideReward();
    }


    private void HideReward()
    {
        timer = 0;
        isRewardActive = false;
        iTween.ScaleTo(rewardObject, iTween.Hash("scale", Vector3.zero, "time", 0.5f, "easetype", iTween.EaseType.spring));
      
    }

}
