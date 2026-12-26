using System.Collections;
using System.Collections.Generic;
using System.IO;
using TMPro;
using uCPf;
using UnityEngine;
using UnityEngine.EventSystems;
//////////////using UnityEngine.Experimental.PlayerLoop;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.UI.Extensions.ColorPicker;
using GameAnalyticsSDK;
namespace VoxelProject
{
    public class GameManager : MonoBehaviour
    {

        public GameObject fireCrackers;
        public Font fontAwesome;
        public Transform buttonList;
        public GameObject colorButton;
        public Brush brush;

        public GameObject topIcons;
        public GameObject middleIcons;
        public GameObject bottomIcons;

        public GameObject colorPallete;
        public Transform voxelEffectsParent;
        public ParticleSystem longPressEffect;
        public Material colorMaterial;
        public ColorPickerControl colorPicker;
        // public GameObject Adbutton;
        public Image defaultColorinColorPallete;
        public Image currentColorinColorPallete;

        public Image colorProgressBar;
        public Image modelProgressBar;

        public GameObject paintBucket;
        public Sprite[] paintBucketSprites;

        public GameObject adsPanel;
        public GameObject videoPlayerGameobject;
        public Transform canvasParent;
        public GameObject Coins;
        public GameObject Base;

        public GameObject character;

        private int colorIdentifer = -1;
        private float imageSizeLimit = 280;

        // <List> //
        private List<Color> colorList;
        private List<Color> greyColorList;
        //  <List of Materials>
        private List<Material> greyMaterialList;
        public List<Material> colorMaterialList;

        /// <Reset>
        private Vector3 initialRotation;
        private Vector3 initialPosition;
        private float initialZoom;

        private bool canReset = true;
        private bool isVideoComplete = true;
        private Texture2D texture = null;

        private int totalCells = 0;
        private int colorCells = 0;
        private bool isFirstTimeColorChange = true;
        private Rect rect;

        private GameObject colorPalleteGameobject;

        private float percent;

        public Text paintbucketText;

        public GameObject voxelParentPrefab;
        public GameObject voxelPrefabFirst;
        public GameObject voxelPrefabSecond;
        public GameObject videoPlayerObject;
        public GameObject DoubleCoins;
        public Image AdsBar;
        Color currentcolorinpallete;
        public Transform shaderBase;
        GameObject currentShaderGameObject;
        /// </Reset>

        void Start()
        {

            GlobalValues.brush = brush;
            paintTextureSelection();
            initilization();
            colorPicker.onValueChanged.AddListener(color =>
            {
                changeColor(color);
                currentColorinColorPallete.color = color;
                currentcolorinpallete = color;
            });
            int numberofBucketPaint = PlayerPrefs.GetInt("numberofBucketPaint", 10);
            if (numberofBucketPaint == 0)
                paintbucketText.text = "Ad";
            else
                paintbucketText.text = numberofBucketPaint.ToString();

        }

        void initilization()
        {
            colorList = new List<Color>();
            greyColorList = new List<Color>();
            colorMaterialList = new List<Material>();
            greyMaterialList = new List<Material>();
            GameAnalytics.NewProgressionEvent(GAProgressionStatus.Start, "Voxel" + GlobalValues.categories[GlobalValues.currentCategory], GlobalValues.currentModel);
            GameAnalytics.NewDesignEvent(Application.productName + ":" + Application.version + ":VoxelModelOpen:" + GlobalValues.categories[GlobalValues.currentCategory] + ":" + GlobalValues.currentVoxelModel);
            percent = PlayerPrefs.GetFloat("V" + GlobalValues.currentCategory + "-" + GlobalValues.currentVoxelModel.ToString(), 0f);
            if (PlayerPrefs.GetInt("IsSubscriptionValid") == 1)
            {
                paintbucketText.transform.parent.gameObject.SetActive(false);
            }
            else
            {
                paintbucketText.transform.parent.gameObject.SetActive(true);

            }
            GlobalValues.colorProgressBar = colorProgressBar;
            GlobalValues.modelProgressBar = modelProgressBar;
            GlobalValues.brush = brush;

            GlobalValues.voxelEffectsParent = voxelEffectsParent;
            GlobalValues.longPressEffect = longPressEffect;
            GlobalValues.paintBucket = paintBucket;

            modelCreationFromJSON();

            GlobalValues.character = character;
            initialZoom = Camera.main.fieldOfView;
            initialRotation = character.transform.eulerAngles;
            initialPosition = transform.position;

            if (percent != 0f)
            {
                userSelectedColors();
                StartCoroutine("getValues");

                if (PlayerPrefs.GetFloat("V" + GlobalValues.currentCategory + "-" + GlobalValues.currentVoxelModel.ToString(), 0f) == 100f)
                {
                    onComplete(true);
                }
            }
            else
            {
                defaultColors();
                setButtonsActive();
                selectCurrentColors(0);
            }

            GlobalValues.isGestureUnlock = true;
            GlobalValues.isPanelOpen = false;

            //if (PlayerPrefs.GetInt("IsUserLearning", 0) == 0)
            //{
            //    videoPlayerObject = Instantiate(videoPlayerGameobject, canvasParent);
            //    videoPlayerObject.GetComponent<VideoTutorial>().openTutorialPanel();
            //    PlayerPrefs.SetInt("IsUserLearning", 1);
            //}
        }

