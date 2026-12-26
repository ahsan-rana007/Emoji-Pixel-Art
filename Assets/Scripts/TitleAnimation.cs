
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TitleAnimation : MonoBehaviour
{
    public List<Color> colorList; 
    private Text text;
    int currentColorIndex = 0 ;
    int nextColorIndex = 1;
    float counter = 0f;
    float factor = 0.04f; 

    void OnEnable()
    {
        text = GetComponent<Text>();
        StartCoroutine("Fade");
    }

    IEnumerator Fade()
    {
        yield return new WaitForSeconds(Random.Range (5f, 10f));
       
        while (1!=2)
        {
            counter += factor; 
            text.color = Color.Lerp(colorList[currentColorIndex], colorList[nextColorIndex], counter);
            yield return null;

            if (counter >=1f)
            {
                counter = 0f; 
                currentColorIndex = nextColorIndex;
                nextColorIndex = (nextColorIndex + 1) % colorList.Count;           
                yield return new WaitForSeconds(Random.Range(5f, 10f));
              
            }           
        }
    }
}
