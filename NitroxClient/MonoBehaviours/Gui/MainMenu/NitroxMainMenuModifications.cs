using NitroxClient.MonoBehaviours.Discord;
using NitroxClient.MonoBehaviours.Gui.MainMenu.ServerJoin;
using NitroxClient.MonoBehaviours.Gui.MainMenu.ServersList;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace NitroxClient.MonoBehaviours.Gui.MainMenu;

public class NitroxMainMenuModifications : MonoBehaviour
{
    private MainMenuRightSide rightSide;

    private void OnEnable() => SceneManager.sceneLoaded += SceneManager_sceneLoaded;

    private void OnDisable() => SceneManager.sceneLoaded -= SceneManager_sceneLoaded;

    private void SceneManager_sceneLoaded(Scene scene, LoadSceneMode loadMode)
    {
        if (scene.name == "XMenu")
        {
            rightSide = MainMenuRightSide.main;
            MultiplayerMenuMods();
            DiscordClient.InitializeRPMenu();
        }
    }

    private void MultiplayerMenuMods()
    {
        GameObject startButton = GameObjectExtensions.RequireGameObject("Menu canvas/Panel/MainMenu/PrimaryOptions/MenuButtons/ButtonPlay");
        GameObject mainMenu = GameObjectExtensions.RequireGameObject("Menu canvas/Panel/MainMenu");

        AddDevouringSeaBranding(mainMenu, startButton);

        GameObject showLoadedMultiplayer = Instantiate(startButton, startButton.transform.parent);
        showLoadedMultiplayer.name = "ButtonMultiplayer";
        showLoadedMultiplayer.transform.SetSiblingIndex(3);

        TextMeshProUGUI buttonText = showLoadedMultiplayer.RequireGameObject("Circle/Bar/Text").GetComponent<TextMeshProUGUI>();
        buttonText.text = Language.main.Get("Nitrox_Multiplayer");
        buttonText.GetComponent<TranslationLiveUpdate>().translationKey = "Nitrox_Multiplayer";

        Button showLoadedMultiplayerButton = showLoadedMultiplayer.GetComponent<Button>();
        showLoadedMultiplayerButton.onClick = new Button.ButtonClickedEvent();
        showLoadedMultiplayerButton.onClick.AddListener(() => rightSide.OpenGroup(MainMenuServerListPanel.NAME));

        GameObject savedGamesRef = rightSide.gameObject.RequireGameObject("SavedGames");

        GameObject CloneMainMenuLoadPanel(string panelName, string translationKey)
        {
            GameObject menuPanel = Instantiate(savedGamesRef, rightSide.transform);
            menuPanel.name = panelName;
            Transform header = menuPanel.RequireTransform("Header");
            header.GetComponent<TextMeshProUGUI>().text = Language.main.Get(translationKey);
            header.GetComponent<TranslationLiveUpdate>().translationKey = translationKey;
            Destroy(menuPanel.RequireGameObject("Scroll View/Viewport/SavedGameAreaContent/NewGame"));
            Destroy(menuPanel.GetComponent<MainMenuLoadPanel>());
            Destroy(menuPanel.GetComponentInChildren<MainMenuLoadMenu>());

            rightSide.groups.Add(menuPanel.GetComponent<MainMenuGroup>());
            return menuPanel;
        }

        GameObject serverJoinNotification = CloneMainMenuLoadPanel(MainMenuNotificationPanel.NAME, string.Empty);
        serverJoinNotification.AddComponent<MainMenuNotificationPanel>().Setup(savedGamesRef);

        GameObject serverJoin = CloneMainMenuLoadPanel(MainMenuJoinServerPanel.NAME, "Nitrox_JoinServer");
        serverJoin.AddComponent<MainMenuJoinServerPanel>().Setup(savedGamesRef);

        GameObject serverPasswordEnter = CloneMainMenuLoadPanel(MainMenuEnterPasswordPanel.NAME, "Nitrox_JoinServerPasswordHeader");
        serverPasswordEnter.AddComponent<MainMenuEnterPasswordPanel>().Setup(savedGamesRef);

        GameObject serverList = CloneMainMenuLoadPanel(MainMenuServerListPanel.NAME, "Nitrox_Multiplayer");
        serverList.AddComponent<MainMenuServerListPanel>().Setup(savedGamesRef);

        GameObject serverCreate = CloneMainMenuLoadPanel(MainMenuCreateServerPanel.NAME, "Nitrox_AddServer");
        serverCreate.AddComponent<MainMenuCreateServerPanel>().Setup(savedGamesRef);

#if RELEASE
        // Remove singleplayer button because SP is broken when Nitrox is injected.
        // TODO: Allow SP to work and co-exist with Nitrox MP in the future
        startButton.SetActive(false);
#endif
    }

    private static void AddDevouringSeaBranding(GameObject mainMenu, GameObject startButton)
    {
        TextMeshProUGUI sourceText = startButton.RequireGameObject("Circle/Bar/Text").GetComponent<TextMeshProUGUI>();

        GameObject titleObject = Instantiate(sourceText.gameObject, mainMenu.transform, false);
        titleObject.name = "TheDevouringSeaTitle";
        TextMeshProUGUI title = titleObject.GetComponent<TextMeshProUGUI>();
        title.text = "THE DEVOURING SEA";
        title.fontSize = 54;
        title.fontStyle = FontStyles.Bold;
        title.alignment = TextAlignmentOptions.Center;
        title.enableAutoSizing = true;
        title.fontSizeMin = 34;
        title.fontSizeMax = 54;
        title.color = new Color(0.72f, 0.94f, 1f, 1f);
        title.raycastTarget = false;
        titleObject.GetComponent<TranslationLiveUpdate>().enabled = false;

        RectTransform titleRect = titleObject.GetComponent<RectTransform>();
        titleRect.anchorMin = new Vector2(0.5f, 1f);
        titleRect.anchorMax = new Vector2(0.5f, 1f);
        titleRect.pivot = new Vector2(0.5f, 1f);
        titleRect.anchoredPosition = new Vector2(0f, -28f);
        titleRect.sizeDelta = new Vector2(900f, 100f);
        titleRect.localScale = Vector3.one;

        GameObject subtitleObject = Instantiate(titleObject, mainMenu.transform, false);
        subtitleObject.name = "TheDevouringSeaSubtitle";
        TextMeshProUGUI subtitle = subtitleObject.GetComponent<TextMeshProUGUI>();
        subtitle.text = "SURVIVE THE DEPTHS  •  EXPLORE TOGETHER";
        subtitle.fontSize = 18;
        subtitle.fontSizeMin = 18;
        subtitle.fontSizeMax = 18;
        subtitle.fontStyle = FontStyles.Normal;
        subtitle.color = new Color(0.55f, 0.82f, 0.9f, 1f);

        RectTransform subtitleRect = subtitleObject.GetComponent<RectTransform>();
        subtitleRect.anchoredPosition = new Vector2(0f, -112f);
        subtitleRect.sizeDelta = new Vector2(900f, 38f);
    }
}
