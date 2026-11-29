using UnityEngine;
using UnityEngine.InputSystem;

public class CarPlayer : MonoBehaviour
{
   [SerializeField]
   private float moveSpeed = 6f;
   [SerializeField]
   private float turnSpeed = 140f;
  

void Start()
{

}
    void Update()
    {
        var keys = Keyboard.current;
        if(keys==null) return;
       
        
        float drive = 0f;
        float turn = 0f;

        if(keys.wKey.isPressed || keys.upArrowKey.isPressed)
        {
            drive = drive +1f;
        }
        if(keys.sKey.isPressed || keys.downArrowKey.isPressed)
        {
            drive = drive -1f;
        }
        if(keys.aKey.isPressed || keys.leftArrowKey.isPressed)
        {
            turn = turn + 1;
        }
        if(keys.dKey.isPressed || keys.rightArrowKey.isPressed)
        {
            turn = turn - 1;
        }
        transform.Rotate(0,0, turn*turnSpeed*Time.deltaTime);
        transform.Translate(Vector3.up * (drive * moveSpeed * Time.deltaTime) );

    }
}   
