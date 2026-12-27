using UnityEngine;


public class NPCPatrol : MonoBehaviour
{
	public GameObject[] waypoints;

	public int curPoint;

	public Transform target;

	public NavMeshAgent nma;

	public bool skipAnimFrame;

	public Animation model;

	public bool hideModel;

	public bool teleportBack;

	public float maxDistance = 1f;

	private Vector3 orgPos;

	private void Awake()
	{
		if (hideModel)
		{
			model.gameObject.SetActive(false);
		}
	}

	private void Start()
	{
		if (skipAnimFrame)
		{
			float time = Random.Range(0f, model.clip.length);
			model["skintubby_moving"].time = time;
		}
		orgPos = base.transform.position;
	}

	private void Update()
	{
		if (Vector3.Distance(base.transform.position, waypoints[curPoint].transform.position) < maxDistance)
		{
			if (curPoint != waypoints.Length - 1)
			{
				if (!teleportBack)
				{
					curPoint++;
				}
				else
				{
					base.transform.position = orgPos;
				}
			}
			else if (!teleportBack)
			{
				curPoint = 0;
			}
			else
			{
				base.transform.position = orgPos;
			}
		}
		nma.SetDestination(waypoints[curPoint].transform.position);
		if (hideModel)
		{
			base.enabled = false;
		}
	}
}
