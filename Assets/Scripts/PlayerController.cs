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

    [SerializeField]
    private GameObject spine;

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

        transform.Rotate(0f, aimSpeedX * xRot, 0f);
        if(spine.transform.rotation.x > 50){
            spine.transform.Rotate(-spine.transform.rotation.x +50, 0f, 0f);
        } else if(spine.transform.rotation.x < -50){
            //spine.transform.Rotate(1f, 0f, 0f);
            spine.transform.Rotate(+spine.transform.rotation.x -50, 0f, 0f);
        } else {
            spine.transform.Rotate(aimSpeedY * -yRot, 0f, 0f);
        }

    }
    void Shooting()
    {

    }
}
