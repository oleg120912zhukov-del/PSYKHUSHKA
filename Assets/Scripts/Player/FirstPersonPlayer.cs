using UnityEngine;

namespace Psykhushka {
    [RequireComponent(typeof(CharacterController))]
    public class FirstPersonPlayer : MonoBehaviour {
        [SerializeField] Transform cameraPivot;
        [SerializeField] float walkSpeed = 2.4f, runSpeed = 3.8f, lookSensitivity = 0.12f;
        [SerializeField] float gravity = -18f;
        CharacterController cc;
        Vector2 move, look;
        float pitch, verticalSpeed;
        bool running;
        void Awake() { cc = GetComponent<CharacterController>(); }
        void Update() {
#if UNITY_EDITOR || UNITY_STANDALONE
            move = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
            look = new Vector2(Input.GetAxis("Mouse X"), Input.GetAxis("Mouse Y")) * 12f;
            running = Input.GetKey(KeyCode.LeftShift);
#endif
            if (cc.isGrounded && verticalSpeed < 0) verticalSpeed = -2f;
            verticalSpeed += gravity * Time.deltaTime;
            Vector3 planar = transform.TransformDirection(new Vector3(move.x, 0, move.y).normalized) * (running ? runSpeed : walkSpeed);
            planar.y = verticalSpeed;
            cc.Move(planar * Time.deltaTime);
            transform.Rotate(0, look.x * lookSensitivity, 0);
            pitch = Mathf.Clamp(pitch - look.y * lookSensitivity, -78, 78);
            if (cameraPivot) cameraPivot.localRotation = Quaternion.Euler(pitch, 0, 0);
            look = Vector2.zero;
        }
        public void SetMove(Vector2 value) => move = Vector2.ClampMagnitude(value, 1);
        public void SetLook(Vector2 value) => look = value;
        public void SetRunning(bool value) => running = value;
        public void ClearLook() => look = Vector2.zero;
    }
}
