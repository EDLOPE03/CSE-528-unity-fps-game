using UnityEngine;
using UnityEngine.AI;

public class MoveByNavMeshAgent : MonoBehaviour
{
    [SerializeField] private Camera camera;
    [SerializeField] private Transform followTarget;
    [SerializeField] private bool isFollow = false;

    private NavMeshAgent agent;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0) && camera != null)
        {
            RaycastHit hit;

            if (Physics.Raycast(camera.ScreenPointToRay(Input.mousePosition), out hit, 100f))
            {
                agent.SetDestination(hit.point);
            }
        }

        if (isFollow && followTarget != null)
        {
            agent.SetDestination(followTarget.position);
        }
    }
}