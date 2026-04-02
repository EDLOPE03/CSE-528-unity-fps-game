using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class RayShooter : MonoBehaviour
{
    private Camera _camera;

    [SerializeField] private int weaponDamage = 25;
    [SerializeField] private float rayDistance = 100f;
    [SerializeField] private bool showHitMarker = true;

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