using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour {
  public static GameManager gm;

  // handles score
  private int score = 0;
  private int maxScore = 9999; // this is max since 5 digit numbers breaks UI
  private int highScore;

  // references help message
  public Text HelpMessage;
  public Text HelpMessage_Outline;

  // variables that handle which car color spawns
  public GameObject[] selectableCars;
  public string _selectedCarString = "red";
  private Transform _carSpawnPositon;

  // references UI elements
	public TextMeshProUGUI UIScore;
  public Canvas GameOverScreen;

  public Text FinalScore;
  public Text FinalScoreOutline;

  public Text BestScore;
  public Text BestScoreOutline;

  // references button
  public Button RetryButton;
  public Button MenuButton;

  // SFX
  public AudioClip crashSFX;

  // references FadeOutEvent
  public GameObject _FadeOut;

  // handles audio
  AudioSource _audio;

  [HideInInspector]
  public bool gameIsOver = false;

  // Score pop: 1 is the start of a pulse, 0 is idle.
  // RisePortion is how much of the pulse is the grow.
  private const float ScorePulseRise = 0.28f;
  private float _scorePulse;
  private Vector3 _scoreBaseScale = Vector3.one;

  void Awake() {
    if(gm == null){
      gm = this.gameObject.GetComponent<GameManager>();
    }

    string helpMessage = PlayerPrefManager.UsesTilt()
        ? "Tilt to Move the Car"
#if UNITY_WEBGL
        : "Drag Mouse to Move the Car";
#else
        : "Drag to Move the Car";
#endif
    StartCoroutine(ShowHelpMessage(helpMessage, 5f));

    _carSpawnPositon = GetComponent<Transform>();

    _audio = GetComponent<AudioSource>();
    if (_audio==null) { // if AudioSource is missing
      Debug.LogWarning("AudioSource component missing from this gameobject. Adding one.");
      // let's just add the AudioSource component dynamically
      _audio = gameObject.AddComponent<AudioSource>();
    }
    AudioVolume.ApplyAll();

    _selectedCarString = PlayerPrefManager.GetSelectedCar();
    SpawnSelectedCar(_selectedCarString);

    if(UIScore==null){
      Debug.LogError("Need to set UIScore on Game Manager.");
    }

    if(GameOverScreen==null){
      Debug.LogError("Need to set Game Screen Canvas on Game Manager.");
    }

    // init scoreboard to 0
    UIScore.text = "0";
    _scoreBaseScale = UIScore.rectTransform.localScale;

    // inactivate the GameOverScreen gameObject, if it is set
    if (GameOverScreen){
      GameOverScreen.enabled = false;
    }

    // setup the listener to Retry when clicked
    RetryButton.onClick.RemoveAllListeners();
    RetryButton.onClick.AddListener(() => LoadSceneAfterGameOverThroughButton("Game"));

    // setup the listener to ReeturnToMenu when clicked
    MenuButton.onClick.RemoveAllListeners();
    MenuButton.onClick.AddListener(() => LoadSceneAfterGameOverThroughButton("StartMenu"));

    MenuFx.Bind(RetryButton);
    MenuFx.Bind(MenuButton);
  }

  public void SpawnSelectedCar(string carColor){
    switch(carColor){
      case "red":
        SpawnCarFactory(0);
        break;
      case "green":
        SpawnCarFactory(1);
        break;
      case "orange":
        SpawnCarFactory(2);
        break;
      case "black":
        SpawnCarFactory(3);
        break;
      case "purple":
        SpawnCarFactory(4);
        break;
      case "white":
        SpawnCarFactory(5);
        break;
      case "blue":
        SpawnCarFactory(6);
        break;
      case "pink":
        SpawnCarFactory(7);
        break;
      case "yellow":
        SpawnCarFactory(8);
        break;
    }
  }

  public void SpawnCarFactory(int carNumber){
    Instantiate(selectableCars[carNumber], _carSpawnPositon);
    AudioVolume.ApplySfx();
  }

  // play sound through the audiosource on the gameobject
  void PlaySound(AudioClip clip) {
    _audio.PlayOneShot(clip);
  }

  public void AddPoints(){
    // only updates if game is not over and score isn't at max
    if(!gameIsOver || score == maxScore){
      score++;
      UIScore.text = score.ToString();
      StartScorePulse();
    }
    return;
  }

  void Update() {
    PulseScore();
  }

  /// <summary>
  /// Starts a score pop. The first point grows from rest.
  /// A point during the settle replays from the peak.
  /// </summary>
  private void StartScorePulse() {
    float peak = 1f - ScorePulseRise;
    if (_scorePulse <= 0f) {
      _scorePulse = 1f;
    } else if (_scorePulse < peak) {
      _scorePulse = peak;
    }
  }

  /// <summary>
  /// Swells the score, then eases it back to its rest size.
  /// </summary>
  private void PulseScore() {
    if (UIScore == null || _scorePulse <= 0f) {
      return;
    }

    const float duration = 0.32f;
    _scorePulse -= Time.deltaTime / duration;
    float t = Mathf.Clamp01(1f - _scorePulse);
    float bump;
    if (t < ScorePulseRise) {
      bump = Mathf.Sin((t / ScorePulseRise) * Mathf.PI * 0.5f);
    } else {
      float settle = (t - ScorePulseRise) / (1f - ScorePulseRise);
      bump = Mathf.Cos(settle * Mathf.PI * 0.5f);
    }

    if (_scorePulse <= 0f) {
      _scorePulse = 0f;
      bump = 0f;
    }

    float scale = 1f + 0.16f * bump;
    UIScore.rectTransform.localScale = _scoreBaseScale * scale;
  }

  // so not an Avengers reference :P
  public void EndGame(){
    PlaySound(crashSFX);
    gameIsOver = true;
    highScore = PlayerPrefManager.GetHighscore();
    if(score > highScore){
      PlayerPrefManager.SetHighscore(score);
    }
    highScore = PlayerPrefManager.GetHighscore();

    // Sets the scores and best score for Game Over UI
    FinalScore.text = score.ToString();
    FinalScoreOutline.text = score.ToString();

    BestScore.text = highScore.ToString();
    BestScoreOutline.text = highScore.ToString();

    StartCoroutine(LoadGameOverScreen());
  }

  // changes scene during game over depending on button selected
  public void LoadSceneAfterGameOverThroughButton(string scene){
    ActivateFadeOut();
    StartCoroutine(LoadSceneWithFade(scene));
  }

  // Allows death animation to play
  IEnumerator LoadGameOverScreen(){
    yield return new WaitForSeconds(2f);
    UIScore.enabled = false;
    HelpMessage.enabled = false;
    HelpMessage_Outline.enabled = false;
    GameOverScreen.enabled = true;
#if !UNITY_WEBGL
    UnityAdsManager.IncrementDeathCountAndRunAd();
#endif
  }

  // lets animation play out to transition to game
  IEnumerator LoadSceneWithFade(string selectedScene) {
    yield return new WaitForSeconds(1f);
    SceneManager.LoadScene(selectedScene);
  }

  // handles pop up help message at beginning of game
  IEnumerator ShowHelpMessage(string message, float delay){
    string spaced = ArcadeText.Spread(message);
    ApplyHelp(HelpMessage, spaced);
    ApplyHelp(HelpMessage_Outline, spaced);
    if (HelpMessage != null && HelpMessage_Outline != null) {
      HelpMessage_Outline.rectTransform.anchoredPosition =
          HelpMessage.rectTransform.anchoredPosition
          + new Vector2(3f, -3f);
    }
    yield return new WaitForSeconds(delay);
    HelpMessage.enabled = false;
    HelpMessage_Outline.enabled = false;
  }

  /// <summary>
  /// Writes a help line into a wide rect so the arcade
  /// letters are not clipped. label is the fill or outline.
  /// message is the already spaced string.
  /// </summary>
  private static void ApplyHelp(Text label, string message) {
    if (label == null) {
      return;
    }
    label.text = message;
    label.horizontalOverflow = HorizontalWrapMode.Overflow;
    label.verticalOverflow = VerticalWrapMode.Overflow;
    RectTransform rect = label.rectTransform;
    Vector2 size = rect.sizeDelta;
    size.x = 2800f;
    rect.sizeDelta = size;
  }

  // handles fade out event
  void ActivateFadeOut(){
    _FadeOut.SetActive(true); // initially set to false to avoid blocking raycast
    _FadeOut.GetComponent<FadeOutEvent>().StartFade();
  }
}
