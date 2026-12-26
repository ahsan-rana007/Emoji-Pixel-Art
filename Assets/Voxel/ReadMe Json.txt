If you are creating json of model then Must done these temporary changes in scripts:

1) Script "CheckSameColorCompletion", change its start method to Awake...!!!
2) Script "GameManager", In start method change the color list declaration to this line: "colorList = character.GetComponent<CheckLevelCompletion>().colorList;"
3) Script "GameManager, uncomment the character Instantiation line...!!!
4) Script "JsonEditor", Comment the method that called in Invoke...!!!

Redo all these change to play game...!!!