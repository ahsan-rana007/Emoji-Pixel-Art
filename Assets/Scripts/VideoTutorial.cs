
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

public class VideoTutorial : MonoBehaviour
{

    private int identifier = 0;

    public VideoPlayer[] videoPlayer;
    public Toggle gestureVideo;

    public void openTutorialPanel()
    {
        MusicManager.controller.click();   
        openepanel(transform.GetChild(0).gameObject);
        videoPlayer[identifier].Play();
    }

    public void closeTutorialPanel()
    {
        MusicManager.controller.click();     
        videoPlayer[identifier].Stop();
        closepanel(transform.GetChild(0).gameObject);
    }

    public void videoSelection()
    {

        if (gestureVideo.isOn)
        {
            identifier = 1;
        }
        else
        {
            identifier = 0;
        }

        videoPlayer[identifier].Play();
        videoPlayer[1 - identifier].Stop();
 
    }

    public void openepanel(GameObject panel)
    {
        panel.SetActive(true);
        panel.transform.parent.gameObject.SetActive(true);
        panel.transform.localScale = Vector3.one * .5f;
        iTween.ScaleTo(panel, iTween.Hash("time", 0.35f, "scale", Vector3.one, "easetype", iTween.EaseType.easeOutBack));
    }

    public void closepanel(GameObject panel)
    {
        iTween.ScaleTo(panel, iTween.Hash("scale", Vector3.one * .5f, "time", 0.3f, "oncomplete", "deactivePanel", "oncompletetarget", gameObject, "oncompleteparams", panel, "easetype", iTween.EaseType.easeInBack));
    }
    public void deactivePanel(GameObject panel)
    {
        panel.SetActive(false);
        panel.transform.parent.gameObject.SetActive(false);
    }
}
