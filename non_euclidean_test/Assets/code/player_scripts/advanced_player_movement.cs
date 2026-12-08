using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.ProBuilder.MeshOperations;


public class advanced_player_movement : MonoBehaviour
{
    //variables
    #region serialized fields
    [Header("Advanced movement stats")]
    [SerializeField] private float decceleration = 10f;
    [SerializeField] private float max_linear_velocity = 10;
    [SerializeField] private float sprint_speed = 2f;
    [SerializeField] float jump_height = 1;
    [SerializeField] float jump_speed_boost = 1;
    [SerializeField] float boost_falloff = 1;
    [SerializeField] float drag = 1;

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
    private float boost;
    private float acceleration_speed;
    private bool is_jumping;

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
        
        acceleration_speed = player_stats.movement_speed;
        movement_direction = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical")).normalized;
        
        check_collisions();

        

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
        if(Keyboard.current.spaceKey.isPressed && is_grounded == true)
        {
            is_jumping = true;
            boost++;
        }
        else
        {
            is_jumping= false;
        }
        //player boost which ramps up speed
        if(boost > 0 && is_grounded)
        {
            StartCoroutine(decrease_boost());
            
        }
        else
        {
            StopCoroutine(decrease_boost());
        }
        Mathf.Clamp(boost,0,9999999);
        
    }

    void FixedUpdate()
    {
        if (is_jumping)
        {
            player_body.AddForce(Vector3.up * jump_height, ForceMode.Impulse);
        }

        linear_movement();
    }


    #region movement functions
    private void linear_movement()
    {
        Vector3 current_movement_velocity = new Vector3(player_body.linearVelocity.x, 0, player_body.linearVelocity.y);
        float current_speed;
        current_speed = player_body.linearVelocity.magnitude;
        if(movement_direction.normalized.magnitude > 0)
        {
            if(current_speed < max_linear_velocity)
            {
                if(current_speed != max_linear_velocity)
                {
                    player_body.AddForce(transform.rotation * new Vector3(movement_direction.x, 0, movement_direction.y) * ((acceleration_speed * 10) + boost), ForceMode.Force);
                }
                else
                {
                    player_body.AddForce(transform.rotation * new Vector3(movement_direction.x, 0, movement_direction.y) * max_linear_velocity, ForceMode.VelocityChange);
                }
            }
            else
            {
                Debug.Log("too fast bro");
                
            }
            
            

            if (current_movement_velocity.magnitude > linear_velocity_cap)
            {
                Vector3 movement_vector = current_movement_velocity.normalized * acceleration_speed;
                player_body.linearVelocity = new Vector3(movement_vector.x, player_body.linearVelocity.y, movement_vector.z);
            }


        }
        

        //Debugging logs

        //Debug.Log($"current speed is {player_body.linearVelocity.magnitude}"); 
        //Debug.Log($"boost is {boost}");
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
                player_body.linearDamping = drag;
                is_grounded = true;
            }
            else
            {
                player_body.linearDamping = 0;
                is_grounded = false;
            }
        }
        else
        {
            player_body.linearDamping = 0;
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
    IEnumerator decrease_boost()
    {
        yield return new WaitForSeconds(0.1f);
        if(is_grounded && boost > 0)
        {
            boost -= boost_falloff;
        }
        
    }

    void OnCollisionEnter(Collision other)
    {
        //interactions when hiting a wall
        if(other.collider.gameObject.CompareTag("wall"))
        {
            Vector3 colision_normal = other.contacts[0].normal;
            float colision_angle = Vector3.Angle(transform.rotation * Vector3.forward,colision_normal);
            if(colision_angle < 50)
            {
               //current_velocity = linear; 
            }
            else if(colision_angle > 50 && colision_angle < 135)
            {
                Debug.Log($"hit with side: angle {colision_angle}");
            }
            else
            {
                Debug.Log($"hit with front: angle {colision_angle}");
            }

        }

        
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
