using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class AnimationManager : MonoBehaviour
{
    
    public Transform title;
    // Start is called before the first frame update
    void Start()
    {
    }

    public bool checkFillAmount() {
        for (int i = 0; i < title.childCount-1; i++)
            {
            if (title.GetChild(i).GetComponent<Image>().fillAmount<1)
                {
                return false;
                }
            } 
        return true;
        }

    public void iconAnimation() {
        iTween.ScaleTo(title.GetChild(title.childCount-1).gameObject, iTween.Hash("scale", Vector3.one, "time", 1f, "easetype", iTween.EaseType.easeOutElastic));
        }

    void Update()
    {
        imageFillAnimation();
    }

    public void panelOpenAnimation(GameObject panel) {
       
        iTween.ScaleTo(panel.transform.GetChild(0).gameObject,iTween.Hash("scale",Vector3.one,"time",0.3f,"easetype",iTween.EaseType.spring));
   }
    
    public void imageFillAnimation() {
        for (int i = 0; i < title.childCount; i++)
            {
            if (i == 0 && title.GetChild(0).GetComponent<Image>().fillAmount < 1)
                {
                title.GetChild(i).GetComponent<Image>().fillAmount += 1.9f * Time.deltaTime;
                }
            else if (i == 1 && title.GetChild(0).GetComponent<Image>().fillAmount == 1)
                {
                title.GetChild(i).GetComponent<Image>().fillAmount += 1.9f * Time.deltaTime;
                }
            else if (i == 2 && title.GetChild(0).GetComponent<Image>().fillAmount == 1 && title.GetChild(1).GetComponent<Image>().fillAmount == 1)
                {
                title.GetChild(i).GetComponent<Image>().fillAmount += 1.9f * Time.deltaTime;
                }
            }
        if (checkFillAmount())
            {
            iconAnimation();
            }

        }
    
   
    
    }
