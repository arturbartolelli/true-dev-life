using System;
using System.Collections;
using System.Collections.Generic;
using TrueDevLife.Audio;
using TrueDevLife.Core;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

namespace TrueDevLife.UI
{
    public sealed partial class GameMenus
    {
        InputActionRebindingExtensions.RebindingOperation rebind;
        readonly List<BindingSlot> slots = new();
        string controlsStatus = "Selecione uma tecla para alterá-la. Esc cancela a captura.";
        bool disposing;

        sealed class BindingSlot
        {
            public InputAction Action;
            public int Index;
            public string Caption;
        }

        void ShowControls()
        {
            Begin("CONTROLES", "TECLADO  /  REMAPEAMENTO", RootBack);
            slots.Clear();
            var move = InputSystem.actions?.FindAction("Player/Move");
            var jump = InputSystem.actions?.FindAction("Player/Jump");
            UiKit.Label(page, "AÇÃO", 100, 202, 400, 40, 21, UiKit.Muted);
            UiKit.Label(page, "PRINCIPAL", 570, 202, 240, 40, 21, UiKit.Muted);
            UiKit.Label(page, "ALTERNATIVA", 825, 202, 240, 40, 21, UiKit.Muted);
            AddBindingsRow("MOVER À ESQUERDA", move, "left", 260);
            AddBindingsRow("MOVER À DIREITA", move, "right", 332);
            AddBindingsRow("PULAR", jump, null, 404);
            AddBindingsRow("PAUSAR", GameInput.Pause, null, 476);
            AddBindingsRow("AVANÇAR DIÁLOGO", GameInput.Advance, null, 548);
            AddBindingsRow("PULAR DIÁLOGO", GameInput.Skip, null, 620);
            UiKit.Label(page, controlsStatus, 100, 697, 920, 54, 21, UiKit.Cyan);
            var reset = UiKit.Button(page, "RESTAURAR PADRÃO", 100, 770, 440, 60, () =>
                Confirm("RESTAURAR TECLAS?", "Todos os remapeamentos serão substituídos pelas teclas padrão.",
                    () => { GameInput.ResetBindings(); controlsStatus = "Teclas padrão restauradas."; ShowControls(); }, ShowControls));
            UiKit.Button(page, "VOLTAR", 620, 770, 400, 60, () => RootBack());
            Footer("ESPAÇO TAMBÉM AVANÇA DIÁLOGOS QUANDO ESTÁ VINCULADO A PULAR.");
            UiKit.Focus(reset);
        }

        void AddBindingsRow(string caption, InputAction action, string compositePart, float y)
        {
            UiKit.Label(page, caption, 100, y, 440, 54, 25);
            if (action == null) { UiKit.Label(page, "AÇÃO AUSENTE", 570, y, 420, 54, 23, UiKit.Red); return; }
            int column = 0;
            for (int i = 0; i < action.bindings.Count && column < 2; i++)
            {
                var binding = action.bindings[i];
                if (binding.isComposite || !binding.path.StartsWith("<Keyboard>/", StringComparison.Ordinal)) continue;
                if (compositePart != null && binding.name != compositePart) continue;
                var slot = new BindingSlot { Action = action, Index = i, Caption = caption };
                slots.Add(slot);
                UiKit.Button(page, GameInput.Display(action, i), 560 + column * 252, y, 236, 54,
                    () => StartCoroutine(CaptureNextFrame(slot)));
                column++;
            }
            if (column == 1) UiKit.Label(page, "—", 820, y, 230, 54, 24, UiKit.Muted);
        }

        IEnumerator CaptureNextFrame(BindingSlot slot)
        {
            Begin("REMAPEAR TECLA", "CONTROLES  /  " + slot.Caption, null);
            UiKit.Label(page, "PRESSIONE UMA TECLA...", 100, 320, 920, 100, 42, UiKit.Cyan,
                TMPro.TextAlignmentOptions.Center);
            UiKit.Label(page, "Esc para cancelar. O mapeamento anterior será preservado.",
                100, 500, 920, 100, 26, UiKit.Muted, TMPro.TextAlignmentOptions.Center);
            UiKit.Focus(null);
            if (EventSystem.current != null) EventSystem.current.sendNavigationEvents = false;
            // Evita capturar o Enter / Espaço que acabou de acionar o botão.
            yield return null;
            bool wasEnabled = slot.Action.enabled;
            string oldOverride = slot.Action.bindings[slot.Index].overridePath;
            slot.Action.Disable();
            rebind = slot.Action.PerformInteractiveRebinding(slot.Index)
                .WithExpectedControlType("Button")
                .WithControlsHavingToMatchPath("<Keyboard>/*")
                .WithCancelingThrough("<Keyboard>/escape")
                .OnMatchWaitForAnother(.1f)
                .OnCancel(operation => EndCapture(operation, slot, wasEnabled, "Remapeamento cancelado."))
                .OnComplete(operation =>
                {
                    string path = slot.Action.bindings[slot.Index].effectivePath;
                    bool duplicate = HasDuplicate(slot, path);
                    if (duplicate)
                    {
                        slot.Action.RemoveBindingOverride(slot.Index);
                        if (oldOverride != null) slot.Action.ApplyBindingOverride(slot.Index, oldOverride);
                        GameAudio.Play(SoundCue.Error);
                    }
                    else { GameInput.SaveBindings(); GameAudio.Play(SoundCue.Confirm); }
                    EndCapture(operation, slot, wasEnabled, duplicate ?
                        "Tecla em uso. O mapeamento anterior foi mantido." : "Nova tecla salva com sucesso.");
                });
            rebind.Start();
        }

        bool HasDuplicate(BindingSlot changed, string path)
        {
            foreach (var slot in slots)
            {
                if (slot == changed || !string.Equals(slot.Action.bindings[slot.Index].effectivePath,
                    path, StringComparison.OrdinalIgnoreCase)) continue;
                // Jump e Advance são usados em contextos separados: Espaço pode servir aos dois.
                bool jumpAndAdvance = (changed.Action.name == "Jump" && slot.Action.name == "Advance") ||
                    (changed.Action.name == "Advance" && slot.Action.name == "Jump");
                if (!jumpAndAdvance) return true;
            }
            return false;
        }

        void EndCapture(InputActionRebindingExtensions.RebindingOperation operation, BindingSlot slot,
            bool wasEnabled, string status)
        {
            rebind = null; operation.Dispose();
            if (wasEnabled) slot.Action.Enable();
            GameInput.SuppressThisFrame();
            if (EventSystem.current != null) EventSystem.current.sendNavigationEvents = true;
            controlsStatus = status;
            if (!disposing) ShowControls();
        }

        void CancelRebind()
        {
            if (rebind == null) return;
            disposing = true;
            rebind.Cancel();
            disposing = false;
        }
    }
}
