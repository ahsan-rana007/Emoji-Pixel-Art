using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class AdsManager : MonoBehaviour
{
    public List<string> appUrls = new List<string>();

    private int linkLimit = 29;
    public List<int> adsCellRecord;
    public Transform adsTransform;

    void Start()
    {
        initilization();
    }

    public void initilization()
    {

        adsInitlization();
        for (int i = 0; i < adsCellRecord.Count; i++)
        {
            adsCellRecord[i] = PlayerPrefs.GetInt("Ads" + i, i);
            adsTransform.GetChild(i).GetComponent<Image>().sprite = Resources.Load("Ads/" + adsCellRecord[i] + "Ad", typeof(Sprite)) as Sprite;
        }
    }

    public void selection()
    {
        MusicManager.controller.click();
        Transform current = EventSystem.current.currentSelectedGameObject.transform;
        int index = (System.Convert.ToInt32(current.name));


#if UNITY_EDITOR
        Application.OpenURL("http://play.google.com/store/apps/details?id=" + appUrls[adsCellRecord[index]]);
#endif
#if UNITY_ANDROID
        Application.OpenURL("market://details?id=" + appUrls[adsCellRecord[index]]);
#endif

        int max = Mathf.Max(adsCellRecord.ToArray());
        for (int i = 0; i < adsCellRecord.Count; i++)
        {
            max = ((max + 1) % linkLimit);
            if (!adsCellRecord.Contains(max))
            {
                PlayerPrefs.SetInt("Ads" + index, max);
                adsCellRecord[index] = max;
                current.GetComponent<Image>().sprite = Resources.Load("Ads/" + max + "Ad", typeof(Sprite)) as Sprite;
                break;
            }
        }
    }

    public void adsSelection(Transform current)
    {
        int index = (System.Convert.ToInt32(current.name));

#if UNITY_EDITOR
        Application.OpenURL("http://play.google.com/store/apps/details?id=" + appUrls[index]);
#endif
#if UNITY_ANDROID
        Application.OpenURL("market://details?id=" + appUrls[index]);
#endif

    }

    public void adsInitlization()
    {

        appUrls.Add("com.nexttechgamesstudio.emoji.sandbox.number.coloring.book.color.by.number.pixel.art");

        appUrls.Add("com.nexttechgamesstudio.toys.sandbox.number.coloring.book.color.by.number.pixel.art");
        appUrls.Add("com.nexttechgamesstudio.monsters.halloween.sandbox.number.coloring.book.color.by.number.pixel.art");
        appUrls.Add("com.nexttechgamesstudio.learn.color.by.number.pixel.art.abcd.shapes.one.two.three");
        appUrls.Add("com.nexttechgamesstudio.surprise.eggs.sandbox.number.coloring.book.color.by.number.pixel.art");
        appUrls.Add("com.nexttechgamesstudio.easter.sandbox.number.coloring.book");
        appUrls.Add("com.nexttechgamesstudio.supercars.color.by.number.pixel.art.coloring.book");
        appUrls.Add("com.nexttechgamesstudio.robot.sandbox.number.coloring.book.color.by.number.pixel.art");
        appUrls.Add("com.nexttechgamesstudio.musical.instrument.sandbox.number.coloring.book.color.by.number.pixel.art");
        appUrls.Add("com.nexttechgamesstudio.dolls.color.by.number.pixel.art.coloring.book.pages");
        appUrls.Add("com.nexttechgamesstudio.animals.sandbox.number.coloring.book.color.by.number.pixel.art");
        appUrls.Add("com.nexttechgamesstudio.dino.dinasour.sandbox.number.coloring.book.color.by.number.pixel.art");
        appUrls.Add("com.nexttechgamesstudio.dogs.sandbox.number.coloring.book.color.by.number.pixel.art");
        appUrls.Add("com.nexttechgamesstudio.meow.cats.sandbox.number.coloring.book.color.by.number.pixel.art");
        appUrls.Add("com.nexttechgamesstudio.bikes.sandbox.number.coloring.book.color.by.number.pixel.art");
        appUrls.Add("com.nexttechgamesstudio.flowers.sandbox.number.coloring.book.color.by.number.pixel.art");
        appUrls.Add("com.nexttechgamesstudio.fruits.sandbox.number.coloring.book.color.by.number.pixel.art");
        appUrls.Add("com.nexttechgamesstudio.food.sandbox.number.coloring.book.color.by.number.pixel.art");
        appUrls.Add("com.nexttechgamesstudio.food.logos.sandbox.number.coloring.book.color.by.number.pixel.art");
        appUrls.Add("com.nexttechgamesstudio.american.football.logos.sandbox.number.coloring.book.color.by.number.pixel.art");
        appUrls.Add("com.nexttechgamesstudio.american.logos.sandbox.number.coloring.book.color.by.number.pixel.art");
        appUrls.Add("com.nexttechgamesstudio.anime.dolls.pixel.art.color.by.number.pixel.art.sandbox.coloring");
        appUrls.Add("com.nexttechgamesstudio.beauty.sandbox.number.coloring.book.color.by.number");
        appUrls.Add("com.nexttechgamesstudio.dragon.sandbox.number.coloring.book.color.by.number.pixel.art");
        appUrls.Add("com.nexttechgamesstudio.makeup.sandbox.number.coloring.book.color.by.number.pixel.art");
        appUrls.Add("com.nexttechgamesstudio.basketball.logos.sandbox.number.coloring.book.color.by.number.pixel.art");
        appUrls.Add("com.nexttechgamesstudio.bride.groom.color.by.number.pixel.art.coloring");
        appUrls.Add("com.nexttechgamesstudio.cars.sandbox.number.coloring.book.color.by.number.pixel.art");
        appUrls.Add("com.nexttechgamesstudio.birds.sandbox.number.coloring.book.color.by.number.pixel.art");
        appUrls.Add("com.nexttechgamesstudio.butterfly.sandbox.number.coloring.book.color.by.number.pixel.art");

    }
}
