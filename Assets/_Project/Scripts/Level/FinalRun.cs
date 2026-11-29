using TrueDevLife.Audio;
using TrueDevLife.Core;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace TrueDevLife.Level
{
    public class FinalRun : MonoBehaviour
    {
        [SerializeField] string officeScene = "EndingBad";
        [SerializeField] string farmScene = "EndingGood";

        readonly FinalRunRace choice = new();

        public Ending Result => choice.Result;

        public void EnterPortal(Ending ending)
        {
            if (!choice.Choose(ending)) return;
            GameAudio.Play(SoundCue.Portal, .8f);
            GameInput.SuppressThisFrame();
            Time.timeScale = 1f;
            SceneManager.LoadScene(ending == Ending.Office ? officeScene : farmScene);
        }
    }
}
