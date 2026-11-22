using System.Collections;
using UnityEngine;
using MoreMountains.Tools;

public class TutorialPanel : Panel
{
    [SerializeField] private bool onStartTutorial;
    
    [SerializeField] private float musicFadeDuration = 0.5f;

    private void Start()
    {
        if (onStartTutorial)
            OpenPanel();

    }

    public override void OpenPanel()
    {
        canvasGroup.alpha = 1;
        canvasGroup.blocksRaycasts = true;
        canvasGroup.interactable = true;
      
        GameEvents.OnDeselectTowerCard.Invoke();
      
        GridManager.Instance.ChangeGridMode(GridMode.None);
        GridManager.Instance.UnhighlightBuildGridZone();

        FadeMusic(0);
      
        EntityManager.Instance.Pause();
        GameEvents.OnGamePause.Invoke();
    }

    public override void ClosePanel()
    {
        canvasGroup.alpha = 0;
        canvasGroup.blocksRaycasts = false;
        canvasGroup.interactable = false;
        EntityManager.Instance.Resume();
      
        FadeMusic(1);
      
        GameEvents.OnGameResume.Invoke();
    }
    
    private void FadeMusic( float targetVolume)
    {
        Debug.Log($"[{name}] FadeInMusic");
        
        MMSoundManagerTrackFadeEvent.Trigger(
            MMSoundManagerTrackFadeEvent.Modes.PlayFade,
            MMSoundManager.MMSoundManagerTracks.Sfx,
            musicFadeDuration,
            targetVolume,
            new MMTweenType(MMTween.MMTweenCurve.EaseInOutQuartic));
    }
}
