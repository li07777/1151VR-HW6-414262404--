
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class BasketController : MonoBehaviour
{
    [Header("九宮格設定")]
    public float cellSize = 1f;
    public int gridRadius = 1;
    public float basketY = 0f;

    [Header("移動設定")]
    public float moveSpeed = 10f;

    [Header("相機設定")]
    public Camera mainCamera;

    [Header("遊戲管理")]
    public GameDirector director;

    [Header("接住音效（選填）")]
    public AudioClip appleSound;
    public AudioClip bombSound;

    private Rigidbody rb;
    private Vector3 targetPosition;
    private AudioSource audioSource;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();

        rb.isKinematic = true;
        rb.useGravity = false;

        audioSource = GetComponent<AudioSource>();

        if (mainCamera == null)
        {
            mainCamera = Camera.main;
        }

        if (director == null)
        {
            director =
                FindFirstObjectByType<GameDirector>();
        }

        targetPosition = transform.position;
    }

    void Update()
    {
        if (director != null && !director.IsPlaying)
        {
            return;
        }

        if (Mouse.current != null &&
            Mouse.current.leftButton.wasPressedThisFrame)
        {
            MoveToScreenPosition(
                Mouse.current.position.ReadValue()
            );
        }

        if (Touchscreen.current != null &&
            Touchscreen.current.primaryTouch.press.wasPressedThisFrame)
        {
            MoveToScreenPosition(
                Touchscreen.current.primaryTouch.position.ReadValue()
            );
        }
    }

    void FixedUpdate()
    {
        if (director != null && !director.IsPlaying)
        {
            return;
        }

        Vector3 newPosition = Vector3.MoveTowards(
            rb.position,
            targetPosition,
            moveSpeed * Time.fixedDeltaTime
        );

        rb.MovePosition(newPosition);
    }

    void MoveToScreenPosition(Vector2 screenPosition)
    {
        if (mainCamera == null)
        {
            Debug.LogWarning("找不到 Main Camera！");
            return;
        }

        Ray ray =
            mainCamera.ScreenPointToRay(screenPosition);

        Plane groundPlane =
            new Plane(Vector3.up, Vector3.zero);

        if (groundPlane.Raycast(ray, out float distance))
        {
            Vector3 hitPoint = ray.GetPoint(distance);

            float x =
                Mathf.Round(hitPoint.x / cellSize) * cellSize;

            float z =
                Mathf.Round(hitPoint.z / cellSize) * cellSize;

            float limit = gridRadius * cellSize;

            x = Mathf.Clamp(x, -limit, limit);
            z = Mathf.Clamp(z, -limit, limit);

            targetPosition =
                new Vector3(x, basketY, z);
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (director != null && !director.IsPlaying)
        {
            return;
        }

        ItemController item =
            other.GetComponentInParent<ItemController>();

        if (item == null)
        {
            return;
        }

        if (!item.TryCollect())
        {
            return;
        }

        if (item.CompareTag("Apple"))
        {
            if (director != null)
            {
                director.GetApple();
            }

            PlaySound(appleSound);
        }
        else if (item.CompareTag("Bomb"))
        {
            if (director != null)
            {
                director.GetBomb();
            }

            PlaySound(bombSound);
        }

        Destroy(item.gameObject);
    }

    void PlaySound(AudioClip clip)
    {
        if (clip == null)
        {
            return;
        }

        if (audioSource != null)
        {
            audioSource.PlayOneShot(clip);
        }
        else
        {
            AudioSource.PlayClipAtPoint(
                clip,
                transform.position
            );
        }
    }
}
