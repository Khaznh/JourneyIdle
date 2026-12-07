using UnityEngine;

public class GameCameraController : Singleton<GameCameraController>
{
    [SerializeField] private Camera mainCamera;

    [SerializeField] private float timerStartFollow = 0.45f;
    [SerializeField] private float smoothTime = 0.2f;

    private Transform target;
    private Vector3 offsetInit;
    private float targetMoveSpeed;

    private Vector3 currentVelocity;
    public bool stopCamera = false;
    private bool isFollowing = false;

    private float timer = 0f;

    protected override void Awake()
    {
        base.Awake();
        if (mainCamera == null)
        {
            mainCamera = Camera.main;
        }
    }

    private void Start()
    {
        target = PlayerManager.Instance.transform;
        targetMoveSpeed = PlayerManager.Instance.playerEntity.moveSpeed;

        offsetInit = mainCamera.transform.position - target.position;
    }

    private void Update()
    {
        timer += Time.deltaTime;

        if (timer < timerStartFollow)
        {
            isFollowing = false;
            return;
        }

        Vector3 currentOffset = mainCamera.transform.position - target.position;

        if (currentOffset.x < offsetInit.x)
        {
            isFollowing = true;
        }
        else
        {
            isFollowing = false;
        }
    }

    private void FixedUpdate()
    {
        if (!isFollowing || stopCamera)
        {
            return;
        }

        Vector3 targetPos = new Vector3(target.position.x + offsetInit.x, mainCamera.transform.position.y, mainCamera.transform.position.z);

        mainCamera.transform.position = Vector3.SmoothDamp(mainCamera.transform.position, targetPos, ref currentVelocity, smoothTime);
    }
}
