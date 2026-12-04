using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerShooting : MonoBehaviour
{
    public GameObject bulletPrefab;
    public Transform firePoint;
    public float bulletSpeed = 20f;
    [SerializeField] private float cooldown = 0.2f;

    private bool puedeDisparar = true;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (!puedeDisparar || bulletPrefab == null || firePoint == null)
        {
            return;
        }

        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
        {
            Disparar();
        }
    }

    private void Disparar()
    {
        GameObject nuevabala = Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);
        nuevabala.GetComponent<Rigidbody>().linearVelocity = firePoint.forward * bulletSpeed;

        StartCoroutine(CooldownDisparo());
    }

    // Corrutina: bloquea el disparo durante "cooldown" segundos.
    private IEnumerator CooldownDisparo()
    {
        puedeDisparar = false;
        yield return new WaitForSeconds(cooldown);
        puedeDisparar = true;
    }
}
