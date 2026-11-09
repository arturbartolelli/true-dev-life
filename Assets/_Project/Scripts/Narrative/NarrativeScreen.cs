using TrueDevLife.Core;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace TrueDevLife.Narrative
{
    /// <summary>
    /// Tela narrativa entre as fases (e nas cenas dos finais): toca um diálogo e, quando ele
    /// termina, carrega a cena seguinte.
    /// </summary>
    public class NarrativeScreen : MonoBehaviour
    {
        [SerializeField] Dialogue dialogue;
        [Tooltip("Cena carregada no fim do diálogo. Vazio = a próxima cena do Build Settings.")]
        [SerializeField] string nextScene;
        [Tooltip("Bipe tocado enquanto as letras aparecem. Vazio = sem som.")]
        [SerializeField] AudioClip beep;

        DialogueBox box;

        void Start()
        {
            box = DialogueBox.Create(transform);
            box.BeepClip = beep;
            box.Finished += OnFinished;
            box.Play(dialogue);
        }

        void OnDestroy()
        {
            if (box != null)
                box.Finished -= OnFinished;
        }

        void OnFinished()
        {
            if (string.IsNullOrEmpty(nextScene))
                LevelFlow.CompleteLevel();
            else
                SceneManager.LoadScene(nextScene);
        }
    }
}
