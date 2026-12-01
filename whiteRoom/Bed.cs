using UnityEnigne;

public class Bed : MonoBehaviour, collisionInterface{
    [SerializeField] private GameObject bedObj;
    
    public void collisionEnter(Collision2D target)
    {
        if(target.gameObject.tag == "player" && Input.GetKeyDown(KeyCode.F))
        {
            
        }
        //이 위에 있는 코드는 나중에 적용
        PlayerCollision.instance.ListCheck();
        
    }

    public void bedBehave(int num)
    {
        switch(num){
            case 1:
                
                break;

            case 2:
                PlayerCollision.instance.ListCheck();
                //fade in out여기서 설정
                break;

            case 3:
        }
    }
}