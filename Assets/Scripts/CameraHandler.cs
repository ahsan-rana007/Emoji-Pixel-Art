using System.Collections;
using PixelArtProject;
using UnityEngine;
using UnityEngine.EventSystems;

public class CameraHandler : MonoBehaviour
{
    //PUBLIC VARIABLES
    public SpriteRenderer ReferenceImage;


    // private Variables 
    //  Color gridColor;
    float screenRatio;

    float xRatio;
    float yRatio;


    float minX, minY, maxX, maxY;
    float default_minX, default_minY, default_maxX, default_maxY;
    float default_OrthSize;
    Vector2 lastMouseWorldPos;
    Vector3 LastFinger1Pos;
    Vector3 LastFinger2Pos;

    bool isPanning;

    public enum MouseGesture { nothing, gesture, consectiveColoring };
    public MouseGesture mouseGesture = MouseGesture.nothing;



    void Start()
    {
        screenRatio = Screen.width / (float)Screen.height;
        CameraInitialization();
    }


    void Update()
    {

        if (EventSystem.current.currentSelectedGameObject == null)
        {
            if (Input.touchSupported)
            {
                handleTouch();
            }
            else
            {
                handleMouse();
            }
        }
    }

    void handleTouch()
    {
        switch (Input.touchCount)
        {
            case 2:
                if (mouseGesture == MouseGesture.consectiveColoring)
                {
                    GetComponent<GameManager>().brush.SetActive(false);
                }
                mouseGesture = MouseGesture.gesture;
                touching();
                isPanning = false;
                break;
            default:
                if (mouseGesture == MouseGesture.gesture)
                {
                    pannning();
                    isPanning = true;
                }
                else
                {
                    isPanning = false;
                }
                break;
        }
    }

    void handleMouse()
    {
        if (mouseGesture == MouseGesture.gesture)
        {
            pannning();
            isPanning = true;
        }
        else
        {
            isPanning = false;
        }

        float offset = Input.GetAxis("Mouse ScrollWheel");
        if (offset != 0)
        {
            offset *= 4f;
            if (mouseGesture == MouseGesture.consectiveColoring)
            {
                GetComponent<GameManager>().brush.SetActive(false);
            }
            mouseGesture = MouseGesture.gesture;
            zoomingCamera(offset);
            isPanning = false;
        }

    }

    void CameraInitialization()
    {

        default_OrthSize = Camera.main.orthographicSize;

        minX = default_minX = ReferenceImage.bounds.min.x;
        minY = default_minY = ReferenceImage.bounds.min.y;
        maxX = default_maxX = ReferenceImage.bounds.max.x;
        maxY = default_maxY = ReferenceImage.bounds.max.y;

        xRatio = (Camera.main.WorldToViewportPoint(new Vector3(maxX, minY, 0f)) - Camera.main.WorldToViewportPoint(new Vector3(minX, minY, 0f))).x;
        yRatio = (Camera.main.WorldToViewportPoint(new Vector3(maxX, maxY, 0f)) - Camera.main.WorldToViewportPoint(new Vector3(maxX, minY, 0f))).y;

    }

    private void touching()
    {
        if (Input.GetTouch(0).phase == TouchPhase.Began || Input.GetTouch(1).phase == TouchPhase.Began)
        {
            LastFinger1Pos = Input.GetTouch(0).position;
            LastFinger2Pos = Input.GetTouch(1).position;
        }
        Vector3 currentFinger1Pos = Input.GetTouch(0).position;
        Vector3 currentFinger2Pos = Input.GetTouch(1).position;
        float _lastDistance = Vector3.Distance(LastFinger1Pos, LastFinger2Pos);
        float _currentDistance = Vector3.Distance(currentFinger1Pos, currentFinger2Pos);
        float offset = _currentDistance - _lastDistance;
        zoomingCamera(offset);

        LastFinger1Pos = currentFinger1Pos;
        LastFinger2Pos = currentFinger2Pos;
    }

