using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RotateInDir : MonoBehaviour
{
    public enum Direction{ x, y, z }

    [SerializeField] private float speed;
    [SerializeField] private Direction direction;

    private void Update()
    {
        if (direction == Direction.x)
        {
            transform.Rotate(Vector3.right, speed * Time.deltaTime);
        }
        else if (direction == Direction.y)
        {
            transform.Rotate(Vector3.up, speed * Time.deltaTime);
        }
        else if (direction == Direction.z)
        {
            transform.Rotate(Vector3.forward, speed * Time.deltaTime);
        }
    }
}
