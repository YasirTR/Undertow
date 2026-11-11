using System.Collections;
using Undertow.Interaction;
using Undertow.Presentation;
using Undertow.UI;
using Undertow.Player;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

namespace Undertow.Progression
{
    /// <summary>Day-two story gates with a fixed camera cut; the player keeps FPS movement.</summary>
    [DefaultExecutionOrder(-25)]
    public sealed class DayTwoFlow : MonoBehaviour
    {
        public enum Step { Waking, Mirror, Breakfast, Search, ExitReady, Exiting, Complete }
        public InteractionTarget mirror, jewelry, entrance;
        public PowderUseGesture useGesture;
        public Transform player, breakfastPoint, exitPlane;
        public Camera firstPersonCamera, exitCamera;
        public PlayerInteractor interactor;
        public PhasePresentation presentation;
        public CanvasGroup fade, cinemaBars;
        public AudioSource music;
        public GameObject[] guidanceGroups = new GameObject[4];
        [Min(.5f)] public float breakfastRadius=1.7f;
        [Min(.5f)] public float exitDistance=1.7f;
        [Tooltip("Scene path from Build Settings, loaded after the completed fade.")]
        public string nextScenePath;
        public UnityEvent dayFinished=new UnityEvent();
        public bool NextSceneLoadStarted { get; private set; }
        public Step CurrentStep { get; private set; }
        public string Objective { get; private set; }
        private Coroutine routine;
        private Quaternion closedRotation;
        private Vector3 closedPosition, cameraPosition;
        private bool originalCameraEnabled;
        private float originalPitch;
        private bool musicWasPlaying;
        private Transform doorPart;

