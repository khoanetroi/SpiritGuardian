using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;
using System.Collections.Generic;

public class StoryManager : MonoBehaviour
{
    public enum CharacterPosition { None, Left, Right }

    [System.Serializable]
    public class StoryLine
    {
        public string characterName;
        [TextArea(3, 10)] public string dialogue;
        public Sprite characterSprite;
        public Sprite backgroundSprite; 
        public CharacterPosition position;
        public bool hideBoxBackground;
        public bool willFadeOut; 
        public bool clearCharacters;
    }

    [Header("Kéo UI vào đây")]
    public TextMeshProUGUI nameText;
    public TextMeshProUGUI bodyText;
    public Image leftImage;
    public Image rightImage;
    public Image backgroundImage;
    public Image dialogueBoxImage; 
    
    [Header("UI cho Chuyển cảnh")]
    public Image fadeImageOverlay; 
    public float fadeDuration = 1.0f; 

    [Header("Cấu hình")]
    public List<StoryLine> scenario;

    private int index = 0;
    private bool isTyping = false;
    private bool isFading = false; 
    private bool justFadedOut = false; 
    private float defaultBoxAlpha = 0.8f;
    private Coroutine typingCoroutine; // Lưu trữ coroutine gõ chữ để dừng riêng biệt

    void Start()
    {
        if (dialogueBoxImage != null) defaultBoxAlpha = dialogueBoxImage.color.a;
        
        if (fadeImageOverlay != null)
        {
            Color color = fadeImageOverlay.color;
            color.a = 0f;
            fadeImageOverlay.color = color;
            fadeImageOverlay.gameObject.SetActive(true); 
        }

        ResetCharacterUI(leftImage);
        ResetCharacterUI(rightImage);
        
        if (scenario.Count > 0) StartCoroutine(PlayLine(scenario[0]));
    }

    void Update()
    {
        if (isFading) return; 

        if (Input.GetMouseButtonDown(0) || Input.GetKeyDown(KeyCode.Space))
        {
            if (isTyping) 
            { 
                // Dừng việc gõ chữ và hiện toàn bộ nội dung ngay lập tức
                if (typingCoroutine != null) StopCoroutine(typingCoroutine);
                bodyText.text = scenario[index].dialogue; 
                isTyping = false; 
            }
            else 
            { 
                // Chỉ chuyển dòng khi KHÔNG đang trong quá trình Fade
                if (scenario[index].willFadeOut)
                    StartCoroutine(FadeToBlack(true)); 
                else
                    NextLine(); 
            }
        }
    }
    
    void NextLine()
    {
        index++;
        if (index < scenario.Count)
            StartCoroutine(PlayLine(scenario[index]));
        else
            Debug.Log("Kết thúc kịch bản!");
    }

    IEnumerator PlayLine(StoryLine line)
    {
        // 1. Xử lý Background/Fade
        if (justFadedOut)
        {
            if (line.backgroundSprite != null) backgroundImage.sprite = line.backgroundSprite;
            ResetCharacterUI(leftImage);
            ResetCharacterUI(rightImage);
            UpdateCharacterDisplay(line);
            yield return StartCoroutine(FadeToBlack(false)); 
        }
        else
        {
            if (line.backgroundSprite != null) backgroundImage.sprite = line.backgroundSprite;
            UpdateCharacterDisplay(line);
        }
        
        // 2. Cấu hình UI Text
        nameText.text = line.characterName;
        bodyText.text = "";

        if (dialogueBoxImage != null)
        {
            Color boxColor = dialogueBoxImage.color;
            boxColor.a = line.hideBoxBackground ? 0f : defaultBoxAlpha;
            dialogueBoxImage.color = boxColor;
        }

        // 3. Bắt đầu gõ chữ (sử dụng coroutine riêng)
        isTyping = true;
        typingCoroutine = StartCoroutine(TypeText(line.dialogue));
        yield return typingCoroutine;
        isTyping = false;
    }

    IEnumerator TypeText(string text)
    {
        bodyText.text = "";
        foreach (char c in text) 
        { 
            bodyText.text += c; 
            yield return new WaitForSeconds(0.04f); 
        }
    }

    void UpdateCharacterDisplay(StoryLine line)
    {
        if (line.clearCharacters)
        {
            ResetCharacterUI(leftImage);
            ResetCharacterUI(rightImage);
            return;
        }

        if (line.position == CharacterPosition.Left)
        {
            if (line.characterSprite != null)
            {
                leftImage.sprite = line.characterSprite;
                leftImage.color = Color.white;
                leftImage.gameObject.SetActive(true);
            }
            if (rightImage.sprite != null) rightImage.color = Color.gray;
        }
        else if (line.position == CharacterPosition.Right)
        {
            if (line.characterSprite != null)
            {
                rightImage.sprite = line.characterSprite;
                rightImage.color = Color.white;
                rightImage.gameObject.SetActive(true);
            }
            if (leftImage.sprite != null) leftImage.color = Color.gray;
        }
        else
        {
            if (leftImage.sprite != null) leftImage.color = Color.gray;
            if (rightImage.sprite != null) rightImage.color = Color.gray;
        }
    }

    void ResetCharacterUI(Image img)
    {
        img.sprite = null;
        img.color = new Color(1, 1, 1, 0);
        img.gameObject.SetActive(false);
    }
    
    IEnumerator FadeToBlack(bool fadeOut)
    {
        isFading = true;
        float startAlpha = fadeOut ? 0f : 1f;
        float endAlpha = fadeOut ? 1f : 0f;
        float timer = 0f;
        Color color = fadeImageOverlay.color;
        
        while (timer < fadeDuration)
        {
            timer += Time.deltaTime;
            color.a = Mathf.Lerp(startAlpha, endAlpha, timer / fadeDuration);
            fadeImageOverlay.color = color;
            yield return null;
        }
        
        color.a = endAlpha;
        fadeImageOverlay.color = color;
        isFading = false;
        
        if (fadeOut)
        {
            justFadedOut = true; 
            NextLine();
        }
        else
        {
            justFadedOut = false;
        }
    }
}