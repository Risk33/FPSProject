using System.ComponentModel.Design;
using UnityEngine;

public class FancyTextLoop : MonoBehaviour
{
    /// <summary>
    /// 오브젝트 1자 정렬 및 스크롤 시킵니다, 화면 밖으로 나간 오브젝트는 스폰 장소로 돌아옵니다. 스크롤 되는 오브젝트는 recttransform 이어야 합니다.
    /// pivot을 좌측 끝으로 해주세요.
    /// </summary>
    [SerializeField] bool isVertical = true;
    [SerializeField] float rotationAmount = 90f; // 수직 방향시 돌릴 각도 (90, -90 추천)

    [SerializeField] float scrollSpd = 10f;
    [SerializeField] GameObject targetObject;

    GameObject[] targetObjects;

    float transformWidth;
    void Start()
    {
        InstantiateObjects();
        ObjectsAlign();
    }

    private void InstantiateObjects() 
    {
        int needAmount;
        transformWidth = targetObject.GetComponent<RectTransform>().rect.width;
        if (isVertical)
        {
            needAmount = (int)(Screen.height / transformWidth) + 2;
        }
        else
        {
            needAmount = (int)(Screen.width / transformWidth) + 2;
        }

        targetObjects = new GameObject[needAmount];

        for (int i = 0; i < targetObjects.Length; i++) {
            GameObject obj = Instantiate(targetObject, transform.position, Quaternion.identity, transform);
            if (isVertical) obj.transform.Rotate(0, 0, 90);
            targetObjects[i] = obj;
        }
    }

    private void ObjectsAlign()
    {
        if (isVertical)
        {
            transform.position = new Vector3(transform.position.x, -transformWidth, 0);
        }
        else
        {
            transform.position = new Vector3(-transformWidth, transform.position.y, 0);
        }
            float length = targetObject.GetComponent<RectTransform>().rect.width;
        Vector2 step = Vector2.right * length;

        for (int i = 0; i < targetObjects.Length; i++)
        {
            RectTransform rt = (RectTransform)targetObjects[i].transform;
            rt.anchoredPosition = step * i;
        }
    }

    private void Loop(GameObject obj)
    {
        Transform first = targetObjects[0].transform;
        // 현재 맨 앞 오브젝트 바로 뒤(로컬 x축 기준 한 칸)에 붙인다
        obj.transform.localPosition = first.localPosition - Vector3.right * transformWidth;

        for (int i = targetObjects.Length - 1; i >= 1; i--)
            targetObjects[i] = targetObjects[i - 1];
        targetObjects[0] = obj;
    }

    private void CheckBorder()
    {
        float target = isVertical ? Screen.height + (transformWidth * 1) : Screen.width + (transformWidth * 1);
       
        if (isVertical)
        {
            if(targetObjects[targetObjects.Length - 1].transform.localPosition.x >= target)
            {
                Loop(targetObjects[targetObjects.Length - 1]);
            }
        }
        
    } // 우측 루프만 가능

    void Update()
    {
        CheckBorder();
        foreach (GameObject obj in targetObjects) {
            obj.transform.position += scrollSpd * Time.unscaledDeltaTime * Vector3.up;
        }
    }
}
