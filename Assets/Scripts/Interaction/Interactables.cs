using UnityEngine;

namespace Psykhushka {
    public interface IInteractable { string Prompt { get; } void Interact(); }
    public class PlayerInteractor : MonoBehaviour {
        public Camera viewCamera; public float distance = 2.5f;
        IInteractable current;
        void Update() {
            current = null;
            if (viewCamera && Physics.Raycast(viewCamera.transform.position, viewCamera.transform.forward, out var hit, distance))
                current = hit.collider.GetComponentInParent<IInteractable>();
#if UNITY_EDITOR || UNITY_STANDALONE
            if (Input.GetKeyDown(KeyCode.E)) Interact();
#endif
        }
        public string Prompt => current != null ? current.Prompt : "";
        public void Interact() { if (current != null) current.Interact(); }
    }
    public class KeyPickup : MonoBehaviour, IInteractable {
        public string keyId = "canteen_key";
        public string Prompt => "Взять ключ";
        public void Interact() { if (Inventory.Add(keyId)) Destroy(gameObject); }
    }
    public class LockedDoor : MonoBehaviour, IInteractable {
        public string requiredKey = "canteen_key"; public Transform hinge; public float angle = 90f;
        Quaternion closed, opened; bool isOpen;
        void Start() { if (!hinge) hinge = transform; closed = hinge.localRotation; opened = closed * Quaternion.Euler(0, angle, 0); }
        void Update() { if (hinge) hinge.localRotation = Quaternion.Slerp(hinge.localRotation, isOpen ? opened : closed, Time.deltaTime * 2.5f); }
        public string Prompt => isOpen ? "Дверь открыта" : (Inventory.Has(requiredKey) ? "Открыть дверь" : "Дверь заперта");
        public void Interact() { if (Inventory.Has(requiredKey)) isOpen = true; }
    }
}
