using UnityEngine;

public class PlayerMove : MonoBehaviour
{
    [SerializeField, Min(0.1f)] private float laneWidth = 1;
    [SerializeField, Min(0.01f)] private float laneChangeDuration = 0.12f;
    private int currentLane = 1;
    private float centerX;

    private void Awake()
    {
        centerX = transform.position.x;
    }

    public void OnSwipeLeft()
    {
        currentLane = Mathf.Max(0, currentLane - 1);
    }

    public void OnSwipeRight()
    {
        currentLane = Mathf.Min(2, currentLane + 1);
    }

    private void Update()
    {
        Vector3 position = transform.position;
        float targetX = centerX + (currentLane - 1) * laneWidth;
        position.x = Mathf.MoveTowards(position.x, targetX, laneWidth / laneChangeDuration * Time.deltaTime);
        transform.position = position;
    }
}
