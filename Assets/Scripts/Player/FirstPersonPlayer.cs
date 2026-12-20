using UnityEngine;

namespace Psykhushka {
    [RequireComponent(typeof(CharacterController))]
    public class FirstPersonPlayer : MonoBehaviour {
        [SerializeField] Transform cameraPivot;
        [SerializeField] float walkSpeed = 2.4f, runSpeed = 3.8f, lookSensitivity = 0.12f;
        [SerializedField] float gravity = -18f;
        CharacterController cc;
        Vector2 move, look;
        float pitch, verticalSpeed;
        bool running;
        void Awake() { cc = GetComponent<CharacterController>(); }
        void Update() {
#if UNITY_EDITOR || UNITY_STANDALONE
            move = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
            look = new Vector2(Input.GetAxis("Mouse X"), Input.GetAxis("Mouse Y")) * 12f;
            running = Input.GetKey(keyCode.LeftShift);
#endif

            if (cc.isGrounded && verticalSpeed < 0) verticalSpeed = -2f;
            verticalSpeed += gravity * Time.deltaTime;
            Vector3 planar = transform.TransformDirection(new Vector3(move.x, 0, move.y).normalized) * (running ? runSpeed : walkSpeed);
            planar.y = verticalSpeed;
            cc.Move(planar * Time.deltaTime);
            transform.Rotate(0, look.x * lookSensitivity, 0);
            pitch = Mathf.Clamp(pitch - lookžH
ˆÛÚÔÙ[œÚ]]š]KMÎÎ
NÂˆYˆ
Ø[Y\˜T]›Ý
HØ[Y\˜T]›Ý›ØØ[›Ý][ÛˆH]X]\›š[Û‹‘][\Š]Ú
NÂˆËÈÝXÚÛÚÈ\ÈH\‹Y˜YÈ[K›ÝHÛÛ[[Ý\È[œ]˜[YK‚ˆÛÚÈH™XÝÜŒ‹ž™\›ÎÂˆBˆX›XÈ›ÚYÙ][Ý™J™XÝÜŒˆ˜[YJHOˆ[Ý™HH™XÝÜŒ‹Û[\XYÛš]YJ˜[YKJNÂˆX›XÈ›ÚYÙ]ÛÚÊ™XÝÜŒˆ˜[YJHOˆÛÚÈH˜[YNÂˆX›XÈ›ÚYÙ][›š[™Ê›ÛÛ˜[YJHOˆ[›š[™ÈH˜[YNÂˆX›XÈ›ÚYÛX\“ÛÚÊ
HOˆÛÚÈH™XÝÜŒ‹ž™\›ÎÂˆBŸB