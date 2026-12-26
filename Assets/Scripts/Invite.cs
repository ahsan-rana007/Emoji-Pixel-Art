using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using GameAnalyticsSDK;
using PixelArtProject;

public class Invite : MonoBehaviour
{
    public Texture2D icon;
    [SerializeField]
    GameObject timerHolder;
    public Text inviteHolderText;
    public GameObject inviteBtn;
    private GameManager gameManager;
    private readonly string prefLasRewardTime = "lastRewardTime";
    DateTime nextRewardTime;
    DateTime currentRewardTime;
  
    // Start is called before the first frame update
    void Start()

    {
        GameAnalytics.Initialize();
        nextRewardTime = DateTime.Parse(PlayerPrefs.GetString(prefLasRewardTime, DateTime.Now.AddDays(-2).ToString()));
        nextRewardTime = nextRewardTime.AddDays(1);
        currentRewardTime = DateTime.Now;
        //RewardStatus();
        gameManager = Camera.main.GetComponent<GameManager>();
    }
    private void Update()
    {
        RewardStatus();
    }
    void OnApplicationPause(bool pause)
    {
        if (!pause)
            RewardStatus();
    }

    public void RewardStatus()
    {
        int inviteStatus = 0;
        inviteStatus = PlayerPrefs.GetInt("InviteStatus");
        if (inviteStatus == 0)
        {
            //inviteHolderText.text = "INVITE!";
            //else if (inviteStatus == 1)
            //{
            timerHolder.SetActive(false);
                PlayerPrefs.SetString(prefLasRewardTime, DateTime.Now.ToString());
                nextRewardTime = DateTime.Now.AddDays(1);
            //}
            //    inviteHolderText.text = "CLAIM!";
          
        }
        else if (inviteStatus == 1)
        {
            timerHolder.SetActive(true);

            int date = PlayerPrefs.GetInt("RewardDate");
            int currentDate = System.DateTime.Now.Day;
            currentRewardTime = DateTime.Now;
            // Debug.LogError("Called To Claimed = 3");
            if (date != currentDate)
            {
                PlayerPrefs.SetInt("InviteStatus", 0);
                RewardStatus();
            }
            else
            {
                //  Debug.LogError("Called To Claimed");
                inviteBtn.GetComponent<Button>().enabled = false;
                if (currentRewardTime < nextRewardTime)
                {
                    currentRewardTime = DateTime.Now;
                    inviteHolderText.text = (nextRewardTime - currentRewardTime).ToString().Substring(0, 8);
                    inviteBtn.GetComponent<Button>().enabled = false;
                    //inviteHolderText.text = "CLAIMED";
                }
                else
                {
                    inviteBtn.GetComponent<Button>().enabled = true;
                }
            }
        }
    }

    void InviteFriend(Texture2D texture)
    {
        Sharing.sharing.ShareScreenshotWithText(icon);
    }

    void ClaimReward()
    {

        gameManager.Reward(0, 4);
        gameManager.Reward(1, 2);
        PlayerPrefs.SetInt("InviteStatus", 1);
        inviteBtn.GetComponent<Button>().enabled = false;

        //PlayerPrefs.SetInt("InviteStatus", 1);
        PlayerPrefs.SetString(prefLasRewardTime, DateTime.Now.ToString());        nextRewardTime = DateTime.Now.AddDays(1);
        int date = System.DateTime.Now.Day;
        PlayerPrefs.SetInt("RewardDate", date);
    }

    public void RewardOnInvite(Texture2D texture)
    {
        GameAnalytics.NewDesignEvent("InviteFriendEvent", 0);
        int inviteStatus = PlayerPrefs.GetInt("InviteStatus");
        if (inviteStatus == 0)
        {
            InviteFriend(texture);

            //Sharing.AppShared = null;
            //Sharing.AppShared += ClaimReward;   // Will work on it once the project start working
            //ClaimReward();
        }
        else
        {


            RewardStatus();
            //ClaimReward();
            //PlayerPrefs.SetInt("InviteStatus", 0);
        }

        Invoke("RewardStatus", 0.5f);
    }
  
}
