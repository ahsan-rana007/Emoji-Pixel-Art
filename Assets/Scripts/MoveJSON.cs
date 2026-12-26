using UnityEngine;
using System;
using System.IO;

public class MoveJSON : MonoBehaviour
{
    public bool isModelLoadingFromJson = false;

    // Use this for initialization
    void Start()
    {
        float currentVersion = float.Parse(Application.version);
        GlobalValues.isModelLoadingFromJson = isModelLoadingFromJson;
        if (PlayerPrefs.GetFloat("appVersion") < currentVersion)
        {
            string jsonDirectory = Path.Combine(Application.persistentDataPath, "Json Files");

            Directory.CreateDirectory(jsonDirectory);

            for (int allJS = 0; allJS < GlobalValues.totalVoxelModels.Length; allJS++)
            {
                string path = Path.Combine(Application.persistentDataPath, "Json Files/" + allJS.ToString());
                Directory.CreateDirectory(path);

                for (int i = 0; i < GlobalValues.totalVoxelModels[allJS]; i++)
                    moveJSONData("Json Files/" + allJS + "/" + i + ".json");
            }
            PlayerPrefs.SetFloat("appVersion", currentVersion);
        }
    }

    public void moveJSONData(string database)
    {
        string destinationPath = System.IO.Path.Combine(Application.persistentDataPath, database);
        string sourcePath = System.IO.Path.Combine(Application.streamingAssetsPath, database);
        //if DB does not exist in persistent data folder (folder "Documents" on iOS) or source DB is newer then copy it
        //        Debug.LogError(destinationPath);
        if (!System.IO.File.Exists(destinationPath))
        {
            if (sourcePath.Contains("://"))
            {
                // Android	
                WWW www = new WWW(sourcePath);
                // Wait for download to complete - not pretty at all but easy hack for now 
                // and it would not take long since the data is on the local device.
                while (!www.isDone)
                {
                    ;
                }

                if (String.IsNullOrEmpty(www.error))
                {
                    System.IO.File.WriteAllBytes(destinationPath, www.bytes);
                }

            }
            else
            {
                // Mac, Windows, Iphone

                //validate the existens of the DB in the original folder (folder "streamingAssets")
                if (System.IO.File.Exists(sourcePath))
                {
                    //copy file - alle systems except Android
                    System.IO.File.Copy(sourcePath, destinationPath, true);

                }
            }

        }
    }

}



