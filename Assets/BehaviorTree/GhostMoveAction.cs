using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[RequireComponent(typeof(Rigidbody2D))]
[NodeDescription(name: "GhostMove", story: "[Self] moves to [Target]", category: "Action", id: "1b44bd4c6e9884a6fed8657a73d46dcd")]
public partial class GhostMoveAction : Action
{
    
    public float speedMultiplayer = 1.0f;

    [SerializeReference] public BlackboardVariable<float> speed = new BlackboardVariable<float>(8.0f);


    [SerializeReference] public BlackboardVariable<Vector2> initialDirection;
    //public Vector2 initialDirection;

    public Vector2 direction { get; private set; }

    public Vector2 nextDirection { get; private set; }
    public Vector2 lastDirection { get; private set; }


    
    public Vector3 startingPosition { get; private set; }


    //[SerializeReference] public BlackboardVariable<LayerMask> obstacleLayer;
    [SerializeReference] public LayerMask obstacleLayer;
    public Rigidbody2D rigidb { get; private set; }
    
    [SerializeReference] public BlackboardVariable<GameObject> Self;
    [SerializeReference] public BlackboardVariable<GameObject> Target;

    
    
    
    protected override Status OnStart()
    {
        
        if (Self.Value == null || Target.Value == null)
        {
            return Status.Failure;
        }

        obstacleLayer = LayerMask.NameToLayer("Pellet");
        rigidb = Self.Value.GetComponent<Rigidbody2D>();
        startingPosition = Self.Value.transform.position;
        return Initialize();

        
       
        
       
    }

    protected override Status OnUpdate()
    {
        Debug.Log(nextDirection + " " + -nextDirection + " " + Self.Name);
        if(nextDirection != Vector2.zero)
        {
            SetDirection(nextDirection);
        }
        return Status.Success;
    }
    
    protected Status OnFixedUpdate()
    {
        Vector2 position = rigidb.position;
        Vector2 translation = direction * speed * speedMultiplayer * Time.fixedDeltaTime;
        rigidb.MovePosition(position + translation);
        return Status.Success;
    }

    protected override void OnEnd()
    {
    }

    private Status Initialize()
    {
        speedMultiplayer = 1.0f;
        direction = initialDirection;
        nextDirection = Vector2.zero;
        Self.Value.transform.position = this.startingPosition;
        rigidb.isKinematic = false;
        //this.enabled = true;
        
        
        
        return Status.Running;
    }
    
    
    public void SetDirection (Vector2 direction, bool forced = false)
    {
        if(!Occupied(direction) || forced)
        {
            this.direction = direction;
            nextDirection = Vector2.zero;
        }
        else
        {
            
            nextDirection = direction;
        }
    }

    public bool Occupied(Vector2 direction)
    {
        RaycastHit2D hit = Physics2D.BoxCast(Self.Value.transform.position, Vector2.one * 0.75f, 0.0f, direction, 1.5f, obstacleLayer);
        return hit.collider != null;
    }
}

