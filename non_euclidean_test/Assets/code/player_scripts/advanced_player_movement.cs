using UnityEngine;
using UnityEngine.InputSystem;

public class advanced_player_movement : MonoBehaviour
{
    //variables
    #region serialized fields
    [Header("Advanced movement stats")]
    [SerializeField] private float decceleration = 10f;
    [SerializeField] private float max_linear_velocity = 10;
    [SerializeField] private float sprint_speed = 2f;
    [SerializeField] float jump_height = 1;

    [Header("Player collisions")]
    [SerializeField] float floor_detection_range = 5f;
    [SerializeField] float wall_detection_radius = 5f;


    #endregion
    #region movement
    float acceleration = 0;
    private Vector2 movement_direction;
    private bool is_grounded;
    private bool on_wall;
    private Vector3 current_velocity;
    private float sprint_max;
    private float linear_velocity_cap;

    #endregion
    #region misc variables

    #endregion
    #region components
    private player_controller player_stats;
    private Rigidbody player_body;

    #endregion


    void Awake()
    {
        sprint_max = max_linear_velocity * sprint_speed;
        //GetComponent 
        if(GetComponent<player_controller>() != null)
        {
            player_stats = GetComponent<player_controller>();
        }
        else
        {
            Debug.LogWarning("player doesn't have controller script");
        }
        player_body = GetComponent<Rigidbody>();
   
    }



    // Update is called once per frame
    void Update()
    {
        float acceleration_speed = player_stats.movement_speed;
        movement_direction = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical")).normalized;
        
        check_collisions();

        linear_movement(acceleration_speed);

        //sprint
        if(Keyboard.current.leftShiftKey.isPressed)
        {
            linear_velocity_cap = sprint_max;
        }
        else
        {
            linear_velocity_cap = max_linear_velocity;
        }
        
        //jump
        if(Keyboard.current.spaceKey.wasPressedThisFrame && is_grounded == true)
        {
            player_body.AddForce(Vector3.up * jump_height,ForceMode.Impulse);
        }
    }


    #region movement functions
    private void linear_movement(float speed)
    {
        
        float current_speed;
        current_speed = player_body.linearVelocity.magnitude;
        if(movement_direction.magnitude != 0)
        {
            
            if (current_speed > linear_velocity_cap)
            {
                current_velocity = this.transform.rotation * new Vector3(movement_direction.x * player_body.linearVelocity.x ,player_body.linearVelocity.y, movement_direction.y * player_body.linearVelocity.z);
            }
            else
            {
                if(acceleration < linear_velocity_cap)
                {
                   acceleration += speed / 10; 
                }
                current_velocity = this.transform.rotation * new Vector3(movement_direction.x*acceleration,player_body.linearVelocity.y, movement_direction.y * acceleration);
            }

            player_body.linearVelocity = current_velocity;
            
        }
        else
        {
            if(current_speed < linear_velocity_cap)
            {
                acceleration = current_speed;
            }
                        
        }
        //Debug.Log($"current speed is {player_body.linearVelocity.magnitude}"); 
        

        
    }

    private void check_collisions()
    {
        //ground check
        RaycastHit ground_hit;
        Physics.Raycast(this.transform.position,Vector3.down,out ground_hit,floor_detection_range);
        if(ground_hit.collider != null)
        {
            if(ground_hit.collider.gameObject.CompareTag("floor"))
            {
                is_grounded = true;
            }
            else
            {
                is_grounded = false;
            }
        }
        else
        {
            is_grounded = false;
        }

        //wall check
        RaycastHit wall_hit;
        Physics.SphereCast(this.transform.position,wall_detection_radius,Vector3.forward,out wall_hit,wall_detection_radius);
        if(wall_hit.collider != null)
        {
            if(wall_hit.collider.gameObject.CompareTag("wall"))
            {
                on_wall = true;
            }
            else
            {
                on_wall = false;
            }

            
        }
        else
        {
            on_wall = false;
        }

        

        
        
    }
    private void dash()
    {
        
    }


    #endregion
    #region debugging
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawRay(this.transform.position,Vector3.down*floor_detection_range);
        Gizmos.DrawWireSphere(this.transform.position,wall_detection_radius);
        
    }

    #endregion
}
