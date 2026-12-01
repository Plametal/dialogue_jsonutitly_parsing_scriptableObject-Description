using UnityEngine;

public class ActivationManager : MonoBehaviour
{
    public static ActivationManager instance;
    [SerializeField] private int maxActivationCount;
    [SerializeField] private int currentActivationCount;
    //여기서 턴은 이제 강제로 maxActivationCount이 감소하는 모드
    [SerializeField] private int maxTurn;
    private int currentTurn;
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

    public void decreaseActivationCount(int num)
    {
        switch (num)
        {
            case 1:
                useAction();
                break;

            case 2:
                investigateAction();
                break;

            case 3:
                breakAction();
                break;

            case -1:
                sleepAction();
                break;
        }
    }


    private void breakAction()
    {
        currentActivationCount = 0;
        if (currentActivationCount <= 0)
        {
            StartCoroutine(SceneTransition.Instance.Transition(() =>
            {
                currentTurn -= 2;
                --maxActivationCount;
                currentActivationCount = maxActivationCount - 1;            
            }));
        }

        //감소하는 이펙트
        if(currentTurn <= 0)
        {
            maxActivationCount -= 1;
        }

        //여기에서도 감소하는 이펙트
        
    }

    private void useAction()
    {
        currentActivationCount -= 1;
        activationCheck(false);
    }

    private void investigateAction()
    {
        currentActivationCount -= 1;
        activationCheck(false);
    }

    private void sleepAction()
    {
        activationCheck(true);
        currentActivationCount = maxActivationCount;
    }

    private void activationCheck(bool isSleep)
    {
        if (currentActivationCount <= 0)
        {
            if(isSleep){
                StartCoroutine(SceneTransition.Instance.Transition(() =>
                {
                    currentActivationCount = maxActivationCount;
                    currentTurn -= 2;
                }));
            }

            else
            {
                StartCoroutine(SceneTransition.Instance.Transition(() =>
                {
                    currentActivationCount = maxActivationCount;
                    currentTurn--;
                }));
            }
        }

        if(currentTurn <= 0)
        {
            maxActivationCount -= 1;
        }

    }

}