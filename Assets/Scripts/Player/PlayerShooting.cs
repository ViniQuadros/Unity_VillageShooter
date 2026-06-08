using System.Collections;
using TMPro;
using UnityEngine;

public class PlayerShooting : MonoBehaviour
{
    [Header("Shooting Settings")]
    public float speed = 50f;
    public float fireRate = 0.5f;
    public int currentAmmo = 30;
    public int clipSize = 30;
    public int totalAmmo = 60;
    public int maxAmmo = 60;

    [Header("Shots")]
    public Transform firePoint;
    public GameObject bulletPrefab;

    [Header("UI Settings")]
    public TextMeshProUGUI currentAmmoTxt;
    public TextMeshProUGUI totalAmmoTxt;

    private Animator animator;
    private bool canShoot = true;
    private bool isReloading = false;

    void Awake()
    {
        animator = GetComponent<Animator>();
    }

    private void Start()
    {
        currentAmmoTxt.text = currentAmmo.ToString();
        totalAmmoTxt.text = totalAmmo.ToString();
    }

    public void Shoot()
    {
        if (currentAmmo > 0 && canShoot && !isReloading)
        {
            StartCoroutine(ShootRoutine());
        }
    }

    private IEnumerator ShootRoutine()
    {
        canShoot = false;

        animator.ResetTrigger("OnShoot");
        animator.SetTrigger("OnShoot");

        float direction = transform.localScale.x > 0 ? 1f : -1f;
        Vector2 bulletDirection = new Vector2(direction, 0f);

        GameObject bullet = Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);
        bullet.GetComponent<Rigidbody2D>().AddForce(bulletDirection * speed, ForceMode2D.Impulse);

        currentAmmo--;
        currentAmmoTxt.text = currentAmmo.ToString();

        yield return new WaitForSeconds(fireRate);
        canShoot = true;
    }

    public void Reload()
    {
        if (currentAmmo < clipSize)
        {
            StartCoroutine(ReloadCoroutine());
        }
    }

    private IEnumerator ReloadCoroutine()
    {
        isReloading = true;

        animator.ResetTrigger("OnReload");
        animator.SetTrigger("OnReload");

        yield return null;
        
        float reloadTime = animator.GetCurrentAnimatorStateInfo(0).length;
        yield return new WaitForSeconds(reloadTime);

        int ammoNeeded = clipSize - currentAmmo;
        int ammoToReload = Mathf.Min(ammoNeeded, maxAmmo - currentAmmo);
        currentAmmo += ammoToReload;
        currentAmmoTxt.text = currentAmmo.ToString();

        totalAmmo -= ammoToReload;
        totalAmmoTxt.text = totalAmmo.ToString();

        Debug.Log("Reloaded! Current ammo: " + currentAmmo);

        isReloading = false;
    }

    public void AddAmmo(int amount)
    {
        totalAmmo += amount;
        totalAmmo = Mathf.Clamp(totalAmmo, 0, maxAmmo);
        totalAmmoTxt.text = totalAmmo.ToString();
    }
}
