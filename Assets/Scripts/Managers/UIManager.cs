using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance { get; set; }

    public TextMeshProUGUI heightText;//�����߸߶�
    public TextMeshProUGUI maxHistoryHeightText;//�����ʷ��߸߶�
    public TextMeshProUGUI coinsText; // ����ռ��Ľ�������ı�
    public TextMeshProUGUI shopCoinText; // �̵���ʾ�Ľ�������ı�
    public Image fog;//��Ч��
    public float maxHistoryHeight = 0; // �����ʷ��߸߶�
    private float maxHeight = 0;//��ұ�����߸߶�
    private float idleHeight;//��ҳ�ʼ�߶�
    private bool historyHeightNoticed; // �Ƿ���ʾ����ʷ��߸߶�

    private void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        if (PlayerPrefs.GetInt("NoticeNoAgain", 0) == 0)//û�й�ѡ������ʾ������ʾ��ʾ
        {
            MyFrameWork.UIManager.Instance.ShowPanel<NoticePanel>(E_UILayer.System);
        }

        idleHeight = PlayerController.Instance.transform.position.y;
        // ��ȡ������ʷ��߸߶�
        maxHistoryHeight = PlayerPrefs.GetFloat("MaxHistoryHeight", 0f);

        heightText.text = maxHeight.ToString("F0"); // ���ó�ʼ�߶�
        maxHistoryHeightText.text = maxHistoryHeight.ToString("F0"); // ���ó�ʼ��ʷ��߸߶�
        if (PlayerPrefs.GetFloat("MaxHistoryHeight") < 0.1)//����ǵ�һ�ν�����Ϸ
        {
            historyHeightNoticed = true;//������ʾ��ʷ�߶���ʾ
        }
        else
        {
            historyHeightNoticed= false;//����ʾ��ʷ�߶���ʾ
        }
    }

    void Update()
    {
        HeightUIUpdate();
        CoinsUIUpdate();
    }

    /// <summary>
    /// �߶�UI���·���
    /// </summary>
    private void HeightUIUpdate()
    {
        if (PlayerController.Instance == null || heightText == null || maxHistoryHeightText == null) return;
        //���������Ը߶�
        float playerHeight = PlayerController.Instance.transform.position.y - idleHeight;

        if (playerHeight > maxHeight)// ��Ҹ߶ȳ����˱�����߸߶�
        {
            maxHeight = playerHeight;
            heightText.text = maxHeight.ToString("F0");//�������߶�
        }

        if (playerHeight > maxHistoryHeight)//��Ҹ߶ȳ�������ʷ��¼
        {
            maxHistoryHeight = playerHeight;
            maxHistoryHeightText.text = maxHistoryHeight.ToString("F0");// ������ʷ��߸߶��ı�
            //historyHeightUpdated = true; // ���Ϊ�Ѹ�����ʷ��߸߶�
            // �����µ���ʷ��߸߶ȵ�����
            PlayerPrefs.SetFloat("MaxHistoryHeight", maxHistoryHeight);
            PlayerPrefs.Save();

            if (!historyHeightNoticed)//��ǰû�е������ʷ�߶�
            {
                // ��ʾ��ʷ��߸߶ȸ��µ���ʾ
                ToastNotification.Show("���Ѵ�����ʷ��¼�����ٽ�������", 2.5f, "Info");
                historyHeightNoticed = true; // ���Ϊ�ѵ�����ʷ��߸߶�
            }
        }
    }

    /// <summary>
    /// ���UI���·���
    /// </summary>
    private void CoinsUIUpdate()
    {
        if (GameManager.Instance == null || coinsText == null || shopCoinText == null) return;
        coinsText.text = GameManager.Instance.coins.ToString(); // ����UI��ʾ�Ľ������
        shopCoinText.text = GameManager.Instance.coins.ToString(); // �����̵���ʾ�Ľ������
    }

    /// <summary>
    /// ��ʾ�̵���壬��ͣ��Ϸ
    /// </summary>
    public void Btn_ShowShop()
    {
        GameManager.Instance.Pause(false); // ��ͣ��Ϸ������ͣ��Ƶ
        AudioManager.Instance.PlayAudioClip(AudioConfig.OpenShop); // ���Ŵ��̵���Ч
        MyFrameWork.UIManager.Instance.ShowPanel<ShopPanel>(E_UILayer.Top);
    }
    /// <summary>
    /// �����̵���壬�ָ���Ϸ
    /// </summary>
    public void Btn_HideShop()
    {
        GameManager.Instance.Resume(false); // �ָ���Ϸ, ���ָ���Ƶ
        AudioManager.Instance.PlayAudioClip(AudioConfig.CloseShop); // ���Źر��̵���Ч
        MyFrameWork.UIManager.Instance.HidePanel<ShopPanel>();
    }

    /// <summary>
    /// ��ť����¼���������ʾ���
    /// </summary>
    public void Btn_HideNoticePanel()
    {
        MyFrameWork.UIManager.Instance.HidePanel<NoticePanel>();
    }

    /// <summary>
    /// �л������¼������治����ʾ״̬
    /// </summary>
    public void Toggle_SaveState(bool isOn)
    {
        //0Ϊû�й�ѡ��1Ϊ��ѡ
        PlayerPrefs.SetInt("NoticeNoAgain", isOn ? 1 : 0);
        PlayerPrefs.Save();
    }
}