        public void dropDownListFunction()
        {
            MusicManager.controller.click();
            if (shaderBase.localScale.x == 0)
            {
                iTween.ScaleTo(shaderBase.gameObject, iTween.Hash("x", 1f, "time", 0.2f));
            }
            if (shaderBase.localScale.x == 1)
            {
                iTween.ScaleTo(shaderBase.gameObject, iTween.Hash("x", 0f, "time", 0.2f));
            }
        }
        public void paintTextureSelection()
        {
            string name = PlayerPrefs.GetString("M" + GlobalValues.currentCategory + "-" + GlobalValues.currentModel.ToString(), "Simple");
            GameObject gameObjet = null;
            if (name == "Simple")
            {

                colorMaterial.shader = Shader.Find("Standard");
                colorMaterial.mainTexture = null;
                gameObjet = shaderBase.GetChild(0).gameObject;
            }
            else
            {
                if (name == "Caryon")
                {
                    colorMaterial.shader = Shader.Find("Shahab/" + name);
                    colorMaterial.mainTexture = Resources.Load("Effects/" + name + "/Texture", typeof(Texture2D)) as Texture2D;
                    gameObjet = shaderBase.GetChild(1).gameObject;
                }
                else if (name == "Glitter")
                {

                    colorMaterial.shader = Shader.Find("Shahab/" + name);
                    colorMaterial.mainTexture = Resources.Load("Effects/" + name + "/Texture", typeof(Texture2D)) as Texture2D;
                    gameObjet = shaderBase.GetChild(2).gameObject;
                }
                else if (name == "Oil")
                {

                    colorMaterial.shader = Shader.Find("Shahab/" + name);
                    colorMaterial.mainTexture = Resources.Load("Effects/" + name + "/Texture", typeof(Texture2D)) as Texture2D;
                    gameObjet = shaderBase.GetChild(4).gameObject;
                }
                else if (name == "Water")
                {

                    colorMaterial.shader = Shader.Find("Shahab/" + name);
                    colorMaterial.mainTexture = Resources.Load("Effects/" + name + "/Texture", typeof(Texture2D)) as Texture2D;
                    gameObjet = shaderBase.GetChild(3).gameObject;
                }

            }

            gameObjet.transform.localScale = Vector3.one * 0.94f;
            currentShaderGameObject = gameObjet;
        }
        public void textureColorSelection(GameObject Object)
        {
            MusicManager.controller.click();
            PlayerPrefs.SetString("M" + GlobalValues.currentCategory + "-" + GlobalValues.currentModel.ToString(), Object.name);


            if (Object.name == "Simple")
            {


                for (int i = 0; i < colorMaterialList.Count; i++)
                {
                    colorMaterialList[i].shader = Shader.Find("Standard");
                    colorMaterialList[i].mainTexture = null;
                    Debug.LogError("a" + colorMaterialList[0].shader);
                }

            }
            else
            {

                for (int i = 0; i < colorMaterialList.Count; i++)
                {

                    colorMaterialList[i].shader = Shader.Find("Shahab/" + Object.name);
                    colorMaterialList[i].mainTexture = Resources.Load("Effects/" + Object.name + "/Texture", typeof(Texture2D)) as Texture2D;
                }

            }


            currentShaderGameObject.transform.localScale = Vector3.one;
            Object.transform.localScale = Vector3.one * 0.94f;
            iTween.ScaleTo(shaderBase.gameObject, iTween.Hash("delay", 0.15f, "x", 0f, "time", 0.2f));
            currentShaderGameObject = Object;


        }

