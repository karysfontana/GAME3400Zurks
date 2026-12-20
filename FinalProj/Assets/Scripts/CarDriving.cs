using UnityEngine;
using UnityEngine.SceneManagement; 

public class CarDriving : MonoBehaviour
{
    public Transform[] waypoints;
    public Transform[] exitWaypoints;

    public float speed = 4f;
    public float turnSpeed = 120f;

    public bool waitForPickup = false;
    public bool arrived = false;
    public bool leaving = false;

    private int currentPoint = 0;

    void Update()
    {
        if (waitForPickup == true && leaving == false)
        {
            return;
        }

        if (arrived == true)
        {
            return;
        }

        if (currentPoint >= waypoints.Length)
        {
            arrived = true;
            return;
        }

        Transform target = waypoints[currentPoint];
        Vector3 direction = target.position - transform.position;

        if (direction.magnitude < 0.05f)
        {
            currentPoint = currentPoint + 1;
            return;
        }

        Quaternion targetRotation = Quaternion.LookRotation(direction);

        transform.rotation = Quaternion.RotateTowards(
            transform.rotation,
            targetRotation,
            turnSpeed * Time.deltaTime
        );

        if (Quaternion.Angle(transform.rotation, targetRotation) < 5f)
        {
            transform.position = Vector3.MoveTowards(
                transform.position,
                target.position,
                speed * Time.deltaTime
            );
        }

        if (currentPoint == waypoints.Length - 1 && leaving == true)
        {
            SceneManager.LoadScene("CustomerPOV1"); 
        }
    }

    public void StartExit()
    {
        waypoints = exitWaypoints;
        currentPoint = 0;
        arrived = false;
        leaving = true;
    }
}