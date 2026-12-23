using UnityEngine;

public class FirstPersonController : MonoBehaviour
{
    public CharacterController controller;
    public float moveSpeed = 5;
    public float mouseSensitivity = 150;//镜头（鼠标）灵敏度
    private float verticalRotation;
    private float horizontalRotation;
    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;//鼠标隐藏
    }
    
    void Update()
    {
        PlayerMove();
        PlayerRotate();
    }

    //玩家移动
    private void PlayerMove()
    {
        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");
        Vector3 moveDirection = transform.right * horizontal + transform.forward * vertical;
        controller.Move(moveDirection * moveSpeed * Time.deltaTime);
    }

    //玩家镜头旋转
    private void PlayerRotate()
    {
        float mouseX = Input.GetAxis("Mouse X");
        float mouseY = Input.GetAxis("Mouse Y");
        horizontalRotation += mouseX * Time.deltaTime * mouseSensitivity;
        verticalRotation += mouseY * mouseSensitivity * Time.deltaTime * -1;
        transform.eulerAngles = new Vector3(verticalRotation, horizontalRotation, 0);
    }
}
