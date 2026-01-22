using Mono.Cecil;
using UnityEngine;

public class LerpComponent : MonoBehaviour
{
    [SerializeField] Transform pointA;
    [SerializeField] Transform pointB;
    [SerializeField] bool isLoop;
    [SerializeField] float duration = 5f;
    [SerializeField] TargetMovement targetMoviment;





    enum TargetMovement
    {
        AtoB,
        BtoA
    }

    float t = 0f;
    bool goingToPointA;

    private void Start()
    {
        if (targetMoviment == TargetMovement.AtoB)
        {
            goingToPointA = false;
            transform.position = pointA.position;
        }
        else
        {
            goingToPointA = true;
            transform.position = pointB.position;
        }
    }

    private void Update()
    {
        t += Time.deltaTime / duration;

        if (t >= 1f)
        {
            if (!isLoop)
            {
                transform.position = goingToPointA ? pointA.position : pointB.position;
                enabled = false;
                return;
            }
            t = 0f;
            goingToPointA = !goingToPointA;
        }

        Vector3 start = goingToPointA ? pointB.position : pointA.position ;
        Vector3 end = goingToPointA ? pointA.position : pointB.position;

        transform.position = Vector3.Lerp(start, end, t);
    }



















}
