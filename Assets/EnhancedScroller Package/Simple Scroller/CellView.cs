using UnityEngine;
using UnityEngine.UI;
using EnhancedUI.EnhancedScroller;
using System.Linq;
using System.Collections;
using UnityEngine.UI;


namespace EnhancedScrollerDemos.SuperSimpleDemo
{

    public class CellView : EnhancedScrollerCellView
    {

        public Sprite[] sprites;
        private Coroutine[] _loadImageCoroutine = new Coroutine[3];

        public void SetData(int index)
        {
            ImageTrackList trackList = transform.parent.parent.GetComponent<ImageTrackList>();
            for (int i = 0; i < GlobalValues.numberofCellsPerRow; i++)
            {
                _loadImageCoroutine[i] = null;
                int Totalindex = ((index * 3) + i);


                GameObject requiredGameObject = transform.GetChild(i).gameObject;
                Image requiredImage = requiredGameObject.transform.GetChild(0).GetComponent<Image>();
                if (Totalindex < GlobalValues.totalIcons)
                {

                    requiredGameObject.SetActive(true);
                    if ((Totalindex % GlobalValues.VoxelOffset == 0 && Totalindex != 0))
                    {
                        //  offset = 5f;

                        requiredGameObject.tag = "Voxel";
                        int VoxelIndex = Totalindex / GlobalValues.VoxelOffset;
                        requiredGameObject.name = VoxelIndex.ToString();
                        float percentage = PlayerPrefs.GetFloat("V" + GlobalValues.currentCategory + "-" + VoxelIndex.ToString(), 0f);
                        if (percentage > 0f)
                        {

                            var fileName = Application.persistentDataPath + "/List/" + GlobalValues.currentCategory + "/Voxel/" + (VoxelIndex + ".png");
                            _loadImageCoroutine[i] = StartCoroutine(loadingSprite(new WWW("file://" + fileName), requiredImage));

                        }
                        else
                        {

                            requiredImage.sprite = Resources.Load("Images/" + GlobalValues.currentCategory + "/" + VoxelIndex, typeof(Sprite)) as Sprite;
                        }

                        requiredGameObject.transform.GetChild(1).gameObject.SetActive(true);
                        requiredGameObject.transform.GetChild(1).GetComponent<Image>().sprite = sprites[1];
                        //requiredImage.rectTransform.offsetMax = Vector2.one * -(offset);
                        //requiredImage.rectTransform.offsetMin = Vector2.one * offset;
                    }

                    else
                    {

                        int subIndex = Totalindex - (Totalindex / GlobalValues.VoxelOffset);
                        int newIndex = trackList.TotalCategories[GlobalValues.currentCategory].TotalImages[subIndex];
                        requiredGameObject.tag = "Untagged";
                        requiredGameObject.gameObject.name = newIndex.ToString();
                        float percentage = PlayerPrefs.GetFloat("P" + GlobalValues.currentCategory + "-" + newIndex.ToString(), 0f);
                        if (percentage > 0f)
                        {
                            requiredGameObject.transform.GetChild(1).gameObject.SetActive(false);

                            if (percentage == 100f)
                            {
                                requiredImage.sprite = Resources.Load("List/" + GlobalValues.currentCategory + "/Color/" + newIndex, typeof(Sprite)) as Sprite;

                            }
                            else
                            {
                                var fileName = Application.persistentDataPath + "/List/" + GlobalValues.currentCategory + "/" + (newIndex + ".png");
                                _loadImageCoroutine[i] = StartCoroutine(loadingSprite(new WWW("file://" + fileName), requiredImage));

                            }

                        }
                        else
                        {
                            requiredImage.sprite = Resources.Load("List/" + GlobalValues.currentCategory + "/Grey/" + newIndex, typeof(Sprite)) as Sprite;

                            if ((subIndex % 4 == 2 || subIndex % 4 == 3) && PlayerPrefs.GetInt("U" + GlobalValues.currentCategory + "-" + newIndex) == 0 && PlayerPrefs.GetInt("IsSubscriptionValid") == 0)
                            {
                                requiredGameObject.transform.GetChild(1).gameObject.SetActive(true);
                                requiredGameObject.transform.GetChild(1).GetComponent<Image>().sprite = sprites[0];
                            }
                            else
                            {
                                requiredGameObject.transform.GetChild(1).gameObject.SetActive(false);
                            }
                        }
                    }
                }
                else
                {
                    requiredGameObject.SetActive(false);
                }
            }
        }

