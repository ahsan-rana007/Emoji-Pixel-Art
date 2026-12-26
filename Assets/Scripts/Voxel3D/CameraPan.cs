using UnityEngine;
using System.Collections;
using UnityEngine.EventSystems;
namespace VoxelProject
{

    public class CameraPan : MonoBehaviour
    {

        private Camera cam;

        private int percsionFactor;
        // <Variables For Panning>
        private bool isPanning;
        public float panSpeed;
        public int[] cameraPositionBounds;
        // </ Variables For Panning >


        // <Variables For Zooming>
        public float zoomSpeedTouch;
        public float zoomSpeedMouse;
        public int[] cameraZoomBounds;


        private bool isRotating;
        private Vector2[] perviousZoomPositions;
        public float rotationSpeed;
        // </Variables for Zooming >
        private float perviousZoomValue;
        private float currentZoomValue;
        // <Variables for Rotation >
        Vector2 currentTouch, startTouch, perviousTouch;
        // </Variables for Roatation>



        void Awake()
        {
            cam = GetComponent<Camera>();
        }

        void Update()
        {
            if (GlobalValues.isPanelOpen == false)
            {
#if UNITY_EDITOR
			HandleMouse ();
#else
                HandleTouch();
#endif

            }

        }

        void HandleTouch()
        {
            switch (Input.touchCount)
            {
                case 1:                 // Rotating

                    rotateCharacter();
                    break;

                case 2:                    // Zooming
                    isRotating = false;
                    zoomingAndPanning();
                    break;

                default:   // nothing

                    isRotating = false;
                    break;
            }
        }

        void HandleMouse()
        {
            float scroll = Input.GetAxis("Mouse ScrollWheel");
            if (Input.GetMouseButton(0))
            {
                rotateCharacter();

            }
            else if (scroll != 0)
            {
                isRotating = false;
                ZoomCamera(scroll, zoomSpeedMouse);
            }
            else
            {
                isRotating = false;
            }
            panningthroughKeys();


        }
        // Update is called once per frame
        public float speed = 0.1f;
        public void panningthroughKeys()
        {
            if (Input.GetKey(KeyCode.RightArrow))
            {
                transform.position = new Vector3(transform.position.x + speed, transform.position.y, transform.position.z);
            }
            if (Input.GetKey(KeyCode.LeftArrow))
            {
                transform.position = new Vector3(transform.position.x - speed, transform.position.y, transform.position.z);
            }
            if (Input.GetKey(KeyCode.DownArrow))
            {
                transform.position = new Vector3(transform.position.x, transform.position.y - speed, transform.position.z);
            }
            if (Input.GetKey(KeyCode.UpArrow))
            {
                transform.position = new Vector3(transform.position.x, transform.position.y + speed, transform.position.z);
            }
        }



        public void zoomingAndPanning()
        {
            if (EventSystem.current.currentSelectedGameObject == null)
            {
                Vector2[] newZoomPositions = new Vector2[] { Input.GetTouch(0).position, Input.GetTouch(1).position };

                if (Input.GetTouch(1).phase == TouchPhase.Began)
                {
                    perviousZoomPositions = newZoomPositions;

                }
                else
                {

                    float newDistance = Vector2.Distance(newZoomPositions[0], newZoomPositions[1]);
                    float oldDistance = Vector2.Distance(perviousZoomPositions[0], perviousZoomPositions[1]);
                    float offset = newDistance - oldDistance;


                    Vector3 touch1Dir = Input.touches[0].deltaPosition.normalized;
                    Vector3 touch2Dir = Input.touches[1].deltaPosition.normalized;
                    float dotProduct = Vector2.Dot(touch1Dir, touch2Dir);



                    if (dotProduct != 0)
                    {

                        if (dotProduct < 0)
                        {
                            if (isPanning == false)
                            {
                                percsionFactor = 0;
                                ZoomCamera(offset, zoomSpeedTouch);
                            }
                            else
                            {
                                percsionFactor++;
                                if (percsionFactor == 2)
                                {
                                    isPanning = false;
                                    percsionFactor = 0;
                                }
                            }
                        }
                        else
                        {
                            if (isPanning == true)
                            {
                                percsionFactor = 0;
                                panning((newZoomPositions[0] + newZoomPositions[1]) - (perviousZoomPositions[0] + perviousZoomPositions[1]));
                            }
                            else
                            {
                                percsionFactor++;
                                if (percsionFactor == 2)
                                {
                                    isPanning = true;
                                    percsionFactor = 0;
                                }
                            }

                        }
                    }
                    perviousZoomPositions = newZoomPositions;

                }
            }
        }


        public void rotateCharacter()
        {
            Vector2 currentOffset, startOffset;
            if (Input.GetMouseButton(0) && EventSystem.current.currentSelectedGameObject == null && (GlobalValues.isGestureUnlock == true || GlobalValues.isDone == true))
            {


                if (isRotating == true)
                {

                    perviousTouch = currentTouch;
                    currentTouch = Input.mousePosition;

                    startOffset = currentTouch - startTouch;
                    currentOffset = currentTouch - perviousTouch;

                    if (Mathf.Abs(startOffset.x) > 3)
                    {
                        GlobalValues.character.transform.RotateAround(GlobalValues.character.transform.position, Vector3.up, (-currentOffset.x * rotationSpeed));

                    }
                    if (Mathf.Abs(startOffset.y) > 3)
                    {
                        GlobalValues.character.transform.RotateAround(GlobalValues.character.transform.position, Vector3.left, (-currentOffset.y * rotationSpeed));

                    }
                }
                else
                {
                    isRotating = true;
                    currentTouch = startTouch = Input.mousePosition;
                }
            }
        }

        void ZoomCamera(float offset, float speed)
        {

            perviousZoomValue = cam.fieldOfView;
            currentZoomValue = cam.fieldOfView = Mathf.Clamp((cam.fieldOfView - (offset * speed * cam.fieldOfView / 60f)), cameraZoomBounds[0], cameraZoomBounds[1]);
            if ((perviousZoomValue > 50 && currentZoomValue <= 50) && GlobalValues.isGrayScale == true)
            {
                gameObject.GetComponent<GameManager>().convertRGB();
            }
            else if ((perviousZoomValue <= 50 && currentZoomValue > 50) && GlobalValues.isGrayScale == false)
            {
                gameObject.GetComponent<GameManager>().convertGrayScale();
            }
        }

        public void panning(Vector2 directionVector)
        {
            Vector2 cameraPosition;
            cameraPosition = (new Vector2(transform.position.x, transform.position.y) - ((directionVector * panSpeed) * cam.fieldOfView / 60f));

            cameraPosition.x = Mathf.Clamp(cameraPosition.x, -cameraPositionBounds[0], cameraPositionBounds[0]);
            cameraPosition.y = Mathf.Clamp(cameraPosition.y, -cameraPositionBounds[1], cameraPositionBounds[1]);

            transform.position = cameraPosition;
        }

    }
}



