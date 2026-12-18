using UnityEngine;

public class CameraShaje : MonoBehaviour
{
    public float speed = 10;

    public float maxAngle = 4;

    PlayerMove pm;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        pm = FindFirstObjectByType<PlayerMove>();
    }

    // Update is called once per frame
    void Update()
    {
        if(pm.isDrunk)
            transform.rotation = Quaternion.Euler(0,0, Mathf.Sin(Time.time * speed)*maxAngle);
        else if(transform.eulerAngles.z != 0)
            transform.rotation = Quaternion.Euler(0,0,0);
    }
}
