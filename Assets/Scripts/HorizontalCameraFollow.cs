using UnityEngine;

public class MarioCameraFollow : MonoBehaviour
{
    [Header("Target")]
    [SerializeField] private Transform player;

    [Header("Horizontal Bounds")]
    [SerializeField] private float minX = 0f;
    [SerializeField] private float maxX = 100f;
    [SerializeField] private bool allowBacktracking = false; // False = Classic NES Mario

    [Header("Dead Zone & Smoothing")]
    [SerializeField] private float forwardOffset = 1.5f; // How far past center before scrolling
    [SerializeField] private float smoothSpeed = 10f;

    [Header("Optional Left Wall Blocker")]
    [SerializeField] private BoxCollider2D leftEdgeWall;

    private float fixedY;
    private float fixedZ;
    private float highestXReached;

    private void Start()
    {
        fixedY = transform.position.y;
        fixedZ = transform.position.z;
        highestXReached = transform.position.x;

        PositionLeftWall();
    }

    private void LateUpdate()
    {
        if (player == null) return;

        // Calculate target X so the camera leads slightly ahead of the player
        float desiredX = player.position.x + forwardOffset;

        if (!allowBacktracking)
        {
            // Never let the camera move left of its furthest point
            if (desiredX > highestXReached)
            {
                highestXReached = desiredX;
            }
            desiredX = highestXReached;
        }

        // Clamp within level start and flagpole/end bounds
        desiredX = Mathf.Clamp(desiredX, minX, maxX);

        float smoothedX = Mathf.Lerp(transform.position.x, desiredX, smoothSpeed * Time.deltaTime);
        transform.position = new Vector3(smoothedX, fixedY, fixedZ);
    }

    private void PositionLeftWall()
    {
        if (leftEdgeWall == null) return;

        Camera cam = GetComponent<Camera>();
        if (cam != null && cam.orthographic)
        {
            float halfWidth = cam.orthographicSize * cam.aspect;
            leftEdgeWall.transform.localPosition = new Vector3(-halfWidth - (leftEdgeWall.size.x * 0.5f), 0f, 0f);
        }
    }
}