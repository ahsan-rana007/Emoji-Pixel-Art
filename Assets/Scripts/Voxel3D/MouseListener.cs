using UnityEngine;
using UnityEngine.EventSystems;
namespace VoxelProject
{
    public class MouseListener : MonoBehaviour
    {
        private bool isButtonDown;
        private float time;


        public void OnMouseDown()
        {

            if (PlayerPrefs.GetInt("IsLongPress", 1) == 1)
            {
                if ((gameObject.tag == "grey") && GlobalValues.isPanelOpen == false)
                {
                    isButtonDown = true;
                }
            }
        }

        public void OnMouseOver()
        {

            if (isButtonDown == true)
            {
                time += Time.deltaTime;
                if (time >= 0.25f)
                {
                    GlobalValues.longPressEffect.Play();
                    GlobalValues.isGestureUnlock = false;
                    isButtonDown = false;
                    changeColor(true);
                }
            }

        }

        public void OnMouseUp()
        {

            if (PlayerPrefs.GetInt("IsLongPress", 1) == 1)
            {
                if (GlobalValues.isGestureUnlock == false)
                {
                    //  Destroy(GetComponent<MouseListener>());
                }
                isButtonDown = false;
                time = 0f;
                GlobalValues.isGestureUnlock = true;

            }

            if ((gameObject.tag == "grey" && EventSystem.current.currentSelectedGameObject == null) && GlobalValues.isPanelOpen == false)
            {
                // Destroy(GetComponent<MouseListener>());
                changeColor(false);

            }



        }

        public void OnMouseEnter()
        {

            if ((gameObject.tag == "grey" && GlobalValues.isGestureUnlock == false) && GlobalValues.isPanelOpen == false)
            {
                changeColor(false);
                //Destroy(GetComponent<MouseListener>());

            }
        }
        public void OnComplete()
        {
            iTween.ScaleTo(gameObject, iTween.Hash("scale", Vector3.one * 100f, "time", 0.1f, "easetype", iTween.EaseType.easeInBounce));
        }
        public void changeColor(bool isLongPress)
        {
            MusicManager.controller.colorVoxelSound();
            Material material = transform.parent.GetComponent<ColorCompletion>().getMaterial();
            gameObject.GetComponent<MeshRenderer>().material = material;
            gameObject.tag = "color";
            iTween.ScaleTo(gameObject, iTween.Hash("scale", Vector3.one * 120f, "time", 0.2f, "easetype", iTween.EaseType.easeInBounce, "oncomplete", "OnComplete", "oncompletetarget", gameObject));
            //iTween.PunchScale(gameObject,iTween.Hash("amount",Vector3.one*20f, "time", 0.5f,"easetype", iTween.EaseType.linear));
            transform.parent.GetComponent<ColorCompletion>().complete();
            if (isLongPress)
            {
                GlobalValues.longPressEffect.transform.position = transform.position;
                GlobalValues.longPressEffect.Play();
            }
            else
            {
                ParticleSystem voxelEffect = GlobalValues.requiredVoxelEffect();
                voxelEffect.startColor = material.color;

                if ((!(voxelEffect.isPlaying)) && GlobalValues.time >= 0.08f)
                {
                    voxelEffect.transform.position = transform.position;
                    voxelEffect.Play();
                    GlobalValues.voxelEffectIdentifier = (++GlobalValues.voxelEffectIdentifier) % 8;
                    GlobalValues.time = 0f;

                }

            }

        }

    }
}
