using UnityEngine;
using GameState;

[RequireComponent(typeof(Camera))]
public class SimpleCameraMove : MonoBehaviour
{
    [SerializeField, Range(0.1f, 10f)] private float MovementSpeed = 1f;
    [SerializeField, Range(0.01f, 0.5f)] private float DeadZone = 0.1f;
    [SerializeField, Tooltip("X - ограничение влево.\nY - ограничение вправо.\n≈сли требуетс€ игнорировать какое-либо ограничение, то необходимо установитье его значение равное 0.")]
    private Vector2 MovementXBounds = Vector2.zero;
    [SerializeField, Tooltip("X - ограничение вниз.\nY - ограничение вверх.\n≈сли требуетс€ игнорировать какое-либо ограничение, то необходимо установитье его значение равное 0.")]
    private Vector2 MovementZBounds = Vector2.zero;
    private Vector3 _startPosition;

    private Camera _camera;


    [SerializeField, Range(1f, 20f)] private float ZoomSpeed = 5f;
    [SerializeField, Tooltip("X - ограничение приближени€.\nY - ограничение отдалени€.\n≈сли требуетс€ игнорировать какое-либо ограничение, то необходимо установитье его значение равное 0.")]
    private Vector2 ZoomBounds = Vector2.zero;
    [SerializeField] private float MaxRayDistance = 100f;

    private void Start()
    {
        _startPosition = transform.position;
        _camera = GetComponent<Camera>();
    }

    private void Update()
    {
        if(GameStateMachine.CurrentState is not NeutralGameState) return; //Ѕлокируем передвижение камеры, если находимс€ не в нейтарльном игровом состо€нии

        if (Input.GetMouseButton(0))
        {
            //ƒвигаем мышку в сторону драга
            Vector3 delta = new(Input.GetAxis("Mouse X"), 0, Input.GetAxis("Mouse Y")); 
            if (Mathf.Abs(delta.x) < DeadZone) { delta.x = 0; }
            if (Mathf.Abs(delta.z) < DeadZone) { delta.z = 0; }
            Move(MovementSpeed * delta);
        }

        float wheelDelta = Input.GetAxis("Mouse ScrollWheel");

        if(wheelDelta != 0)
        {
            //ѕриближаем/отдал€ем камеру по направлению курсора
            Vector3 targetPoint;
            Ray ray = _camera.ScreenPointToRay(Input.mousePosition);
            if (Physics.Raycast(ray, out RaycastHit hit, MaxRayDistance))
            {
                targetPoint = hit.point;
            }
            else
            {
                targetPoint = ray.origin + ray.direction * (MaxRayDistance / 2);
            }
            Vector3 direction = (targetPoint - transform.position).normalized;
            Move(direction * wheelDelta * ZoomSpeed);
        }
    }

    private void Move(Vector3 direction)
    {
        transform.Translate(MovementsBoundsFixing(direction), Space.World);
    }

    private Vector3 MovementsBoundsFixing(Vector3 delta)
    {
        return new Vector3(
            BoundsFixByVector2(MovementXBounds, delta.x, transform.position.x, _startPosition.x),
            BoundsFixByVector2(ZoomBounds, delta.y, transform.position.y, _startPosition.y),
            BoundsFixByVector2(MovementZBounds, delta.z, transform.position.z, _startPosition.z));
    }

    //¬спомогательный метод дл€ ограничени€ передвижени€ камеры
    private float BoundsFixByVector2(Vector2 bounds, float delta, float currentPosition, float startPosition)
    {
        float deltaOffset = delta + currentPosition;
        float min = bounds.x == 0 ? deltaOffset : startPosition - bounds.x;
        float max = bounds.y == 0 ? deltaOffset : startPosition + bounds.y;
        return Mathf.Clamp(deltaOffset, min, max) - currentPosition;
    }
}
