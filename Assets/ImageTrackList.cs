using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ImageTrackList : MonoBehaviour
{
    // public Dictionary<int, int> colorTrack = new Dictionary<int, int>();
    [System.Serializable]
    public struct ImagesTrack
    {
        [SerializeField] public int[] TotalImages;
    }
    public ImagesTrack[] TotalCategories;

    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }

}
