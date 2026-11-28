using UnityEngine;
using UnityEngine.Scene;
using UnityEngine.Generic;

//아마 glassball과 접촉해야하기 때문에 들어가는 오브젝트는 glass ball
public class someOne : MonoBehaviour, collisionInterface {
    public static someOne instance;
    //같은 폴더에 있는 glassball을 만지지 않고 그냥 지나가면 스택이 쌓임
    public GameObject someoneArea;
    public bool isExit;
    public int count = 0;
    void Awake()
    {
        if(instance == null) instance = this;
        
        else Destroy(this);
    }

    

    public void CollisionEnter(GameObject target) {
        if (isExit)
        {
            player.instance.moveLeft();
            return; //나중에 다시 들어올 수가 없음
        }
    }

    public void CollisionExit(GameObject target){
        //여기가 False
        if (!isExitArea())
        {
            isExit = false;
        }

        else
        {
            isExit = true;
        }

    }
    //이제 개무시하고 그냥 지나갈 경우 -> 한 3번 정도 물어봄
    private bool isExitArea(){
        return false;
    }

    
}