    void zoomingCamera(float offset)
    {
        Camera.main.orthographicSize = Mathf.Clamp(Camera.main.orthographicSize -= (offset / 15), 8, default_OrthSize);
        smoothTransition(Camera.main.orthographicSize);
        UpdateTheLimit();
        ZommingOutResettingImage();
    }

    private void pannning()
    {
        if (Input.GetMouseButtonDown(0))
        {
            lastMouseWorldPos = Camera.main.ScreenToWorldPoint(new Vector3(Input.mousePosition.x, Input.mousePosition.y, 100f));
        }
        if (Input.GetMouseButton(0))
        {
            if (isPanning == false)
            {
                lastMouseWorldPos = Camera.main.ScreenToWorldPoint(new Vector3(Input.mousePosition.x, Input.mousePosition.y, 100f));
            }
            else
            {
                Vector2 CurrentWorldMousePos = Camera.main.ScreenToWorldPoint(new Vector3(Input.mousePosition.x, Input.mousePosition.y, 100f));
                Vector2 direction = CurrentWorldMousePos - lastMouseWorldPos;

                if (direction.x < 0)
                {
                    if (minX <= ReferenceImage.bounds.min.x + direction.x)
                    {
                        ReferenceImage.transform.position = new Vector3(ReferenceImage.transform.position.x + direction.x, ReferenceImage.transform.position.y, 0);
                    }
                }
                else if (direction.x > 0)
                {
                    if (maxX >= ReferenceImage.bounds.max.x + direction.x)
                    {
                        ReferenceImage.transform.position = new Vector3(ReferenceImage.transform.position.x + direction.x, ReferenceImage.transform.position.y, 0);
                    }
                }
                if (direction.y < 0)
                {
                    if (minY <= ReferenceImage.bounds.min.y + direction.y)
                    {
                        ReferenceImage.transform.position = new Vector3(ReferenceImage.transform.position.x, ReferenceImage.transform.position.y + direction.y, 0);
                    }
                }
                else if (direction.y > 0)
                {
                    if (maxY >= ReferenceImage.bounds.max.y + direction.y)
                    {
                        ReferenceImage.transform.position = new Vector3(ReferenceImage.transform.position.x, ReferenceImage.transform.position.y + direction.y, 0);
                    }
                }
                lastMouseWorldPos = CurrentWorldMousePos;
            }

        }
    }

    public void UpdateTheLimit()
    {
        float diff = default_OrthSize - Camera.main.orthographicSize;

        minX = default_minX - (diff * screenRatio * xRatio);
        minY = default_minY - (diff * yRatio);
        maxX = default_maxX + (diff * screenRatio * xRatio);
        maxY = default_maxY + (diff * yRatio);

    }
    private void ZommingOutResettingImage()
    {
        if (ReferenceImage.bounds.min.x < minX)
        {
            ReferenceImage.transform.position += new Vector3(Mathf.Abs(ReferenceImage.bounds.min.x - minX), 0, 0);
        }
        if (ReferenceImage.bounds.max.x > maxX)
        {
            ReferenceImage.transform.position -= new Vector3(Mathf.Abs(ReferenceImage.bounds.max.x - maxX), 0, 0);
        }
        if (ReferenceImage.bounds.min.y < minY)
        {
            ReferenceImage.transform.position += new Vector3(0, Mathf.Abs(ReferenceImage.bounds.min.y - minY), 0);
        }
        if (ReferenceImage.bounds.max.y > maxY)
        {
            ReferenceImage.transform.position -= new Vector3(0, Mathf.Abs(ReferenceImage.bounds.max.y - maxY), 0);
        }
    }

    public void smoothTransition(float size)
    {

        float alpha = (((size - 21) * 1) / 17);

        alpha = Mathf.Clamp(alpha, 0f, 1f);

        ReferenceImage.color = new Color(1f, 1f, 1f, alpha);

    }

}