        public void modelCreationFromJSON()
        {

            string path = Path.Combine(Application.persistentDataPath, "Json Files/" + GlobalValues.currentCategory + "/" + GlobalValues.currentVoxelModel.ToString() + ".json");
            parentInfo JSONData = JsonUtility.FromJson<parentInfo>(File.ReadAllText(path));

            string[] characterValues = JSONData.ParentValues.Split('|');
            string[] characterScale = characterValues[0].Split(',');

            character.transform.localScale = new Vector3(float.Parse(characterScale[0]), float.Parse(characterScale[1]), float.Parse(characterScale[2]));

            string[] characterPosition = characterValues[1].Split(',');
            character.transform.position = new Vector3(float.Parse(characterPosition[0]), float.Parse(characterPosition[1]), float.Parse(characterPosition[2]));

            string[] characterRotation = characterValues[2].Split(',');
            character.transform.rotation = Quaternion.Euler(float.Parse(characterRotation[0]), float.Parse(characterRotation[1]), float.Parse(characterRotation[2]));
            character = character.transform.GetChild(0).gameObject;

            string[] characterBoundriesValues = JSONData.Boundries.Split('|');

            for (int i = 0; i < characterBoundriesValues.Length; i++)
            {
                string[] characterBoundry = characterBoundriesValues[i].Split(',');
                character.transform.GetChild(0).GetChild(i).localPosition = new Vector3(float.Parse(characterBoundry[0]), float.Parse(characterBoundry[1]), float.Parse(characterBoundry[2]));
            }

            string[] positionInformation;
            string[] rotationInformation;

            for (int i = 0; i < JSONData.info.Length; i++)
            {

                GameObject voxelParent = Instantiate(voxelParentPrefab, character.transform);
                voxelParent.transform.SetSiblingIndex(character.transform.childCount - 2);
                positionInformation = JSONData.info[i].Positions.Split('|');
                rotationInformation = JSONData.info[i].Rotation.Split('|');

                Material material = Resources.Load<Material>("Models/Materials/" + (i + 1).ToString());
                material.mainTexture = null;
                greyMaterialList.Add(material);
                /// <summary>
                /// Rotation 
                /// </summary>
                /// <returns></returns>
                string[] childRot = rotationInformation[0].Split(',');
                Vector3 rotVector = new Vector3(float.Parse(childRot[0]), float.Parse(childRot[1]), float.Parse(childRot[2]));

                for (int j = 0; j < positionInformation.Length; j++)
                {
                    string[] childPos = positionInformation[j].Split(',');
                    Vector3 posVector = new Vector3(float.Parse(childPos[0]), float.Parse(childPos[1]), float.Parse(childPos[2]));

                    GameObject voxel = null;
                    if (percent == 100f)
                    {
                        voxel = Instantiate(voxelPrefabSecond, voxelParent.transform);
                    }
                    else
                    {
                        voxel = Instantiate(voxelPrefabFirst, voxelParent.transform);
                    }
                    voxel.name = i.ToString();
                    voxel.transform.position = posVector;
                    voxel.transform.rotation = Quaternion.Euler(rotVector);
                    voxel.GetComponent<MeshRenderer>().sharedMaterial = material;
                    totalCells++;
                }
                string[] colorInformation = JSONData.info[i].Color.Split(',');
                Color color = new Color(float.Parse(colorInformation[0]), float.Parse(colorInformation[1]), float.Parse(colorInformation[2]), 1f);
                colorList.Add(color);
                greyColorList.Add(new Color(color.grayscale, color.grayscale, color.grayscale));
                material.color = greyColorList[i];
                voxelParent.name = (voxelParent.transform.childCount).ToString();

                GameObject button = Instantiate(colorButton, buttonList);
                button.GetComponent<Button>().onClick.AddListener(selectColor);

                button.name = i.ToString();
                button.GetComponent<Image>().color = color;
                Text buttonText = button.transform.GetChild(0).GetComponent<Text>();
                buttonText.text = (i + 1).ToString();

                /// Material Instantion  ////
                material = Instantiate(colorMaterial);
                material.color = color;
                character.transform.GetChild(i).GetComponent<ColorCompletion>().initilization(material);
                colorMaterialList.Add(material);

            }
            character.name = totalCells.ToString();
        }

        public void openepanel(GameObject panel)
        {
            panel.SetActive(true);
            panel.transform.localScale = Vector3.one * .5f;
            iTween.ScaleTo(panel, iTween.Hash("time", 0.35f, "scale", Vector3.one, "easetype", iTween.EaseType.easeOutBack));
        }

        public void closepanel(GameObject panel)
        {
            iTween.ScaleTo(panel, iTween.Hash("scale", Vector3.zero/*one * .5f*/, "time", 0.3f, "oncomplete", "deactivePanel", "oncompletetarget", gameObject, "oncompleteparams", panel, "easetype", iTween.EaseType.easeInBack));
        }

        public void selectColor()
        {

            MusicManager.controller.colorButtonSound();
            colorButtonSelection(System.Convert.ToInt32(EventSystem.current.currentSelectedGameObject.name));
        }

        public void defaultColors()
        {
            for (int i = 0; i < character.transform.childCount - 1; i++)
            {
                PlayerPrefs.DeleteKey("C" + GlobalValues.currentCategory + '-' + GlobalValues.currentVoxelModel.ToString() + '-' + i.ToString());
            }
        }

