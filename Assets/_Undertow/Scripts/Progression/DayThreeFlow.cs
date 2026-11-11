using System.Collections;
using System.Collections.Generic;
using Undertow.Interaction;
using Undertow.Player;
using Undertow.Presentation;
using Undertow.UI;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

namespace Undertow.Progression
{
    [DefaultExecutionOrder(-25)]
    public sealed class DayThreeFlow : MonoBehaviour
    {
        public enum Step { Waking, LivingRoom, ReturnToRoom, Searching, CollectPowder, CloseAndLock, Mirror, Consume, Blackout }
        public Transform player, livingRoomPoint, bedroomPoint;
        public Camera view;
        public InteractionTarget roomDoor, entrance, mirror, powder, lockHandle;
        public InteractionTarget[] searchTargets;
        public GameObject powderObject;
        public GameObject[] guidanceGroups;
        public CanvasGroup fade;
        public PhasePresentation presentation;
        public PlanarMirror mirrorEffect;
        public DayThreeSoundscape soundscape;
        public AudioSource previousMusic;
        public string nextScenePath;
        public UnityEvent dayFinished=new UnityEvent();
        public Step CurrentStep { get; private set; }
        public int SearchesCompleted => searched.Count;
        public bool NextSceneLoadStarted { get; private set; }
        private readonly HashSet<string> searched=new HashSet<string>();
        private readonly HashSet<InteractionTarget> searchDrawers=new HashSet<InteractionTarget>();
        private readonly Dictionary<InteractionTarget,InteractionTarget> searchPickups=new Dictionary<InteractionTarget,InteractionTarget>();
        private Coroutine routine;
        private Quaternion closedDoorRotation;
        private Vector3 closedDoorPosition, cameraPosition;
        private Transform doorPart;
        private PlayerInteractor playerInteractor;
        private PowderUseGesture powderGesture;
        private InteractionTarget previousLockKeyTarget;

