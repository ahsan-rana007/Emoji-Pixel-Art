
using UnityEngine;

namespace VoxelProject
{
    public class LevelCompletion : MonoBehaviour
    {
        private int numberofchild, totalchildren;

        void Start()
        {
            totalchildren = numberofchild = System.Convert.ToInt32(gameObject.name);
        }

        public void setName(string name)
        {
            numberofchild = System.Convert.ToInt32(name);
            gameObject.name = name;
            GlobalValues.modelProgressBar.fillAmount = ((totalchildren - numberofchild) / (totalchildren * 1f));
        }

        public void complete()
        {
            GlobalValues.modelProgressBar.fillAmount = ((totalchildren - numberofchild) / (totalchildren * 1f));
            numberofchild--;
            gameObject.name = numberofchild.ToString();
            if (numberofchild == 0)
            {
                //GlobalValues.numberofScreenOpen++;
                Camera.main.gameObject.GetComponent<GameManager>().onComplete(true);
            }

        }
    }

}
