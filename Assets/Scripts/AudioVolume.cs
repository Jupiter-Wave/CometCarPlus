using UnityEngine;

/// <summary>
/// Applies saved Music and Sound Effect volumes to playing
/// AudioSources. Music uses the looping background track.
/// Every other source is treated as a sound effect.
/// </summary>
public static class AudioVolume {
  private const float MusicBaseVolume = 0.2f;
  private const float PlanetBaseVolume = 0.1f;
  private const float DefaultSfxBaseVolume = 1f;

  /// <summary>
  /// Applies both saved volumes to sources in the loaded scenes.
  /// </summary>
  public static void ApplyAll() {
    ApplyMusic();
    ApplySfx();
  }

  /// <summary>
  /// Sets the background music source from the saved slider.
  /// </summary>
  public static void ApplyMusic() {
    BackgroundMusicPersist music =
        Object.FindAnyObjectByType<BackgroundMusicPersist>();
    if (music == null) {
      return;
    }

    AudioSource source = music.GetComponent<AudioSource>();
    if (source != null) {
      source.volume =
          MusicBaseVolume * PlayerPrefManager.GetMusicVolume();
    }
  }

  /// <summary>
  /// Sets every non-music source from the saved Sound Effect
  /// slider, keeping each source's designed base volume.
  /// </summary>
  public static void ApplySfx() {
    float scale = PlayerPrefManager.GetSfxVolume();
    AudioSource[] sources = Object.FindObjectsByType<AudioSource>(
        FindObjectsInactive.Include);
    for (int i = 0; i < sources.Length; i++) {
      AudioSource source = sources[i];
      if (source.GetComponent<BackgroundMusicPersist>() != null) {
        continue;
      }
      source.volume = DesignedSfxVolume(source) * scale;
    }
  }

  /// <summary>
  /// Returns the designed volume for a sound-effect source.
  /// source is the AudioSource to inspect.
  /// </summary>
  private static float DesignedSfxVolume(AudioSource source) {
    if (source.GetComponent<Planet>() != null) {
      return PlanetBaseVolume;
    }
    return DefaultSfxBaseVolume;
  }
}