        private void Awake()
        {
            if(roomDoor!=null)
            {
                doorPart=roomDoor.movingPart!=null ? roomDoor.movingPart : roomDoor.transform;
                closedDoorRotation=doorPart.localRotation; closedDoorPosition=doorPart.localPosition;
            }
            if(view!=null) cameraPosition=view.transform.localPosition;
            if (player != null) powderGesture = player.GetComponent<PowderUseGesture>();
        }
        private void OnEnable()
        {
            foreach(var target in MainTargets()) if(target!=null) target.completed.AddListener(OnInteraction);
            if(searchTargets!=null) foreach(var target in searchTargets) if(target!=null) target.completed.AddListener(OnInteraction);
            searchDrawers.Clear();
            if(searchTargets!=null) foreach(var point in searchTargets)
            {
                var drawer=point!=null ? point.requiredContainer : null;
                if(drawer!=null && drawer.kind==InteractionKind.Drawer && searchDrawers.Add(drawer))
                    drawer.completed.AddListener(OnSearchDrawer);
            }
            playerInteractor=player!=null ? player.GetComponent<PlayerInteractor>() : null;
            if(playerInteractor!=null)
            { previousLockKeyTarget=playerInteractor.lockKeyTarget; playerInteractor.lockKeyTarget=roomDoor; }
            searchPickups.Clear();
            if(searchTargets!=null)
                foreach(var spill in FindObjectsByType<SearchPhysicsSpill>(FindObjectsInactive.Include,FindObjectsSortMode.None))
                {
                    if(spill.gameObject.scene!=gameObject.scene || spill.props==null) continue;
                    foreach(var point in searchTargets)
                    {
                        if(point==null || point.requiredContainer!=spill.drawer) continue;
                        foreach(var prop in spill.props)
                        {
                            if(prop==null) continue;
                            var pickup=prop.GetComponent<InteractionTarget>();
                            if(pickup==null || searchPickups.ContainsKey(pickup)) continue;
                            searchPickups.Add(pickup,point); pickup.completed.AddListener(OnSearchPickup);
                        }
                    }
                }
        }
        private IEnumerable<InteractionTarget> MainTargets()
        { yield return mirror; yield return powder; yield return roomDoor; }
        private void Start()
        {
            if(player==null || view==null || roomDoor==null || mirror==null || powder==null || lockHandle==null ||
                livingRoomPoint==null || bedroomPoint==null || fade==null || searchTargets==null || searchTargets.Length==0)
            { Debug.LogError("DayThreeFlow scene references are incomplete.",this); enabled=false; return; }
            if(previousMusic!=null) { previousMusic.Stop(); previousMusic.playOnAwake=false; }
            presentation?.SetStage(VisualStage.Search);
            SetStep(Step.Waking);
            routine=StartCoroutine(Wake());
        }
        private IEnumerator Wake()
        {
            float elapsed=0;
            while(elapsed<2f)
            {
                if(!MenuController.BlocksGameplay)
                {
                    elapsed+=Time.deltaTime;
                    float t=Mathf.SmoothStep(0,1,Mathf.Clamp01(elapsed/2));
                    fade.alpha=1-t;
                    view.transform.localPosition=cameraPosition+Vector3.down*(.4f*(1-t));
                }
                yield return null;
            }
            view.transform.localPosition=cameraPosition;
            var avatar=player.GetComponentInChildren<Animator>();
            int idle=Animator.StringToHash("Base Layer.idle");
            if(avatar!=null && avatar.HasState(0,idle))
            { avatar.ResetTrigger("GettingUp"); avatar.CrossFadeInFixedTime(idle,.1f,0); }
            var driver=player.GetComponent<BlockoutFirstPerson>(); if(driver!=null) driver.enabled=true;
            SetStep(Step.LivingRoom); routine=null;
        }
        private bool Near(Transform point,float radius)
        { var delta=player.position-point.position; delta.y=0; return delta.sqrMagnitude<=radius*radius; }
        private void Update()
        {
            if(MenuController.BlocksGameplay || Time.timeScale<=0) return;
            if(CurrentStep==Step.LivingRoom && Near(livingRoomPoint,1.25f)) SetStep(Step.ReturnToRoom);
            else if(CurrentStep==Step.ReturnToRoom && Near(bedroomPoint,1.1f)) SetStep(Step.Searching);
            if(CurrentStep==Step.Searching) foreach(var drawer in searchDrawers)
                if(drawer!=null && drawer.IsOpen && !drawer.IsMoving) OnSearchDrawer(drawer.stableId,"Opened");
            Refresh();
        }
        public bool DoorClosed => doorPart!=null && Quaternion.Angle(doorPart.localRotation,closedDoorRotation)<.5f &&
            Vector3.Distance(doorPart.localPosition,closedDoorPosition)<.01f;
        private void Refresh()
        {
            bool searching=CurrentStep==Step.Searching;
            if(searchTargets!=null) foreach(var target in searchTargets)
                if(target!=null) target.SetAvailable(searching && !searched.Contains(target.stableId));
            if(entrance!=null) entrance.SetAvailable(false);
            if(roomDoor!=null) roomDoor.SetAvailable(CurrentStep!=Step.Waking && (int)CurrentStep<=(int)Step.CloseAndLock);
            bool lockReady=CurrentStep==Step.CloseAndLock && DoorClosed && Near(bedroomPoint,2.4f);
            roomDoor.canLock=lockReady;
            lockHandle.SetAvailable(false);
            if(lockHandle.gameObject.activeSelf) lockHandle.gameObject.SetActive(false);
            bool hasPowder=CurrentStep==Step.CollectPowder || CurrentStep==Step.Consume;
            if(powderObject!=null && powderObject.activeSelf!=hasPowder) powderObject.SetActive(hasPowder);
            powder.SetAvailable(hasPowder);
            mirror.SetAvailable(CurrentStep==Step.Mirror && roomDoor.locked && DoorClosed);
            if(mirrorEffect!=null) mirrorEffect.distortionGain=(int)CurrentStep>=(int)Step.Mirror ? 1.45f : 1f;
            int light=CurrentStep==Step.LivingRoom ? 0 : CurrentStep==Step.ReturnToRoom || searching ? 1 :
                CurrentStep==Step.CollectPowder || CurrentStep==Step.Consume ? 2 : CurrentStep==Step.CloseAndLock ? 3 :
                CurrentStep==Step.Mirror ? 4 : -1;
            if(guidanceGroups!=null) for(int i=0;i<guidanceGroups.Length;i++)
                if(guidanceGroups[i]!=null && guidanceGroups[i].activeSelf!=(i==light)) guidanceGroups[i].SetActive(i==light);
            if(guidanceGroups!=null && guidanceGroups.Length>1 && guidanceGroups[1]!=null)
            {
                var group=guidanceGroups[1].transform;
                foreach(Transform marker in group)
                {
                    bool isSearch=false,complete=false;
                    if(searchTargets!=null) foreach(var point in searchTargets)
                        if(point!=null && marker.name==point.stableId) { isSearch=true; complete=searched.Contains(point.stableId); break; }
                    marker.gameObject.SetActive(searching ? isSearch && !complete : !isSearch);
                }
            }
        }
        private void OnSearchDrawer(string id,string action)
        {
            if(CurrentStep!=Step.Searching || action!="Opened") return;
            foreach(var point in searchTargets)
                if(point!=null && point.requiredContainer!=null && point.requiredContainer.kind==InteractionKind.Drawer
                    && point.requiredContainer.stableId==id)
                    OnInteraction(point.stableId,"Inspected");
        }
        private void OnSearchPickup(string id,string action)
        {
            if(CurrentStep!=Step.Searching || (action!="Collected" && action!="Used" && action!="Inspected")) return;
            foreach(var entry in searchPickups)
                if(entry.Key!=null && entry.Key.stableId==id)
                { OnInteraction(entry.Value.stableId,"Inspected"); return; }
        }
        private void OnInteraction(string id,string action)
        {
            if(CurrentStep==Step.Searching && (action=="Used" || action=="Inspected" || action=="Collected"))
            {
                foreach(var target in searchTargets)
                    if(target!=null && id==target.stableId)
                    {
                        if(!searched.Add(id)) return;
                        if(searched.Count==searchTargets.Length) SetStep(Step.CollectPowder);
                        else Refresh();
                        return;
                    }
            }
            if(id==powder.stableId && action=="Used")
            {
                if(CurrentStep==Step.CollectPowder) SetStep(Step.CloseAndLock);
                else if(CurrentStep==Step.Consume && roomDoor.locked && DoorClosed)
                {
                    if (powderGesture != null) powderGesture.Play();
                    SetStep(Step.Blackout);
                    routine=StartCoroutine(Blackout());
                }
            }
            else if(id==roomDoor.stableId && action=="Locked" && CurrentStep==Step.CloseAndLock && DoorClosed)
            {

                if(roomDoor.locked) SetStep(Step.Mirror);
            }
            else if(id==mirror.stableId && action=="Used" && CurrentStep==Step.Mirror && roomDoor.locked && DoorClosed)
                SetStep(Step.Consume);
        }
        private void SetStep(Step step)
        { CurrentStep=step; Refresh(); Debug.Log("Day 3: "+step,this); }
        private IEnumerator Blackout()
        {
            soundscape?.StopSounds();
            // Let the visible gesture finish before the screen starts to fade.
            while (powderGesture != null && powderGesture.IsPlaying) yield return null;
            float elapsed=0;
            while(elapsed<2.2f)
            {
                if(!MenuController.BlocksGameplay) { elapsed+=Time.deltaTime; fade.alpha=Mathf.Clamp01(elapsed/2.2f); }
                yield return null;
            }
            fade.alpha=1; yield return null;
            while(MenuController.BlocksGameplay) yield return null;
            dayFinished.Invoke(); routine=null;
            if(!NextSceneLoadStarted && !string.IsNullOrWhiteSpace(nextScenePath))
            {
                if(!Application.CanStreamedLevelBeLoaded(nextScenePath))
                { Debug.LogError("Day 4 must be enabled in Build Settings: "+nextScenePath,this); yield break; }
                NextSceneLoadStarted=true; SceneManager.LoadSceneAsync(nextScenePath,LoadSceneMode.Single);
            }
        }
        private void OnDisable()
        {
            foreach(var target in MainTargets()) if(target!=null) target.completed.RemoveListener(OnInteraction);
            if(searchTargets!=null) foreach(var target in searchTargets) if(target!=null) target.completed.RemoveListener(OnInteraction);
            foreach(var drawer in searchDrawers) if(drawer!=null) drawer.completed.RemoveListener(OnSearchDrawer);
            searchDrawers.Clear();
            foreach(var entry in searchPickups) if(entry.Key!=null) entry.Key.completed.RemoveListener(OnSearchPickup);
            searchPickups.Clear();
            if(routine!=null) StopCoroutine(routine); routine=null;
            if(view!=null) view.transform.localPosition=cameraPosition;
            if(playerInteractor!=null && playerInteractor.lockKeyTarget==roomDoor) playerInteractor.lockKeyTarget=previousLockKeyTarget;
        }
    }
}