        public void myWork(int index)
        {
            for (int i = 0; i < GlobalValues.numberofCellsPerRow; i++)
            {
                _loadImageCoroutine[i] = null;
                int subIndex = ((GlobalValues.totalIcons - 1) - ((index * 3) + i));

                GameObject requiredGameObject = transform.GetChild(i).gameObject;
                Image requiredImage = requiredGameObject.transform.GetChild(0).GetComponent<Image>();


                if (subIndex >= 0)
                {

                    requiredGameObject.SetActive(true);
                    requiredGameObject.tag = "Untagged";
                    requiredGameObject.gameObject.name = subIndex.ToString();
                    string key = null;
                    if (GlobalValues.myWorkOption == GlobalValues.MyWorkOption.All)
                    {
                        key = GlobalValues.trackList.ElementAt<string>(subIndex);
                    }
                    else
                    {
                        key = GlobalValues.subtrackList.ElementAt<string>(subIndex);
                    }
                    if (key.Substring(0, 1) == "V")
                    {

                        requiredGameObject.tag = "Voxel";
                        float percentage = PlayerPrefs.GetFloat(key, 0f);

                        key = key.Remove(0, 1);
                        key = key.Replace('-', '/');
                        if (percentage > 0f)
                        {
                            requiredGameObject.transform.GetChild(1).gameObject.SetActive(false);
                            key = key.Insert(key.IndexOf('/'), "/Voxel");
                            var fileName = Application.persistentDataPath + "/List/" + key + ".png";
                            _loadImageCoroutine[i] = StartCoroutine(loadingSprite(new WWW("file://" + fileName), requiredImage));

                        }

                    }
                    else
                    {
                        float percentage = PlayerPrefs.GetFloat("P" + key, 0f);
                        key = key.Replace('-', '/');
                        if (percentage > 0f)
                        {
                            requiredGameObject.transform.GetChild(1).gameObject.SetActive(false);

                            if (percentage == 100f)
                            {
                                key = key.Insert(key.IndexOf('/'), "/Color");
                                requiredImage.sprite = Resources.Load("List/" + key, typeof(Sprite)) as Sprite;
                            }
                            else
                            {
                                var fileName = Application.persistentDataPath + "/List/" + key + ".png";
                                _loadImageCoroutine[i] = StartCoroutine(loadingSprite(new WWW("file://" + fileName), requiredImage));
                            }
                        }
                    }
                }
                else
                {
                    requiredGameObject.SetActive(false);
                }
            }
        }

        public void SetAds(int index)
        {
            for (int i = 0; i < GlobalValues.numberofCellsPerRow; i++)
            {
                _loadImageCoroutine[i] = null;
                int subIndex = ((index * 3) + i);
                GameObject requiredGameObject = transform.GetChild(i).gameObject;
                requiredGameObject.tag = "Ads";
                Image requiredImage = requiredGameObject.transform.GetChild(0).GetComponent<Image>();
                if (subIndex < GlobalValues.totalIcons)
                {
                    requiredGameObject.SetActive(true);
                    requiredGameObject.gameObject.name = subIndex.ToString();
                    requiredImage.sprite = Resources.Load("Ads/" + subIndex + "Ad", typeof(Sprite)) as Sprite;
                    requiredGameObject.transform.GetChild(1).gameObject.SetActive(false);

                }
                else
                {
                    requiredGameObject.SetActive(false);
                }
            }
        }

        public void ClearImage()
        {
            for (int i = 0; i < GlobalValues.numberofCellsPerRow; i++)
            {

                Image requiredImage = transform.GetChild(i).GetChild(0).GetComponent<Image>();
                requiredImage.sprite = null;
            }
        }

        public void WillRecycle()
        {
            for (int i = 0; i < GlobalValues.numberofCellsPerRow; i++)
            {
                if (_loadImageCoroutine[i] != null)
                {
                    StopCoroutine(_loadImageCoroutine[i]);
                }
            }
        }

        IEnumerator loadingSprite(WWW www, Image requiredImage)
        {
            yield return www;
            if (www.text != null && !www.text.Equals(""))
            {

                Texture2D tex = www.texture;
                tex.filterMode = FilterMode.Point;
                requiredImage.sprite = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(1.0f, 1.0f));

            }
        }
    }
}