        public void userSelectedColors()
        {
            Color color;
            for (int i = 0; i < character.transform.childCount - 1; i++)
            {
                string value = PlayerPrefs.GetString("C" + GlobalValues.currentCategory + '-' + GlobalValues.currentVoxelModel.ToString() + '-' + i.ToString(), "");
                if (!(string.IsNullOrEmpty(value)))
                {
                    string[] colorValues = value.Split(',');
                    color = new Color(float.Parse(colorValues[0]), float.Parse(colorValues[1]), float.Parse(colorValues[2]));

                    buttonList.GetChild(i).GetComponent<Image>().color = color;
                    colorMaterialList[i].color = color;
                    float greyScaleValue = color.grayscale;
                    greyColorList[i] = new Color(greyScaleValue, greyScaleValue, greyScaleValue);
                    greyMaterialList[i].color = greyColorList[i];

                }
            }
        }

        public void click()
        {
            MusicManager.controller.click();
        }

        public void resetWithAnimation(float time)
        {
            if (canReset == true)
            {
                convertGrayScale();
                iTween.MoveTo(gameObject, iTween.Hash("position", initialPosition, "time", time, "easetype", iTween.EaseType.linear));
                iTween.RotateTo(character, iTween.Hash("rotation", initialRotation, "time", time, "easetype", iTween.EaseType.linear));
                iTween.ValueTo(gameObject, iTween.Hash("from", Camera.main.fieldOfView, "to", initialZoom, "onupdate", "changeFieldOfView", "time", time, "oncomplete", "movetoInitialSize", "easetype", iTween.EaseType.linear));
                canReset = false;
            }
        }

        public void changeFieldOfView(float value)
        {
            Camera.main.fieldOfView = value;
        }

        public void movetoInitialSize()
        {
            canReset = true;
        }

        public void checkButton(int index)
        {

            GameObject button = buttonList.GetChild(index).gameObject;
            Text buttonText = button.GetComponentInChildren<Text>();
            buttonText.font = fontAwesome;
            buttonText.fontSize = 50;
            buttonText.text = "";

        }

        public void colorButtonSelection(int currentColor)
        {

            if (paintBucket.tag == "unselected")
            {
                if (currentColor != colorIdentifer)
                {
                    deselectPerviousColors();
                    selectCurrentColors(currentColor);
                }
                else
                {
                    colorPalleteGameobject = EventSystem.current.currentSelectedGameObject;
                    defaultColorinColorPallete.color = colorList[currentColor];
                    colorPicker.CurrentColor = colorMaterialList[colorIdentifer].color;
                    // colorPicker.Show (colorMaterialList[colorIdentifer].color);
                    colorPicker.CurrentColor = colorMaterialList[colorIdentifer].color;
                    currentColorinColorPallete.color = currentcolorinpallete;
                    colorPallete.transform.localScale = Vector3.one;
                    colorPallete.SetActive(true);
                    openepanel(colorPallete.transform.GetChild(0).gameObject);
                    GlobalValues.isPanelOpen = true;

                }
            }

        }

        public void deselectPerviousColors()
        {

            if (colorIdentifer != -1)
            {
                if (GlobalValues.isGrayScale == false)
                {
                    greyMaterialList[colorIdentifer].color = Color.white;
                }
                Transform block = character.transform.GetChild(colorIdentifer);
                foreach (Transform cell in block)
                {
                    if (cell.tag == "grey")
                    {
                        cell.tag = "empty";

                    }
                }

                Transform currentButton = buttonList.GetChild(colorIdentifer);
                currentButton.transform.localScale = Vector3.one;
            }
        }

        public void selectCurrentColors(int currentColor)
        {
            colorIdentifer = currentColor;

            if (GlobalValues.isGrayScale == false)
            {
                greyMaterialList[colorIdentifer].color = Color.grey;
            }
            Transform block = character.transform.GetChild(currentColor);
            foreach (Transform cell in block)
            {
                if (cell.tag == "empty")
                {
                    cell.tag = "grey";

                }
            }

            block.GetComponent<ColorCompletion>().settotalBlocks();

            Transform currentButton = buttonList.GetChild(colorIdentifer);
            currentButton.transform.localScale = Vector3.one * .87f;
            colorProgressBar.transform.parent.SetParent(currentButton, false);

        }

