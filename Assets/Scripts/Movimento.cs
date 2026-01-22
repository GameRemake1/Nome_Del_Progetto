using UnityEngine;

public class Movimento : MonoBehaviour
{
    [SerializeField] float velocità = 1f;

    [SerializeField] float targetX; // Punto B
    [SerializeField] float targetZ; // Punto C

    Vector3 sP;

    float xPosition;
    float zPosition;

    int phase;

    /* 0 A->B (Moviamo on X)
     * 1 B->C (Mociamo on Z)
     * 2 C->A (Ritornamo to X e Z)
     * 3 STOP
     */

    private void Start()
    {
        sP = transform.position;
        xPosition = sP.x;
        zPosition = sP.z;
        phase = 0;
    }

    private void Update()
    {
        Moviment();
    }

    public void Moviment()
    {
        switch (phase)
        {
            case 0:
                xPosition += velocità;
                if (xPosition >= targetX)
                {
                    xPosition = targetX;
                    phase = 1;
                }
                break;
            case 1:

                zPosition += velocità;
                if (zPosition >= targetZ)
                {
                    zPosition = targetZ;
                    phase = 2;
                }
                break;
            case 2:

                if (xPosition > sP.x)
                {
                    xPosition -= velocità;

                    if (xPosition <= sP.x)
                    {
                        xPosition = sP.x;
                    }
                }

                if (zPosition > sP.z)
                {
                    zPosition -= velocità;

                    if (zPosition <= sP.z)
                    {
                        zPosition = sP.z;
                    }
                }

                if (sP.x >= xPosition && sP.z >= zPosition)
                {
                    phase = 3;
                }
                break;

            case 3: return;
        }

        transform.position = new Vector3(xPosition, transform.position.y, zPosition);
    }


}
