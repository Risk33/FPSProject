using UnityEngine;

public class SelfDestoryObj : MonoBehaviour
{
    [Header("Settings")]
    [Tooltip("오브젝트가 생성된 후 파괴되기까지 대기할 시간 (초 단위)")]
    public float _time;
    //---------------------------------------------
    // 오브젝트가 생성(활성화)될 때 가장 먼저 호출되는 초기화 함수
    private void Awake()
    {
        //  지정된 시간( _time ) 뒤에 현재 게임 오브젝트( gameObject )를
        //  씬에서 제거..
        Destroy(gameObject, _time);

    }// private void Awake()
}
