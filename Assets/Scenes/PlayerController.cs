using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    private enum State { Waiting, Aiming, Shooting}

    [SerializeField]
    private State state;

    [SerializeField]
    private float aimSpeedX, aimSpeedY;

    private Transform transform;
    // Start is called before the first frame update
    void Start()
    {
        transform = gameObject.transform;
    }

    // Update is called once per frame
    void Update()
    {
        switch (state)
        {
            case State.Waiting:
                Waiting();
                break;

            case State.Aiming:
                Aiming();
                break;

            case State.Shooting:
                Shooting();
                break;
        }
    }

    void Waiting()
    {

    }
    void Aiming()
    {
        float xRot = Input.GetAxisRaw("Mouse X");
        float yRot = Input.GetAxisRaw("Mouse Y");

        transform.Rotate(aimSpeedY * yRot, aimSpeedX * xRot, 0f);
    }
    void Shooting()
    {

    }
}