        private void Awake()
        {
            if(entrance!=null)
            {
                doorPart=entrance.movingPart!=null ? entrance.movingPart : entrance.transform;
                closedRotation=doorPart.localRotation; closedPosition=doorPart.localPosition;
            }
            if(firstPersonCamera!=null)
            { originalCameraEnabled=firstPersonCamera.enabled; cameraPosition=firstPersonCamera.transform.localPosition; }
            if(music!=null) { originalPitch=music.pitch; musicWasPlaying=music.isPlaying; }
        }
        private void OnEnable()
        {
            if(mirror!=null) mirror.completed.AddListener(OnInteraction);
            if(jewelry!=null) jewelry.completed.AddListener(OnInteraction);
            if(entrance!=null) entrance.completed.AddListener(OnInteraction);
        }
        private void Start()
        {
            if(mirror==null || jewelry==null || entrance==null || player==null || breakfastPoint==null ||
                exitPlane==null || firstPersonCamera==null || exitCamera==null || interactor==null)
            { Debug.LogError("DayTwoFlow has missing scene references.",this); enabled=false; return; }
            exitCamera.enabled=false;
            if(cinemaBars!=null) cinemaBars.alpha=0;
            presentation?.SetStage(VisualStage.Withdrawal);
            if(music!=null)
            {
                music.pitch=originalPitch;
                if(music.clip!=null && !music.isPlaying) music.Play();
            }
            SetStep(Step.Waking,"Uyanıyorsun…");
            routine=StartCoroutine(Wake());
        }
        private IEnumerator Wake()
        {
            var wakingAvatar=PlayerWakeAnimation.Begin(player);
            float elapsed=0;
            while(elapsed<1.6f)
            {
                if(!MenuController.BlocksGameplay)
                {
                    elapsed+=Time.deltaTime;
                    float t=Mathf.SmoothStep(0,1,Mathf.Clamp01(elapsed/1.6f));
                    if(fade!=null) fade.alpha=1-t;
                    firstPersonCamera.transform.localPosition=cameraPosition+Vector3.down*(.4f*(1-t));
                }
                yield return null;
            }
            firstPersonCamera.transform.localPosition=cameraPosition;
            // The scene may start with FPS disabled for its inherited sleeping animation.
            // Wake-up hands movement back before any playable day-two objective begins.
            yield return PlayerWakeAnimation.WaitForEnd(wakingAvatar);
            var driver=player.GetComponent<BlockoutFirstPerson>();
            if(driver!=null) driver.enabled=true;
            SetStep(Step.Mirror,"Aynaya bak."); routine=null;
        }
        private void Update()
        {
            if(MenuController.BlocksGameplay || Time.timeScale<=0) return;
            RefreshGates();
            if(CurrentStep==Step.Breakfast)
            {
                var offset=player.position-breakfastPoint.position; offset.y=0;
                if(offset.sqrMagnitude<=breakfastRadius*breakfastRadius)
                    SetStep(Step.Search,"Kahvaltıya oturmadan satacak bir şey bul.");
            }
            // Begin the cinematic when the existing door animation starts.
            if(CurrentStep==Step.ExitReady && entrance.IsMoving) BeginExitShot();
            if(CurrentStep==Step.Exiting && IsOutside() && !entrance.IsMoving)
            {
                if(DoorClosed()) FinishDay();
                else ToggleDoor();
            }
        }
        private bool IsOutside()
        {
            var delta=player.position-exitPlane.position;
            return Vector3.Dot(delta,exitPlane.forward)>=exitDistance &&
                Mathf.Abs(Vector3.Dot(delta,exitPlane.right))<=3f;
        }
        private bool DoorClosed() => doorPart!=null &&
            Quaternion.Angle(doorPart.localRotation,closedRotation)<.5f &&
            Vector3.Distance(doorPart.localPosition,closedPosition)<.01f;
        private void ToggleDoor()
        {
            entrance.SetAvailable(true);
            entrance.TryInteract(false,out _);
            entrance.SetAvailable(false);
        }
        private void OnInteraction(string id,string action)
        {
            if(CurrentStep==Step.Mirror && id==mirror.stableId && action=="Used")
            {
                SetStep(Step.Breakfast,"Kahvaltıya git.");
                useGesture?.Play();
            }
            else if(CurrentStep==Step.Search && id==jewelry.stableId && action=="Collected")
                SetStep(Step.ExitReady,"Mücevheri aldın. Evin çıkış kapısına git.");
            else if(CurrentStep==Step.ExitReady && id==entrance.stableId && action=="Opened")
                BeginExitShot();
            else if(CurrentStep==Step.Exiting && id==entrance.stableId && action=="Closed")
            {
                if(IsOutside()) FinishDay();
                else ToggleDoor(); // Reopen if the player returned inside while it was closing.
            }
        }
        private Animator StandUpAvatar()
        {
            var avatar=player.GetComponentInChildren<Animator>();
            int idle=Animator.StringToHash("Base Layer.idle");
            if(avatar!=null && avatar.HasState(0,idle))
            {
                avatar.ResetTrigger("GettingUp");
                avatar.CrossFadeInFixedTime(idle,.1f,0);
            }
            return avatar;
        }
        private void BeginExitShot()
        {
            if(CurrentStep!=Step.ExitReady) return;
            StandUpAvatar();
            firstPersonCamera.enabled=false;
            exitCamera.enabled=true;
            if(cinemaBars!=null) cinemaBars.alpha=1;
            SetStep(Step.Exiting,"Evden çık.");
        }
        private void FinishDay()
        {
            if(CurrentStep!=Step.Exiting || routine!=null) return;
            SetStep(Step.Complete,"2. gün tamamlandı.");
            routine=StartCoroutine(FinishFade());
        }
        private IEnumerator FinishFade()
        {
            float elapsed=0;
            while(elapsed<2f)
            {
                if(!MenuController.BlocksGameplay)
                { elapsed+=Time.deltaTime; if(fade!=null) fade.alpha=Mathf.Clamp01((elapsed-.8f)/1.2f); }
                yield return null;
            }
            if(fade!=null) fade.alpha=1;
            // Let the fully black overlay reach the screen before activating another scene.
            yield return null;
            while(MenuController.BlocksGameplay) yield return null;
            dayFinished.Invoke(); routine=null;
            Debug.Log("UNDERTOW_DAY_TWO_FINISHED",this);
            if(!NextSceneLoadStarted && !string.IsNullOrWhiteSpace(nextScenePath))
            {
                if(!Application.CanStreamedLevelBeLoaded(nextScenePath))
                {
                    Debug.LogError("Day-two next scene is not enabled in Build Settings: "+nextScenePath,this);
                    yield break;
                }
                NextSceneLoadStarted=true;
                SceneManager.LoadSceneAsync(nextScenePath,LoadSceneMode.Single);
            }
        }
        private void SetStep(Step step,string text)
        {
            CurrentStep=step; Objective=text; RefreshGates();
            // Objectives remain internal story state; the player is guided by light only.
            Debug.Log("Day 2: "+step+" — "+text,this);
        }
        private void RefreshGates()
        {
            int lightIndex=CurrentStep==Step.Waking || CurrentStep==Step.Mirror ? 0 :
                CurrentStep==Step.Breakfast ? 1 : CurrentStep==Step.Search ? 2 :
                CurrentStep==Step.ExitReady || CurrentStep==Step.Exiting ? 3 : -1;
            if(guidanceGroups!=null)
                for(int i=0;i<guidanceGroups.Length;i++)
                    if(guidanceGroups[i]!=null && guidanceGroups[i].activeSelf!=(i==lightIndex))
                        guidanceGroups[i].SetActive(i==lightIndex);
            if(mirror!=null) mirror.SetAvailable(CurrentStep==Step.Mirror);
            if(jewelry!=null) jewelry.SetAvailable(CurrentStep==Step.Search && !jewelry.Collected);
            if(entrance!=null) entrance.SetAvailable(CurrentStep==Step.ExitReady);
        }
        private void OnDisable()
        {
            if(mirror!=null) mirror.completed.RemoveListener(OnInteraction);
            if(jewelry!=null) jewelry.completed.RemoveListener(OnInteraction);
            if(entrance!=null) entrance.completed.RemoveListener(OnInteraction);
            if(routine!=null) StopCoroutine(routine);
            routine=null;
            if(firstPersonCamera!=null)
            { firstPersonCamera.enabled=originalCameraEnabled; firstPersonCamera.transform.localPosition=cameraPosition; }
            if(exitCamera!=null) exitCamera.enabled=false;
            if(fade!=null) fade.alpha=0;
            if(cinemaBars!=null) cinemaBars.alpha=0;
            if(music!=null)
            { music.pitch=originalPitch; if(!musicWasPlaying) music.Stop(); }
        }
    }
}
