using UnityEngine;

public class Prj1PlayerCam : MonoBehaviour
{
    private GameObject Player;
    public Transform camTransform;

    public float mouseSensitivity = 2f;
    private float cameraVer = 0f;
    public float smoothSpeed = 100f;
    public Vector3 camOffset;

    private void Start()
    {
        Player = GameObject.FindWithTag("Player");
    }
    // Update is called once per frame
    // Makes the Camera follow the Player by moving the CameraAnchor to the Player's position
    void Update()
    {
        if (Player == null)
        {
            Player = GameObject.FindWithTag("Player");
        }
        // Gets the position of the Player
        Vector3 camPosition = Player.transform.position;
        // Uses Lerp to smooth the transition from its current position to new
        Vector3 camPositionSmooth = Vector3.Lerp(transform.position, camPosition, smoothSpeed * Time.deltaTime);
        // Finally, moves the CameraAnchor to the Player's position
        transform.position = camPositionSmooth;
    }
    // Lateupdate runs immediately update finishes
    // Calls the CameraDirection function
    private void LateUpdate()
    {
        CameraDirection();
    }
    // Rotates the Camera in accordance to mouse position/movement
    // Camera's up and down rotation are constrained
    void CameraDirection()
    {
        // Gets the Mouses X value, its horizontal position on the screen
        float cameraHor = Input.GetAxis("Mouse X") * mouseSensitivity;
        // Rotates the CameraAnchor horizontally
        transform.Rotate(0, cameraHor, 0);
        // Rotates the player to match the Camera's rotation
        // Could also have the Player face the direction of input
        Player.transform.rotation = transform.rotation;
        // Sets the Camera's vertical rotation (Don't remember why it's '-=', I think its the slow it down?)
        cameraVer -= Input.GetAxis("Mouse Y") * mouseSensitivity;
        // Constrains the cameras vertical rotation, preventing the player from looking
        // -too far down or up
        cameraVer = Mathf.Clamp(cameraVer, 25, 45f);
        // Sets the CameraAnchor's rotation
        camTransform.localRotation = Quaternion.Euler(cameraVer, 0, 0);
    }
}
