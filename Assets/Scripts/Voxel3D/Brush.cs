using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Brush : MonoBehaviour
{

	public Sprite[] brushSprites; 
	public Image handImage;

	void Start ()
	{
		
		if (PlayerPrefs.GetInt("IsLongPress", 1)==1) {
			gameObject.SetActive (false);		
		}
		transform.localScale = Vector3.one; 
	}

	public void selectBrush ()
	{
		if (GlobalValues.isGestureUnlock) {
			handImage.sprite = brushSprites [0];
		} else {
			handImage.sprite = brushSprites[1];
		}
		GlobalValues.isGestureUnlock = !GlobalValues.isGestureUnlock; 
	}


}
