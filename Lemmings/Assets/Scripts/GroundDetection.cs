using UnityEngine;

public class GroundDetection : LemmingPart
{
    private int _groundCount = 0;
    private int _acidFloorCount = 0;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Terrain")
        {
            _groundCount++;
            CheckGrounded();
        }
        else if (collision.gameObject.tag == "Acid")
        {
            _acidFloorCount++;
            _groundCount++;
            CheckGrounded();
        }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Terrain")
        {
            _groundCount--;
            CheckGrounded();
        }
        else if (collision.gameObject.tag == "Acid")
        {
            _acidFloorCount--;
            _groundCount--;
            CheckGrounded();
        }
    }

    private void CheckGrounded()
    {
        bool isGrounded = _groundCount > 0;
        if (_lemming.IsGrounded != isGrounded)
        {
            _lemming.SetGrounded(isGrounded);
        }
    }
    public bool IsOnAcid()
    {
        return _acidFloorCount > 0;
    }
}