        public void setValues(int sceneIdentifier)
        {

            if (isVideoComplete == true)
            {

                reset();
                string record = null;

                for (int i = 0; i < character.transform.childCount - 1; i++)
                {
                    Transform parent = character.transform.GetChild(i);
                    record += parent.name + "-";
                    foreach (Transform child in parent)
                    {
                        if (child.tag == "color")
                        {
                            record += 1 + ",";
                        }
                        else
                        {
                            record += 0 + ",";
                        }
                    }
                    record = record.Remove(record.Length - 1);
                    record += ":";
                }

                record = record.Remove(record.Length - 1);
                PlayerPrefs.SetString("S" + GlobalValues.currentCategory + "-" + GlobalValues.currentVoxelModel.ToString(), record);

                colorCells = (totalCells - System.Convert.ToInt32(character.name));
                percent = ((colorCells / (totalCells * 1f)) * 100f);
                PlayerPrefs.SetFloat("V" + GlobalValues.currentCategory + '-' + GlobalValues.currentVoxelModel.ToString(), percent);
                fireCrackers.SetActive(false);

                textureCreation();
                StartCoroutine(saveCustomizeScreenshot(0, sceneIdentifier));

            }
            else
            {
                moveToHomeScreen();
            }
        }

        IEnumerator getValues()
        {

            isVideoComplete = false;
            bool isFirstTime = true;
            float animationSpeed = (float.Parse(character.name) / 120f); // Animation should be complete in 120 frames.
            float animationCounter = 0f;

            int unColorCells = 0;

            string record = PlayerPrefs.GetString("S" + GlobalValues.currentCategory + "-" + GlobalValues.currentVoxelModel.ToString(), "0");
            string[] characterRecord = record.Split(':');

            for (int i = 0; i < character.transform.childCount - 1; i++)
            {

                string[] blockRecords = characterRecord[i].Split('-');
                string[] cellRecords = blockRecords[1].Split(',');

                Transform parent = character.transform.GetChild(i);
                parent.gameObject.GetComponent<ColorCompletion>().setName(blockRecords[0]);
                unColorCells += System.Convert.ToInt32(blockRecords[0]);

                for (int j = 0; j < parent.childCount; j++)
                {

                    Transform child = parent.GetChild(j);

                    if (System.Convert.ToInt32(cellRecords[j]) == 1)
                    {

                        animationCounter++;
                        child.tag = "color";
                        child.GetComponent<MeshRenderer>().material = colorMaterialList[i];
                        if (animationCounter > animationSpeed)
                        {
                            animationCounter = animationCounter - animationSpeed;
                            yield return null;
                        }
                    }

                }
                if (System.Convert.ToInt32(blockRecords[0]) == 0)
                {
                    checkButton(i);
                }
                else
                {
                    if (isFirstTime)
                    {
                        selectCurrentColors(i);
                        isFirstTime = false;
                    }
                }

            }
            character.GetComponent<LevelCompletion>().setName(unColorCells.ToString());
            setButtonsActive();
            isVideoComplete = true;

        }

        public void selectNextColorButton()
        {
            for (int i = 0; i < character.transform.childCount - 1; i++)
            {
                if (System.Convert.ToInt32(character.transform.GetChild(i).name) != 0)
                {
                    colorButtonSelection(i);
                    break;
                }
            }
        }

        private void setButtonsActive()
        {
            if (PlayerPrefs.GetFloat("V" + GlobalValues.currentCategory + "-" + GlobalValues.currentVoxelModel.ToString(), 0f) != 100f)
            {
                colorProgressBar.transform.parent.gameObject.SetActive(true);
            }
            for (int i = 0; i < buttonList.childCount; i++)
            {
                buttonList.GetChild(i).GetComponent<Button>().interactable = true;
            }
            paintBucket.GetComponent<Button>().interactable = true;
        }

        public void openColorPallete()
        {
            MusicManager.controller.click();

            colorPalleteGameobject = EventSystem.current.currentSelectedGameObject;
            //defaultColorinColorPallete.color = Color.white;
            //  colorPicker.Show (Camera.main.backgroundColor);
            //colorPicker.CurrentColor = Camera.main.backgroundColor;
            currentColorinColorPallete.color = currentcolorinpallete;
            colorPicker.CurrentColor = currentcolorinpallete;
            colorPallete.SetActive(true);
            colorPallete.transform.localScale = Vector3.one;
            GlobalValues.isPanelOpen = true;
        }
        bool isDone = false;
        public void done(bool status)
        {
            isDone = status;
            MusicManager.controller.click();
            deselectPerviousColors();
            onComplete(false);
        }

        public void onComplete(bool isComplete)
        {

            setIconsVisibility(false);
            resetWithAnimation(0.5f);

            if (isComplete)
            {

                GameAnalytics.NewDesignEvent(Application.productName + ":" + Application.version + ":VoxelModelCompleted:" + GlobalValues.categories[GlobalValues.currentCategory] + ":" + GlobalValues.currentVoxelModel);

                fireCrackers.SetActive(true);
                //data after completion

            }
            GlobalValues.isDone = true;


        }



