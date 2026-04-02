using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class RayShooter : MonoBehaviour
{
    private Camera _camera;

    [SerializeField] private int weaponDamage = 25;
    [SerializeField] private float rayDistance = 100f;
    [SerializeField] private bool showHitMarker = true;
    [Header("Shot Visual")]
    [SerializeField] private Transform muzzleOverride;
    [SerializeField] private GameObject shotVisualPrefab;
    [SerializeField] private float shotVisualSpeed = 55f;
    [SerializeField] private float shotVisualLifetime = 0.12f;
    [SerializeField] private float shotVisualSize = 0.08f;

    private bool IsLevelScene => SceneManager.GetActiveScene().name == "Level1";

    void Start()
    {
        _camera = GetComponent<Camera>();

        if (IsLevelScene)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
        else
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }

    void OnGUI()
    {
        if (!IsLevelScene) return;

        int size = 12;
        float posX = (_camera.pixelWidth - size) / 2f;
        float posY = (_camera.pixelHeight - size) / 2f;

        GUI.Label(new Rect(posX, posY, size, size), "+");
    }

    void Update()
    {
        if (!IsLevelScene) return;

        if (Input.GetMouseButtonDown(0))
        {
            Shoot();
        }

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }

    private void Shoot()
    {
        Ray ray = _camera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
        RaycastHit hit;
        Vector3 shotDirection = ray.direction;

        if (Physics.Raycast(ray, out hit, rayDistance))
        {
            shotDirection = (hit.point - GetShotStartPosition()).normalized;
        }

        SpawnShotVisual(shotDirection);

        if (Physics.Raycast(ray, out hit, rayDistance))
        {
            GameObject hitObject = hit.transform.gameObject;

            EnemyHealth enemyHealth = hitObject.GetComponentInParent<EnemyHealth>();
            if (enemyHealth != null)
            {
                enemyHealth.TakeDamage(weaponDamage);
                return;
            }

            IReactiveTarget reactiveTarget = hitObject.GetComponent<IReactiveTarget>();
            if (reactiveTarget != null)
            {
                reactiveTarget.ReactToHit();
                return;
            }

            if (showHitMarker)
            {
                StartCoroutine(SphereIndicator(hit.point));
            }
        }
    }

    private void SpawnShotVisual(Vector3 direction)
    {
        if (direction.sqrMagnitude <= 0.001f)
        {
            direction = transform.forward;
        }

        GameObject visual;
        if (shotVisualPrefab != null)
        {
            visual = Instantiate(shotVisualPrefab);
        }
        else
        {
            visual = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            Collider visualCollider = visual.GetComponent<Collider>();
            if (visualCollider != null)
            {
                Destroy(visualCollider);
            }
        }

        visual.transform.position = GetShotStartPosition();
        visual.transform.localScale = Vector3.one * shotVisualSize;
        StartCoroutine(MoveShotVisual(visual, direction.normalized));
    }

    private Vector3 GetShotStartPosition()
    {
        if (muzzleOverride != null)
        {
            return muzzleOverride.position;
        }

        return _camera.transform.position + _camera.transform.forward * 0.4f;
    }

    private IEnumerator MoveShotVisual(GameObject visual, Vector3 direction)
    {
        if (visual == null)
        {
            yield break;
        }

        float elapsed = 0f;
        while (elapsed < shotVisualLifetime && visual != null)
        {
            visual.transform.position += direction * shotVisualSpeed * Time.deltaTime;
            elapsed += Time.deltaTime;
            yield return null;
        }

        if (visual != null)
        {
            Destroy(visual);
        }
    }

    private IEnumerator SphereIndicator(Vector3 pos)
    {
        GameObject sphere = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        sphere.transform.position = pos;
        sphere.transform.localScale = Vector3.one * 0.2f;

        Destroy(sphere.GetComponent<Collider>());

        yield return new WaitForSeconds(0.5f);

        Destroy(sphere);
    }
}