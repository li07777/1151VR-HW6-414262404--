
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class ItemController : MonoBehaviour
{
    [Header("掉落設定")]
    [Min(0.1f)]
    public float dropSpeed = 2.5f;

    [Header("消失高度")]
    public float destroyY = -0.3f;

    private Rigidbody rb;
    private GameDirector director;
    private bool isCollected = false;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();

        rb.useGravity = false;
        rb.isKinematic = true;

        director =
            FindFirstObjectByType<GameDirector>();
    }

    void FixedUpdate()
    {
        if (isCollected)
        {
            return;
        }

        if (director != null && !director.IsPlaying)
        {
            return;
        }

        Vector3 nextPosition =
            rb.position +
            Vector3.down * dropSpeed * Time.fixedDeltaTime;

        rb.MovePosition(nextPosition);

        if (nextPosition.y < destroyY)
        {
            Destroy(gameObject);
        }
    }

    public bool TryCollect()
    {
        if (isCollected)
        {
            return false;
        }

        if (director != null && !director.IsPlaying)
        {
            return false;
        }

        isCollected = true;
        return true;
    }
}