        public void setIconsVisibility(bool isVisible)
        {
            for (int i = 1; i < topIcons.transform.childCount; i++)
            {
                topIcons.transform.GetChild(i).gameObject.SetActive(isVisible);
            }
            middleIcons.SetActive(isVisible);
            buttonList.gameObject.SetActive(isVisible);
            paintBucket.SetActive(isVisible);
            shaderBase.parent.gameObject.SetActive(isVisible);
            bottomIcons.transform.localScale = ((Vector3.one) * (System.Convert.ToInt32(!isVisible)));

            if (isVisible == false)
            {
                iTween.MoveFrom(bottomIcons.gameObject, iTween.Hash("x", -500f, "time", 1f, "easetype", iTween.EaseType.spring));

            }

        }

        public void convertGrayScale()
        {
            GlobalValues.isGrayScale = true;
            for (int i = 0; i < character.transform.childCount - 1; i++)
            {

                greyMaterialList[i].mainTexture = null;
                greyMaterialList[i].color = greyColorList[i];
            }

        }

        public void convertRGB()
        {
            GlobalValues.isGrayScale = false;
            for (int i = 0; i < character.transform.childCount - 1; i++)
            {
                greyMaterialList[i].mainTexture = Resources.Load("Models/Textures/" + (i + 1), typeof(Texture)) as Texture;
                greyMaterialList[i].color = Color.white;
                if (i == colorIdentifer && GlobalValues.isDone == false)
                {
                    greyMaterialList[i].color = Color.grey;
                }
            }
        }

        public void changeColor(Color color)
        {
            if (isFirstTimeColorChange == false)
            {
                //currentColorinColorPallete.color = colorPicker.color;
                currentColorinColorPallete.color = color;
                if (string.Equals(colorPalleteGameobject.name, "background"))
                {
                    AdsBar.color = Camera.main.backgroundColor = color;
                }
                else
                {
                    colorProgressBar.color = colorMaterialList[colorIdentifer].color = color;
                    buttonList.GetChild(colorIdentifer).GetComponent<Image>().color = color;
                    float greyScaleValue = color.grayscale;
                    greyColorList[colorIdentifer] = new Color(greyScaleValue, greyScaleValue, greyScaleValue);
                    if (GlobalValues.isGrayScale)
                    {
                        greyMaterialList[colorIdentifer].color = greyColorList[colorIdentifer];
                    }
                }
            }
            else
            {
                isFirstTimeColorChange = false;
            }
        }

        public void saveColor()
        {
            MusicManager.controller.click(); ;
            GlobalValues.isPanelOpen = false;
            colorPallete.transform.localScale = Vector3.zero;
            // colorPallete.SetActive (false);
            if (!(string.Equals(colorPalleteGameobject.name, "background")))
            {
                PlayerPrefs.SetString("C" + GlobalValues.currentCategory + '-' + GlobalValues.currentVoxelModel.ToString() + '-' + colorIdentifer.ToString(), currentcolorinpallete.r.ToString("F2") + ',' + currentcolorinpallete.g.ToString("F2") + ',' + currentcolorinpallete.b.ToString("F2"));

            }
        }

        public void resetColor()
        {
            MusicManager.controller.click();
            if (!(string.Equals(colorPalleteGameobject.name, "background")))
            {
                colorProgressBar.color = colorMaterialList[colorIdentifer].color = colorList[colorIdentifer];
                buttonList.GetChild(colorIdentifer).GetComponent<Image>().color = colorList[colorIdentifer];

                float greyScaleValue = colorList[colorIdentifer].grayscale;
                greyColorList[colorIdentifer] = new Color(greyScaleValue, greyScaleValue, greyScaleValue);
                PlayerPrefs.DeleteKey("C" + GlobalValues.currentCategory + "-" + GlobalValues.currentVoxelModel.ToString() + "-" + colorIdentifer.ToString());
            }
            else
            {
                AdsBar.color = Camera.main.backgroundColor = Color.white;
            }
            colorPallete.transform.localScale = Vector3.zero;
            //colorPallete.SetActive (false);
            GlobalValues.isPanelOpen = false;

        }

