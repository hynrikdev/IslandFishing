using UnityEngine;

public class CameraBob : MonoBehaviour
{
    public float walkBobSpeed = 14f;
    public float walkBobAmount = 0.05f;

    public float sprintBobSpeed = 18f;
    public float sprintBobAmount = 0.1f;

    public Transform player;
    public CharacterController controller;

    private float defaultYPos;
    private float timer;

    void Start()
    {
        defaultYPos = transform.localPosition.y;
    }

    void Update()
    {
        if (!controller.isGrounded || controller.velocity.magnitude < 0.1f)
        {
            ResetBob();
            return;
        }

        bool isSprinting = Input.GetKey(KeyCode.LeftShift);

        float bobSpeed = isSprinting ? sprintBobSpeed : walkBobSpeed;
        float bobAmount = isSprinting ? sprintBobAmount : walkBobAmount;

        timer += Time.deltaTime * bobSpeed;
        float newY = defaultYPos + Mathf.Sin(timer) * bobAmount;

        transform.localPosition = new Vector3(
            transform.localPosition.x,
            newY,
            transform.localPosition.z
        );
    }

    void ResetBob()
    {
        timer = 0f;
        transform.localPosition = new Vector3(
            transform.localPosition.x,
            Mathf.Lerp(transform.localPosition.y, defaultYPos, Time.deltaTime * 8f),
            transform.localPosition.z
        );
    }
}
