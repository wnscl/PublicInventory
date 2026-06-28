using System;
using System.Collections;
using NaughtyAttributes;
using UnityEngine;
using UnityEngine.UI;

public class Quickslot : MonoBehaviour
{
    [Header("Ref")]
    [SerializeField] private Image quickslotImg;
    [SerializeField] private Image cooltimeImg;

    [Header("CoolTime")]
    [SerializeField] private Coroutine col;
    [SerializeField] private float coolDuration = 0f;

    public event Action cooltimeEvent;


    [Button]
    public void TestCoolTime()
    {
        if (coolDuration <= 0)
        {
            coolDuration = 5f;
        }
        if (col != null)
        {
            StopCoroutine(col);
        }
        col = StartCoroutine(CooltimeAnimation());
    }

    public void Register(Sprite img, bool unRegister = false)
    {
        if (unRegister)
        {
            quickslotImg.sprite = null;
            return;
        }

        quickslotImg.sprite = img;
    }
    public void StartCooltime(float duration)
    {
        if (duration <= 0)
        {
            duration = 5f;
            Debug.Log($"{this.gameObject.name} : 쿨타임이 음수로 들어갔습니다.");
        }

        coolDuration = duration;
        if (col != null)
        {
            StopCoroutine(col);
        }
        col =  StartCoroutine(CooltimeAnimation());
    }
    private IEnumerator CooltimeAnimation() //두트윈으로 변경해야할 필요 있을 듯
    {
        yield return null;
        float accumulatedTime = 0;

        while (accumulatedTime < coolDuration)
        {
            accumulatedTime += Time.deltaTime;

            cooltimeImg.fillAmount = (accumulatedTime / coolDuration);

            yield return null;
        }
        cooltimeImg.fillAmount = 0;
        cooltimeEvent?.Invoke();
    }
}