        public void back()
        {
            if (GlobalValues.isDone == false)
            {

                MusicManager.controller.click();
                if (PlayerPrefs.GetInt("IsSubscriptionValid") == 0 && GlobalValues.ColoredButton > 10)
                {
                    Ads_Script.current.ShowInterstitialAd();

                }
                setValues(0);

            }
            else
            {
                if (fireCrackers.activeSelf == false)
                {
                    setIconsVisibility(true);
                    selectCurrentColors(colorIdentifer);

                }
                else
                {
                    if (PlayerPrefs.GetInt("IsSubscriptionValid") == 0 && GlobalValues.ColoredButton > 10)
                    {
                        Ads_Script.current.ShowInterstitialAd();

                    }
                    setValues(0);

                }
            }
            GlobalValues.isDone = false;
        }
        public void Home()
        {
            MusicManager.controller.click();
            setValues(0);
        }
        public void reset()
        {

            Camera.main.transform.position = initialPosition;
            character.transform.eulerAngles = initialRotation;
            Camera.main.fieldOfView = (initialZoom);
            AdsBar.color = Camera.main.backgroundColor = Color.white;
            convertGrayScale();
        }
        public void paintbucket()
        {
            MusicManager.controller.colorButtonSound();
            if (paintBucket.tag == "unselected")
            {
                if (PlayerPrefs.GetInt("numberofBucketPaint", 10) > 0 || (PlayerPrefs.GetInt("IsSubscriptionValid", 0) == 1))///////////////////////////
                {
                    Transform parent = character.transform.GetChild(colorIdentifer);
                    int numberofChildren = System.Convert.ToInt32(parent.name);
                    Debug.LogError("a" + numberofChildren);
                    if (numberofChildren == 0)
                    {
                        Toast.current.Show("Cells Already Colored", 1.5f);
                    }
                    else
                    {

                        StartCoroutine("coloringBlockAnimation");


                    }

                }
                else
                {
                    //MusicManager.musicController.click();
                    //playPrefName = "numberofBucketPaint";
                    //bonusText = paintbucketText;
                    getpaintBucketsOrHintsOnWatchingAd();

                }
            }
        }


        public void getpaintBucketsOrHintsOnWatchingAd()
        {


            if (Ads_Script.current != null)
            {
                GameAnalytics.NewAdEvent(GAAdAction.Clicked, GAAdType.RewardedVideo, "admob", GlobalValues.videoID);
                if (Ads_Script.current.ShowRewardedVideoAd())
                {
                    GameAnalytics.NewAdEvent(GAAdAction.Show, GAAdType.RewardedVideo, "admob", GlobalValues.videoID);
                    GoogleMobileAdsDemoScript.VideoDone += rewardWatchingVideoAds;
                }
                else
                {
                    GameAnalytics.NewAdEvent(GAAdAction.FailedShow, GAAdType.RewardedVideo, "admob", GlobalValues.videoID);
                    Toast.current.Show("Ad is not available", 1.5f);

                }
            }

        }
        public void rewardWatchingVideoAds(bool isdone)
        {
            if (isdone)
            {
                //PlayerPrefs.SetInt(playPrefName, 2);
                //bonusText.text = PlayerPrefs.GetInt(playPrefName, 10).ToString();
                //GameAnalytics.NewAdEvent(GAAdAction.RewardReceived, GAAdType.RewardedVideo, "admob", GlobalValues.videoID);

            }
            else
            {
                GameAnalytics.NewAdEvent(GAAdAction.Undefined, GAAdType.RewardedVideo, "admob", GlobalValues.videoID);
            }

            GoogleMobileAdsDemoScript.VideoDone -= rewardWatchingVideoAds;
        }

        IEnumerator coloringBlockAnimation()
        {


            paintBucket.tag = "selected";
            paintBucket.transform.GetChild(1).GetComponent<Image>().sprite = paintBucketSprites[1];
            if (PlayerPrefs.GetInt("IsSubscriptionValid", 0) == 1)
            {
                paintbucketText.text = PlayerPrefs.GetInt("numberofBucketPaint", 10).ToString();
            }
            else
            {
                int remainingBuckets = PlayerPrefs.GetInt("numberofBucketPaint", 10) - 1;
                remainingBuckets = remainingBuckets < 0 ? 0 : remainingBuckets;
                PlayerPrefs.SetInt("numberofBucketPaint", remainingBuckets);
                if (remainingBuckets > 0)
                {
                    paintbucketText.text = PlayerPrefs.GetInt("numberofBucketPaint", 10).ToString();
                }
                else
                {
                    paintbucketText.text = "Ad";
                }

            }

            Transform parent = character.transform.GetChild(colorIdentifer);
            int numberofChildren = System.Convert.ToInt32(parent.name);
            float animationSpeed = (numberofChildren / (numberofChildren / 10f)); // 
            float animationCounter = 0f;
            for (int j = 0; j < parent.childCount; j++)
            {
                Transform child = parent.GetChild(j);
                if (child.tag == "grey")
                {
                    animationCounter++;
                    child.tag = "color";
                    child.GetComponent<MeshRenderer>().material = colorMaterialList[colorIdentifer];
                    parent.GetComponent<ColorCompletion>().complete();
                    if (animationCounter > animationSpeed)
                    {
                        animationCounter = animationCounter - animationSpeed;
                        yield return null;
                    }
                }
            }
            paintBucket.transform.GetChild(1).GetComponent<Image>().sprite = paintBucketSprites[0];
            paintBucket.tag = "unselected";


        }

