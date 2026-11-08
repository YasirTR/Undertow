using System.Collections;
using Undertow.UI;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace Undertow.Endings
{
    public sealed class DayFourEnding : MonoBehaviour
    {
        public enum EndingKind { EmptyChair, Hospital }
        public enum Shot { Black, Establishing, Window, Ceiling, Caption, Complete }
        public EndingKind kind;
        public Camera view;
        public Transform initialView, windowView, ceilingView, chairView;
        public CanvasGroup fade;
        public UnityEngine.UI.Text caption, endKey;
        public AudioSource effects;
        public AudioClip motherHelpCall;
        public string menuScene="Assets/_Undertow/Scenes/Game/MainMenu.unity";
        public Shot CurrentShot { get; private set; }
        public bool Complete => CurrentShot==Shot.Complete;

        public bool MenuLoadStarted { get; private set; }
        private AudioClip breath;

        private IEnumerator Start()
        {
            if(view==null || initialView==null || fade==null || caption==null || endKey==null)
            { Debug.LogError("DayFourEnding references are incomplete.",this); yield break; }
            fade.alpha=1; caption.text=""; endKey.text=""; CurrentShot=Shot.Black;
            view.transform.SetPositionAndRotation(initialView.position,initialView.rotation);
            if(kind==EndingKind.EmptyChair)
            {
                if(motherHelpCall!=null && effects!=null) effects.PlayOneShot(motherHelpCall);
                yield return Hold(1.2f); CurrentShot=Shot.Establishing; yield return Fade(0,1.6f);
                yield return Hold(2);
                if(chairView!=null) yield return Turn(chairView,3);
                yield return Hold(1.5f); CurrentShot=Shot.Caption;
                caption.text="O sabah aynanın karşısına kimse geçmedi.";
                yield return Hold(4.5f); caption.text=""; yield return Fade(1,2);
            }
            else
            {


                CurrentShot=Shot.Establishing; yield return Fade(0,2); yield return Hold(1);
                CurrentShot=Shot.Window; yield return Turn(windowView,3.5f); yield return Hold(1);
                yield return Hold(1.5f);
                CurrentShot=Shot.Ceiling; yield return Turn(ceilingView,3.5f); Exhale(); yield return Hold(2);
                yield return Fade(1,2);
            }
            CurrentShot=Shot.Complete; endKey.text="ENTER";
        }
        private IEnumerator Hold(float seconds)
        { float elapsed=0; while(elapsed<seconds) { if(!MenuController.BlocksGameplay) elapsed+=Time.deltaTime; yield return null; } }
        private IEnumerator Fade(float target,float seconds)
        {
            float from=fade.alpha,elapsed=0;
            while(elapsed<seconds)
            { if(!MenuController.BlocksGameplay) { elapsed+=Time.deltaTime; fade.alpha=Mathf.Lerp(from,target,Mathf.Clamp01(elapsed/seconds)); } yield return null; }
            fade.alpha=target;
        }
        private IEnumerator Turn(Transform target,float seconds)
        {
            Vector3 from=view.transform.position; Quaternion rotation=view.transform.rotation; float elapsed=0;
            while(elapsed<seconds)
            {
                if(!MenuController.BlocksGameplay)
                {
                    elapsed+=Time.deltaTime; float t=Mathf.SmoothStep(0,1,Mathf.Clamp01(elapsed/seconds));
                    view.transform.SetPositionAndRotation(Vector3.Lerp(from,target.position,t),Quaternion.Slerp(rotation,target.rotation,t));
                }
                yield return null;
            }
            view.transform.SetPositionAndRotation(target.position,target.rotation);
        }
        private void Exhale()
        {
            if(effects==null) return;
            const int rate=22050; var samples=new float[rate]; var random=new System.Random(4404); float smooth=0;
            for(int i=0;i<samples.Length;i++) { float t=(float)i/rate; smooth=Mathf.Lerp(smooth,(float)random.NextDouble()*2-1,.1f); samples[i]=smooth*Mathf.Sin(t*Mathf.PI)*.2f; }
            breath=AudioClip.Create("Day4_Exhale",samples.Length,1,rate,false); breath.SetData(samples,0); effects.PlayOneShot(breath);
        }
        private void Update()
        { if(Complete && !MenuController.BlocksGameplay && Keyboard.current!=null && Keyboard.current.enterKey.wasPressedThisFrame) ReturnToMenu(); }
        public bool ReturnToMenu()
        {
            if(!Complete || MenuLoadStarted || MenuController.BlocksGameplay || !Application.CanStreamedLevelBeLoaded(menuScene)) return false;
            MenuLoadStarted=true; SceneManager.LoadSceneAsync(menuScene,LoadSceneMode.Single); return true;
        }
        private void OnDestroy() { if(breath!=null) Destroy(breath); }
    }
}