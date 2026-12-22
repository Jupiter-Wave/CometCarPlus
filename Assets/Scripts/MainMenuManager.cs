using UnityEngine;
using System.Collections;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour {

  // references to Submenus
  public GameObject _MainMenu;
  public GameObject _CarsSelectMenu;

  // references to Button GameObjects
	public Button startButton;
	public Button carsButton;
  public Button backButton;

  // list the selectable cars
	public Button[] carNames;

  // UI for best score and a reference to the best score int
  // also references needed scores to unlock cars
  public Text UIBestScore;
  public Text UIBestScore_Outline;

  private int bestScore;
  [HideInInspector]
  public Text UIScoreRequirement;
  [HideInInspector]
  public int UIScoreRequirement_ToCompare;
  [HideInInspector]
  public Text UIScoreRequirement_Outline;
  [HideInInspector]
  public int UIScoreRequirement_Outline_ToCompare;

  // references FadeOutEvent
  public GameObject _FadeOut;

  void Awake(){
    // Resets all saved highscores and player prefs. For debugging purposes.
    // PlayerPrefs.DeleteAll();

    setupCarSelect();

    ShowMenu("Main");

    // setup the listener to StartGame when clicked
    startButton.onClick.RemoveAllListeners();
    startButton.onClick.AddListener(() => StartGame());

    // setup the listener to Show Car Select Screen when clicked
    carsButton.onClick.RemoveAllListeners();
    carsButton.onClick.AddListener(() => ShowMenu("CarSelect"));

    // setup the listener to Show Main Menu screen when clicked
    backButton.onClick.RemoveAllListeners();
    backButton.onClick.AddListener(() => ShowMenu("Main"));

    MenuFx.Bind(startButton);
    MenuFx.Bind(carsButton);
    MenuFx.Bind(backButton);

    Font privacyFont = UIBestScore != null ? UIBestScore.font : null;
    Transform canvas = _MainMenu != null ? _MainMenu.transform.parent : null;
    PrivacyPolicyOpener.CreateMenuButton(canvas, privacyFont);
    SettingsMenu.Create(
        canvas, privacyFont, () => ShowMenu("Settings"),
        () => ShowMenu("Main"));
#if !UNITY_WEBGL
    AdsConsentUi.EnsurePrompt(canvas, privacyFont);
#endif
    TitleMark.Apply(canvas, privacyFont, carNames);
    AudioVolume.ApplyAll();
    ShowMenu("Main");
  }

  void setupCarSelect(){
    _CarsSelectMenu.SetActive(true);

    bestScore = PlayerPrefManager.GetHighscore();

    UIBestScore.text = bestScore.ToString();
    UIBestScore_Outline.text = bestScore.ToString();

    string savedCar = PlayerPrefManager.GetSelectedCar();
    Button selectedCard = null;

    for(int i = 0; i < carNames.Length; i++){
      Button carCard = carNames[i];

      if(carCard.transform.FindDeepChild("ScoreNeededToUnlock")){
        UIScoreRequirement = carCard.transform.FindDeepChild("ScoreNeededToUnlock").GetComponent<Text>();
        UIScoreRequirement_ToCompare = int.Parse(UIScoreRequirement.text);

        UIScoreRequirement_Outline = carCard.transform.FindDeepChild("ScoreNeededToUnlock_Outline").GetComponent<Text>();
        UIScoreRequirement_Outline_ToCompare = int.Parse(UIScoreRequirement_Outline.text);
      }

      Text selectedString =
          carCard.transform.FindDeepChild("SelectedString")
              .GetComponent<Text>();
      string selectedCarColor = selectedString.text;
      // Color ids stay on the card; hide the leftover label.
      selectedString.enabled = false;

      // setup the listener to set the string for the selected color car from PlayerPrefsManager.cs when clicked
      carCard.onClick.RemoveAllListeners();
      carCard.onClick.AddListener(() => CarColorButton(selectedCarColor));
      if (selectedCarColor == savedCar) {
        selectedCard = carCard;
      }

      if(bestScore >= UIScoreRequirement_ToCompare){
        carCard.GetComponent<Button>().interactable = true;
        if(i != 0){
          UIScoreRequirement.enabled = false;
          UIScoreRequirement_Outline.enabled = false;
        }

      } else {
        carCard.GetComponent<Button>().interactable = false;
        carCard.GetComponent<Image>().color = Color.black;
      }
      MenuFx.Bind(carCard);
    }

    CarSelectMark.Show(selectedCard);
  }

  public void CarColorButton(string carColorToSetInPlayerPref){
    PlayerPrefManager.SetSelectedCar(carColorToSetInPlayerPref);
    Transform canvas = _MainMenu != null ? _MainMenu.transform.parent : null;
    TitleMark.ApplyCar(canvas, carNames);
    CarSelectMark.Show(CardFor(carColorToSetInPlayerPref));
  }

  /// <summary>
  /// Finds the car button whose hidden color id matches.
  /// carColor is the saved id, such as "red".
  /// </summary>
  private Button CardFor(string carColor) {
    for (int i = 0; i < carNames.Length; i++) {
      Button carCard = carNames[i];
      if (carCard == null) {
        continue;
      }
      Transform label =
          carCard.transform.FindDeepChild("SelectedString");
      Text text = label != null ? label.GetComponent<Text>() : null;
      if (text != null && text.text == carColor) {
        return carCard;
      }
    }
    return null;
  }

  public void ShowMenu(string menuName){
    // all menus off by default until selected
    _MainMenu.SetActive(false);
    _CarsSelectMenu.SetActive(false);
    SettingsMenu.SetPanelVisible(false);

    // switches to menu that is selected
    switch(menuName){
      case "Main":
        _MainMenu.SetActive(true);
        break;
      case "CarSelect":
        _CarsSelectMenu.SetActive(true);
        break;
      case "Settings":
        SettingsMenu.SetPanelVisible(true);
        break;
    }

    Transform canvas = _MainMenu != null ? _MainMenu.transform.parent : null;
    Transform privacyButton =
        canvas != null ? canvas.Find("PrivacyButton") : null;
    if (privacyButton != null) {
      privacyButton.gameObject.SetActive(menuName == "Main");
    }
    SettingsMenu.SetOpenButtonVisible(menuName == "Main");
  }

  // Starts game
  public void StartGame(){
    _FadeOut.SetActive(true); // initially set to false to avoid blocking raycast to start menu buttons
    _FadeOut.GetComponent<FadeOutEvent>().StartFade();
    StartCoroutine(LoadGameWithFade());
  }

  // lets animation play out to transition to game
  IEnumerator LoadGameWithFade() {
    yield return new WaitForSeconds(1f);
    SceneManager.LoadScene("Game");
  }
}
