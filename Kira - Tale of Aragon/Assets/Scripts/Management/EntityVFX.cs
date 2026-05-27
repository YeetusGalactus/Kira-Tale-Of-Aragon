using System.Collections;
using UnityEngine;

public class EntityVFX : MonoBehaviour
{
    private SpriteRenderer sr;
    private Material originalMaterial;

    [SerializeField] private Material onDamageMaterial;
    [SerializeField] private float onDamageMaterialDuration;
    private Coroutine onDamageVfxCo;

    private void Awake() {
        sr = GetComponent<SpriteRenderer>();
        originalMaterial = sr.material;
    }

    public void PlayOnDamageVFX() {
        if(onDamageVfxCo != null) {
            StopCoroutine(OnDamageVfxCO());
        }
        onDamageVfxCo = StartCoroutine(OnDamageVfxCO());
    }

    private IEnumerator OnDamageVfxCO() {
        sr.material = onDamageMaterial;

        yield return new WaitForSeconds(onDamageMaterialDuration);

        sr.material = originalMaterial;

    }

}
