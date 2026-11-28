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
            desk.CollisionEnter(target);
        }

        Hobby hobby = target.GetComponent<Hobby>();
        if (hobby != null)
        {
            hobby.CollisionEnter(target);
        }

        LivingRoom livingRoom = target.GetComponent<LivingRoom>();
        if (livingRoom != null)
        {
            livingRoom.CollisionEnter(target);
        }

        Looplight looplight = target.GetComponent<Looplight>();
        if (looplight != null)
        {
            looplight.CollisionEnter(target);
        }

        Mirror mirror = target.GetComponent<Mirror>();
        if (mirror != null)
        {
            mirror.CollisionEnter(target);
        }

        PresentBox presentBox = target.GetComponent<PresentBox>();
        if (presentBox != null)
        {
            presentBox.CollisionEnter(target);
        }

        SideWindow sideWindow = target.GetComponent<SideWindow>();
        if (sideWindow != null)
        {
            sideWindow.CollisionEnter(target);
        }

        Table table = target.GetComponent<Table>();
        if (table != null)
        {
            table.CollisionEnter(target);
        }

        Toilet toilet = target.GetComponent<Toilet>();
        if (toilet != null)
        {
            toilet.CollisionEnter(target);
        }

        WhiteRoomBookShelf whiteRoomBookShelf = target.GetComponent<WhiteRoomBookShelf>();
        if (whiteRoomBookShelf != null)
        {
            whiteRoomBookShelf.CollisionEnter(target);
        }
        
        SomeOne someone = target.GetComponent<Someone>();
        if(someone != null)
        {
            someone.CollisionEnter(target);
        }
    }

    public void OnCollisionExit2D(Collision2D target)
    {
        //여기서 키 처리 해줘야 함
        if(target.tag == "collision")
        {
            UiManager.instance.showoffBtn();
        }
        
        collisionInterface collisionInterface = target.GetComponent<collisionInterface>();
        if(collisionInterface != null)
        {
            collisionInterface.collisionExit(target.gameObject);
        }

        SomeOne someone = target.GetComponent<Someone>();
        if(someone != null)
        {
            someone.CollisionExit(target);
        }
    }

    //여기 나와있는 collision tag는 상호작용 가능한 아이템을 나타내며
    //나중에 호칭을 변경할 예정
    public void OnCollisionStay2D(Collision2D target)
    {
        if (target.tag("collision"))
        {
            UiManager.instance.showBtn();
        }

        collisionInterface collisionInterface = target.GetComponent<collisionInterface>();
        if(collisionInterface != null)
        {
            collisionInterface.collisionStay(target.gameObject);
        }
    }
}