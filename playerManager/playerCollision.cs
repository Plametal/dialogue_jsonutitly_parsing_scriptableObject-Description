using UnityEngine;

public class playerCollision : MonoBehaviour, collisionInterface
{
    public static playerCollision instance;
    [SerializeField] private GameObject targetObj;
    void Awake()
    {
        if(instance == null)
        {
            instance = this;
            DonDestroyOnLoad(this);
        }

        else {
            Destroy(this);
        }
    }
    public void OnCollisionEnter2D(Collision2D target)
    {
        Bed bed = target.GetComponent<Bed>();
        if(bed != null)
        {
            bed.CollisionEnter(target);
        }

        Desk desk = target.GetComponent<Desk>();
        if(desk != null)
        {
            desk.CollisionEnter(target);
        }

        Desk desk = target.GetComponent<Desk>();
        if (desk != null)
        {
            desk.CollisionExit(target);
        }

        Hobby hobby = target.GetComponent<Hobby>();
        if (hobby != null)
        {
            hobby.CollisionExit(target);
        }

        LivingRoom livingRoom = target.GetComponent<LivingRoom>();
        if (livingRoom != null)
        {
            livingRoom.CollisionExit(target);
        }

        Looplight looplight = target.GetComponent<Looplight>();
        if (looplight != null)
        {
            looplight.CollisionExit(target);
        }

        Mirror mirror = target.GetComponent<Mirror>();
        if (mirror != null)
        {
            mirror.CollisionExit(target);
        }

        PresentBox presentBox = target.GetComponent<PresentBox>();
        if (presentBox != null)
        {
            presentBox.CollisionExit(target);
        }

        SideWindow sideWindow = target.GetComponent<SideWindow>();
        if (sideWindow != null)
        {
            sideWindow.CollisionExit(target);
        }

        Table table = target.GetComponent<Table>();
        if (table != null)
        {
            table.CollisionExit(target);
        }

        Toilet toilet = target.GetComponent<Toilet>();
        if (toilet != null)
        {
            toilet.CollisionExit(target);
        }

        WhiteRoomBookShelf whiteRoomBookShelf = target.GetComponent<WhiteRoomBookShelf>();
        if (whiteRoomBookShelf != null)
        {
            whiteRoomBookShelf.CollisionExit(target);
        }
        

        
    }

    public void OnCollisionExit2D(Collision2D target)
    {
        collisionInterface collisionInterface = target.GetComponent<collisionInterface>();
        if(collisionInterface != null)
        {
            collisionInterface.collisionExit(target.gameObject);
        }
    }

    public void OnCollisionStay2D(Collision2D target)
    {
        collisionInterface collisionInterface = target.GetComponent<collisionInterface>();
        if(collisionInterface != null)
        {
            collisionInterface.collisionStay(target.gameObject);
        }
    }
}