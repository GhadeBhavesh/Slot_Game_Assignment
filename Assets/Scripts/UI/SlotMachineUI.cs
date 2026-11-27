using System;
using System.Collections.Generic;
using SlotGame.Data;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SlotGame.UI
{
    /// <summary>
    /// UI manager for the slot machine. Updates balance, bet, and status labels,
    /// manages control interactability, and displays win dialogs.
    /// </summary>
    public class SlotMachineUI : MonoBehaviour
    {
        [Header("Text Displays")]
        [Tooltip("Text displaying player's current credit balance.")]
        [SerializeField] private TMP_Text balanceText;

        [Tooltip("Text displaying current bet stake.")]
        [SerializeField] private TMP_Text betText;

        [Tooltip("Text displaying win amount or status messages.")]
        [SerializeField] private TMP_Text statusText;

        [Header("Interactive Buttons")]
        [Tooltip("Primary button to trigger a spin.")]
        [SerializeField] private Button spinButton;

        [Tooltip("Button to decrease the bet amount.")]
        [SerializeField] private Button betDownButton;

        [Tooltip("Button to increase the bet amount.")]
        [SerializeField] private Button betUpButton;

        [Header("Win Popup Dialog")]
        [Tooltip("Modal window shown on large wins.")]
        [SerializeField] private GameObject winPopupPanel;

        [Tooltip("Text inside the win popup showing the payout.")]
        [SerializeField] private TMP_Text winPopupText;

        [Tooltip("Dismiss button inside the win popup.")]
        [SerializeField] private Button winPopupCloseButton;

        [Header("Paytable Display")]
        [Tooltip("Panel displaying symbol payouts and win rules.")]
        [SerializeField] private GameObject paytablePanel;

        [Tooltip("Button to toggle the paytable panel.")]
        [SerializeField] private Button paytableToggleButton;

        [Tooltip("Close button for the paytable panel.")]
        [SerializeField] private Button paytableCloseButton;

        [Header("Bet Selection Menu")]
        [SerializeField] private GameObject betMenuPanel;

        // Events
        public event Action OnSpinClicked;
        public event Action OnBetUpClicked;
        public event Action OnBetDownClicked;
        public event Action<int> OnBetAndSpinRequested;
        public event Action OnExitClicked;

        private void Awake()
        {
            // Auto-resolve references from hierarchy if unassigned
            if (balanceText == null) balanceText = GameObject.Find("BalanceText")?.GetComponent<TMP_Text>();
            if (betText == null) betText = GameObject.Find("BetText")?.GetComponent<TMP_Text>();
            if (statusText == null) statusText = GameObject.Find("StatusText")?.GetComponent<TMP_Text>();
            if (spinButton == null) spinButton = GameObject.Find("SpinButton")?.GetComponent<Button>();
            if (betUpButton == null) betUpButton = GameObject.Find("BetPlusBtn")?.GetComponent<Button>();
            if (betDownButton == null) betDownButton = GameObject.Find("BetMinusBtn")?.GetComponent<Button>();
            if (winPopupPanel == null) winPopupPanel = GameObject.Find("WinPopup");
            if (winPopupText == null && winPopupPanel != null) winPopupText = winPopupPanel.transform.Find("WinText")?.GetComponent<TMP_Text>();
            if (winPopupCloseButton == null && winPopupPanel != null) winPopupCloseButton = winPopupPanel.transform.Find("CollectBtn")?.GetComponent<Button>();
            if (paytablePanel == null) paytablePanel = GameObject.Find("PaytablePanel");
            if (paytableToggleButton == null) paytableToggleButton = GameObject.Find("PaytableToggleBtn")?.GetComponent<Button>();
            if (paytableCloseButton == null && paytablePanel != null) paytableCloseButton = paytablePanel.transform.Find("CloseBtn")?.GetComponent<Button>();

            if (spinButton != null)
                spinButton.onClick.AddListener(() => OnSpinClicked?.Invoke());

            if (betUpButton != null)
                betUpButton.onClick.AddListener(() => OnBetUpClicked?.Invoke());

            if (betDownButton != null)
                betDownButton.onClick.AddListener(() => OnBetDownClicked?.Invoke());

            if (winPopupCloseButton != null)
                winPopupCloseButton.onClick.AddListener(HideWinPopup);

            if (paytableToggleButton != null)
                paytableToggleButton.onClick.AddListener(TogglePaytable);

            if (paytableCloseButton != null)
                paytableCloseButton.onClick.AddListener(() => SetPaytableVisible(false));

            if (winPopupPanel != null)
                winPopupPanel.SetActive(false);

            if (paytablePanel != null)
                paytablePanel.SetActive(false);

            if (betMenuPanel == null)
                CreateBetSelectionMenu();
        }

        public void UpdateBalance(int balance)
        {
            if (balanceText != null)
            {
                balanceText.text = $"BALANCE: {balance}";
            }
        }

        public void UpdateBet(int bet)
        {
            if (betText != null)
            {
                betText.text = $"BET: {bet}";
            }
        }

        public void UpdateStatus(string message)
        {
            if (statusText != null)
            {
                statusText.text = message;
            }
        }

        public void SetControlsInteractable(bool interactable)
        {
            if (spinButton != null)
                spinButton.interactable = interactable;

            if (betUpButton != null)
                betUpButton.interactable = interactable;

            if (betDownButton != null)
                betDownButton.interactable = interactable;
        }

        public void ShowWinPopup(int payout, string symbolName)
        {
            if (winPopupPanel != null)
            {
                if (winPopupText != null)
                {
                    winPopupText.text = $"BIG WIN!\n3x {symbolName}\n+{payout} COINS";
                }
                winPopupPanel.SetActive(true);
            }
        }

        public void HideWinPopup()
        {
            if (winPopupPanel != null)
            {
                winPopupPanel.SetActive(false);
            }
        }

        public void TogglePaytable()
        {
            if (paytablePanel != null)
            {
                paytablePanel.SetActive(!paytablePanel.activeSelf);
            }
        }

        public void SetPaytableVisible(bool visible)
        {
            if (paytablePanel != null)
            {
                paytablePanel.SetActive(visible);
            }
        }

        public void SetBetMenuVisible(bool visible)
        {
            if (betMenuPanel != null)
            {
                betMenuPanel.SetActive(visible);
                if (visible)
                    betMenuPanel.transform.SetAsLastSibling();
            }
        }

        private void CreateBetSelectionMenu()
        {
            Transform parent = GameObject.Find("Cabinet")?.transform ?? GameObject.Find("Canvas")?.transform;
            if (parent == null) return;

            betMenuPanel = new GameObject("BetSelectionMenu", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Outline));
            betMenuPanel.transform.SetParent(parent, false);

            RectTransform panelRt = betMenuPanel.GetComponent<RectTransform>();
            panelRt.anchorMin = new Vector2(0.5f, 0.5f);
            panelRt.anchorMax = new Vector2(0.5f, 0.5f);
            panelRt.pivot = new Vector2(0.5f, 0.5f);
            panelRt.anchoredPosition = new Vector2(345f, 135f);
            panelRt.sizeDelta = new Vector2(190f, 215f);
            betMenuPanel.transform.SetAsLastSibling();

            Image panelBg = betMenuPanel.GetComponent<Image>();
            panelBg.color = new Color(0.10f, 0.11f, 0.15f, 0.80f);

            Outline panelOutline = betMenuPanel.GetComponent<Outline>();
            panelOutline.effectColor = new Color(0.62f, 0.72f, 0.86f, 1f);
            panelOutline.effectDistance = new Vector2(4f, -4f);

            TMP_FontAsset font = statusText != null ? statusText.font : null;
            Color betTextColor = new Color(0.98f, 0.94f, 0.62f, 1f);

            CreateBetMenuButton("Bet10Btn", "Bet 10G", new Vector2(0f, 72f), font, betTextColor, () => OnBetAndSpinRequested?.Invoke(10));
            CreateBetMenuButton("Bet50Btn", "Bet 50G", new Vector2(0f, 24f), font, betTextColor, () => OnBetAndSpinRequested?.Invoke(50));
            CreateBetMenuButton("Bet100Btn", "Bet 100G", new Vector2(0f, -24f), font, betTextColor, () => OnBetAndSpinRequested?.Invoke(100));
            CreateBetMenuButton("ExitBtn", "Exit", new Vector2(0f, -72f), font, Color.white, () => OnExitClicked?.Invoke());
        }

        private void CreateBetMenuButton(string objName, string label, Vector2 pos, TMP_FontAsset font, Color textColor, Action onClick)
        {
            GameObject btnGo = new GameObject(objName, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
            btnGo.transform.SetParent(betMenuPanel.transform, false);

            RectTransform rt = btnGo.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = pos;
            rt.sizeDelta = new Vector2(168f, 42f);

            Image img = btnGo.GetComponent<Image>();
            img.color = new Color(0.16f, 0.17f, 0.21f, 0.72f);

            Button btn = btnGo.GetComponent<Button>();
            ColorBlock colors = btn.colors;
            colors.normalColor = new Color(0.16f, 0.17f, 0.21f, 0.72f);
            colors.highlightedColor = new Color(0.16f, 0.44f, 0.48f, 0.92f);
            colors.pressedColor = new Color(0.12f, 0.34f, 0.38f, 1f);
            btn.colors = colors;
            btn.onClick.AddListener(() => onClick?.Invoke());

            GameObject textGo = new GameObject("Text", typeof(RectTransform));
            textGo.transform.SetParent(btnGo.transform, false);
            RectTransform trt = textGo.GetComponent<RectTransform>();
            trt.anchorMin = Vector2.zero;
            trt.anchorMax = Vector2.one;
            trt.offsetMin = new Vector2(14f, 0f);
            trt.offsetMax = new Vector2(-8f, 0f);

            TMP_Text tmp = textGo.AddComponent<TextMeshProUGUI>();
            if (font != null) tmp.font = font;
            tmp.text = label;
            tmp.fontSize = 24f;
            tmp.fontStyle = FontStyles.Bold;
            tmp.alignment = TextAlignmentOptions.MidlineLeft;
            tmp.color = textColor;
            tmp.raycastTarget = false;
        }
    }
}
