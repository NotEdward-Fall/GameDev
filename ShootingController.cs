using UnityEngine;
using UnityEngine.InputSystem;

///<summary>
/// Shooting Mechanic for Player
///</summary>

public class ShootingController : MonoBehaviour
{
    [Header("References")]
    public Camera mainCamera;
    public AmmoManager ammoManager;

    [Header("Debug")]
    public bool showDebugRay = true;

    private float nextFireTime = 0f;
    private PlayerInputAction inputActions;    

    void Awake()
    {
        inputActions = new PlayerInputAction(); 
    }

    void OnEnable()
    {
        inputActions.Player.Shoot.performed  += OnShoot;
        inputActions.Player.Reload.performed += OnReload;
        inputActions.Player.Enable();
    }

    void OnDisable()
    {
        inputActions.Player.Shoot.performed  -= OnShoot;
        inputActions.Player.Reload.performed -= OnReload;
        inputActions.Player.Disable();
    }

    void OnShoot(InputAction.CallbackContext context)
    {
        if (ammoManager.currentGunData == null) return;

        if (Time.time >= nextFireTime)
        {
            nextFireTime = Time.time + ammoManager.currentGunData.fireRate;

            if (ammoManager.TryShoot())
            {
                Shoot();                
            }
        }
    }

    void OnReload(InputAction.CallbackContext context)
    {
        ammoManager.Reload();
    }

    void Shoot()
    {
        Ray ray = mainCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
        RaycastHit hit;

        //Use for debugging in scene view ONLY, Not Visible in game view
        if (showDebugRay)
            Debug.DrawRay(ray.origin, ray.direction * ammoManager.currentGunData.shootRange, Color.red, 1f);

        if (Physics.Raycast(ray, out hit, ammoManager.currentGunData.shootRange))
        {
            Debug.Log("Hit: " + hit.collider.gameObject.name);

            if (hit.collider.CompareTag("Enemy"))
            {
                EnemyHealth enemyHealth = hit.collider.GetComponentInParent<EnemyHealth>();
                if (enemyHealth != null)
                {
                    enemyHealth.TakeDamage(ammoManager.currentGunData.damage);
                }
            }
        }
    }
}