        IEnumerator saveCustomizeScreenshot(int identifer, int sceneIdentifier)
        {
            yield return new WaitForEndOfFrame();

            texture.ReadPixels(rect, 0, 0);
            texture.Apply();

            if (identifer == 0)
            {

                saveTextureToFile(texture, "List/" + GlobalValues.currentCategory + "/Voxel", GlobalValues.currentVoxelModel.ToString());

                //GlobalValues.listofList[GlobalValues.currentCategory][GlobalValues.currentModel] = Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height), new Vector2(1.0f, 1.0f));
                if (sceneIdentifier == 0)
                {
                    progressRecord();
                    moveToHomeScreen();

                }
                else
                {
                    progressRecord();
                    moveToHomeScreen();

                }

            }
            else if (identifer == 1)
            {
                Sharing.sharing.ShareScreenshotWithText(texture);
            }
            else if (identifer == 2)
            {
                savetoGallery();
            }
        }

        public void progressRecord()
        {
            string key = "V" + GlobalValues.currentCategory + "-" + GlobalValues.currentVoxelModel;
            if (!GlobalValues.trackList.Contains(key))
            {
                if (GlobalValues.trackList.Count != 0)
                {
                    GlobalValues.progressString += ',';
                }
                GlobalValues.progressString += key;
                PlayerPrefs.SetString("Progress", GlobalValues.progressString);
                GlobalValues.trackList.Add(key);
            }
            else
            {

                GlobalValues.trackList.Remove(key);
                GlobalValues.trackList.Add(key);
                GlobalValues.progressString = string.Join(",", GlobalValues.trackList);
                PlayerPrefs.SetString("Progress", GlobalValues.progressString);
            }

        }
        private void moveToHomeScreen()
        {
            GlobalValues.comingfromVoxelScene = true;

            SceneManager.UnloadSceneAsync("Voxel");
            GlobalValues.cameraGameObject.SetActive(true);
            GlobalValues.canvasGameObject.SetActive(true);
            GlobalValues.eventGameObject.SetActive(true);

        }
        private void saveTextureToFile(Texture2D texture, string folderName, string fileName)
        {
            DirectoryInfo dataDir = new DirectoryInfo(Application.persistentDataPath + "/" + folderName);

            if (dataDir.Exists == false)
            {
                dataDir.Create();
            }

            string path = Application.persistentDataPath + "/" + folderName + "/" + fileName + ".png";
            var bytes = texture.EncodeToPNG();
            File.WriteAllBytes(path, bytes);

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
            GameAnalytics.NewDesignEvent(Application.productName + ":" + Application.version + ":DownloadGallery:" + GlobalValues.categories[GlobalValues.currentCategory] + ":" + GlobalValues.currentVoxelModel);

            if (NativeGallery.SaveImageToGallery(texture, Application.productName, Application.productName + "_" + System.DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss") + ".png") == NativeGallery.Permission.Granted)
            {
                Toast.current.Show("Saved to Gallery ", 1.5f);
            }
        }

        public void textureCreation()
        {
            float ratio;
            float x, y, width, height;
            Transform boundary = character.transform.GetChild(character.transform.childCount - 1);

            width = ((Camera.main.WorldToScreenPoint(boundary.GetChild(0).position).x - Camera.main.WorldToScreenPoint(boundary.GetChild(1).position).x));
            height = ((Camera.main.WorldToScreenPoint(boundary.GetChild(2).position).y - Camera.main.WorldToScreenPoint(boundary.GetChild(3).position).y));

            if (width > height)
            {
                ratio = imageSizeLimit / width;
            }
            else
            {
                ratio = imageSizeLimit / height;
            }
            character.transform.localScale *= ratio;

            width = ((Camera.main.WorldToScreenPoint(boundary.GetChild(0).position).x - Camera.main.WorldToScreenPoint(boundary.GetChild(1).position).x));
            height = ((Camera.main.WorldToScreenPoint(boundary.GetChild(2).position).y - Camera.main.WorldToScreenPoint(boundary.GetChild(3).position).y));

            x = (Camera.main.WorldToScreenPoint(boundary.GetChild(1).position)).x;
            y = (Camera.main.WorldToScreenPoint(boundary.GetChild(3).position)).y;

            width = Mathf.Ceil(width);
            height = Mathf.Ceil(height);
            rect = new Rect(x, y, width, height);
            texture = new Texture2D((int)(rect.width), (int)rect.height, TextureFormat.RGB24, false);
            GlobalValues.sprite = Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height), new Vector2(1.0f, 1.0f));

        }
    }
}