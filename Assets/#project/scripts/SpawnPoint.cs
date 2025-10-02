using System.Collections;
using UnityEngine;
using UnityEngine.AI;


public class SpawnPoint : MonoBehaviour
{
    
    [SerializeField] private float coolDown = 1f;
    [SerializeField] private Transform target;
    [SerializeField] private GameObject ennemis;
    public float radius = 10f;

    public Pool<PlayerControls> pool;



    void Awake()
    {
        // Initialiser le pool avec anchor = ce SpawnPoint
        pool = new Pool<PlayerControls>(this.gameObject, ennemis, 1);
    }

    private IEnumerator Spawn()
    {
        while (true)
        {
            yield return new WaitForSeconds(coolDown);
            //ennemis.GetComponent<NavMeshAgent>().SetDestination(target.position);
            Vector3 randomDir = Random.insideUnitSphere * radius;
            randomDir += transform.position;
            NavMeshHit hit;
            if (NavMesh.SamplePosition(randomDir, out hit, radius, NavMesh.AllAreas))
            {

                PlayerControls creature = pool.Get();
                creature.sp = this;
                //GameObject go = Instantiate(ennemis, hit.position, transform.rotation);

                NavMeshAgent agent = creature.GetComponent<NavMeshAgent>();
                agent.SetDestination(target.position);

            }

        }
    }

   

    void Start()
    {
       
        StartCoroutine(Spawn());
    }

    public void Teleport(PlayerControls cube)
    {
        pool.Add(cube);
    }

    
}
