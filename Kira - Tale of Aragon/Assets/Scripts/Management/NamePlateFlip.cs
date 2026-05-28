using UnityEngine;

public class NamePlateFlip : MonoBehaviour
{
    private Vector3 baseScale;

    private void Awake() {
        baseScale = transform.localScale;
    }

    private void LateUpdate() {
        float parentX = transform.parent.localScale.x;

        transform.localScale = new Vector3(
            baseScale.x * (parentX < 0 ? -1 : 1),
            baseScale.y,
            baseScale.z
        );
    }
}