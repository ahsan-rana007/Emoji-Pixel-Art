using UnityEngine;
using UnityEngine.UI;
namespace VoxelProject
{
    public class ColorCompletion : MonoBehaviour
    {

        private int numberofchild, totalchildren;
        private LevelCompletion levelCompletion;
        private Material material;


        public void initilization(Material colorMaterial)
        {
            levelCompletion = transform.parent.gameObject.GetComponent<LevelCompletion>();
            totalchildren = numberofchild = System.Convert.ToInt32(gameObject.name);
            material = colorMaterial;

        }

        public Material getMaterial()
        {
            return material;
        }

        public void setName(string name)
        {
            numberofchild = System.Convert.ToInt32(name);
            gameObject.name = name;
        }

        public void settotalBlocks()
        {
            GlobalValues.colorProgressBar.color = material.color;
            GlobalValues.colorProgressBar.fillAmount = ((totalchildren - numberofchild) / (totalchildren * 1f));
        }

        public void complete()
        {
            numberofchild--;
            gameObject.name = numberofchild.ToString();
            GlobalValues.colorProgressBar.fillAmount = ((totalchildren - numberofchild) / (totalchildren * 1f));
            levelCompletion.complete();   // Also decreasing the counter of parent
            if (numberofchild == 0)
            {    // check same color is completed
                GlobalValues.ColoredButton += 1;
                GlobalValues.paintBucket.tag = "unselected";
                GameManager gameManager = Camera.main.gameObject.GetComponent<GameManager>();
                gameManager.checkButton(transform.GetSiblingIndex());
                gameManager.selectNextColorButton();
            }


        }
    }
}
