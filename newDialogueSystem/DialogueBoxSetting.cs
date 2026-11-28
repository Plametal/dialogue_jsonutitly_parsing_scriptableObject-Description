using UnityEngine;
using UnityEngine.UI;
using TMPro;
public class DialogueBoxSetting : MonoBehaviour
{
    public static DialogueBoxSetting instance;
    [SerializeFIeld] private GameObject textBox;
    //이 end sign은 텍스트가 다 나왔을 때 나옴
    //아니면 특정 키를 누르면 텍스트가 다 나오고 end sign이 나옴
    public GameObject endSign;
    [SerializeField] private TextMeshProGUI text;
    [SerializeFIeld] private TextMeshProGUI talker;
    [SerializeField] private GameObject talkerBox;
    //위에 게임오브젝트를 모아둘 부모 오브젝트
    [SerializeFIeld] private GameObject parentAsset;

    void Awake()
    {
        if(instance == null){
            instance = this;
            DonDestroyOnLoad(this);
        }

        else{
            Destroy(this);
        }
        
        parentAsset.SetActive(false);
    }

    public void showTextBox()
    {
        parentAsset.setActive(true);
    }

    

}