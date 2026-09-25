using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Wall : MonoBehaviour
{
    public bool isLeft = false;
    public float force = 10;

    private void Update()
    {
        transform.position = new Vector2(transform.position.x, PlayerController.Instance.transform.position.y);
    }
}
