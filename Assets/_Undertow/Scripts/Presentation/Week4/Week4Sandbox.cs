using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using Undertow.UI;
namespace Undertow.Presentation
{
    /// <summary>Explicit preview controls, not a replacement for Yasir's progression.</summary>
    public sealed class Week4Sandbox : MonoBehaviour
    {
        public PhasePresentation presentation;
        public SearchPhysicsSpill[] spills;
        public CanvasGroup fade;
        public bool showHelp=false;
        // Existing scenes may serialize showHelp=true; every new session starts closed.
        void Awake() => showHelp=false;
        public bool BlackoutRunning {get;private set;}
        Coroutine blackout;
        public void ToggleHelp() => showHelp=!showHelp;
        void Update()
        {
            var k=Keyboard.current;if(k==null)return;
            if(k.f10Key.wasPressedThisFrame)ToggleHelp();
            if(MenuController.BlocksGameplay || BlackoutRunning)return;
            for(int i=0;i<6;i++)if(k[(Key)((int)Key.F1+i)].wasPressedThisFrame)presentation.SetStage((VisualStage)i);
            if(k.f7Key.wasPressedThisFrame)PreviewBlackout();
            if(k.f9Key.wasPressedThisFrame)foreach(var spill in spills)spill.ResetSpill();
            if(k.f11Key.wasPressedThisFrame && MenuController.Instance!=null)MenuController.Instance.OpenDisplay();
        }
        public void PreviewBlackout() {if(blackout==null)blackout=StartCoroutine(Blackout());}
        IEnumerator Blackout()
        {
            BlackoutRunning=true;
            var player=FindFirstObjectByType<Undertow.Player.BlockoutFirstPerson>();
            var interaction=FindFirstObjectByType<Undertow.Interaction.PlayerInteractor>();
            bool playerEnabled=player!=null && player.enabled, interactionEnabled=interaction!=null && interaction.enabled;
            if(player!=null)player.enabled=false;if(interaction!=null)interaction.enabled=false;
            float time=0;
            while(time<2.2f)
            {
                if(!MenuController.BlocksGameplay)time+=Time.deltaTime;
                fade.alpha=time<.7f ? Mathf.SmoothStep(0,1,time/.7f) : time<1.3f ? 1 : 1-Mathf.SmoothStep(0,1,(time-1.3f)/.9f);
                yield return null;
            }
            fade.alpha=0;if(player!=null)player.enabled=playerEnabled;if(interaction!=null)interaction.enabled=interactionEnabled;
            if(!MenuController.BlocksGameplay){Cursor.lockState=CursorLockMode.Locked;Cursor.visible=false;}
            BlackoutRunning=false;blackout=null;
        }
        void OnGUI()
        {
            if(!showHelp || MenuController.BlocksGameplay)return;
            GUI.Box(new Rect(12,12,565,73),"4. HAFTA EFEKT TESTİ — "+presentation.Stage,GameTypography.Style(GUI.skin.box));
            GUI.Label(new Rect(22,35,545,45),"F1 Normal · F2 İlk kullanım · F3 Yoksunluk · F4 Arama\nF5 Çöküş · F6 Hastane · F7 Blackout · F9 Eşyaları sıfırla · F11 Ayarlar · F10 Gizle",GameTypography.Style(GUI.skin.label));
        }
    }
}
