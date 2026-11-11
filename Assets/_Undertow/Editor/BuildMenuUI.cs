using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Undertow.UI;

namespace Undertow.EditorTools
{
    public static class BuildMenuUI
    {
        public const string MainScene="Assets/_Undertow/Scenes/Game/MainMenu.unity";
        public const string PrefabPath="Assets/_Undertow/Prefabs/UI/UndertowMenu.prefab";
        private static readonly Color Ink=new(.055f,.065f,.059f,.94f), Paper=new(.88f,.85f,.76f), Gold=new(.61f,.49f,.30f);
        private static Font font;
        public static void Build()
        {
            if(File.Exists(MainScene) || File.Exists(PrefabPath)) throw new Exception("UI already exists; edit prefab/scenes directly.");
            Directory.CreateDirectory("Assets/_Undertow/Scenes/Game");
            Directory.CreateDirectory("Assets/_Undertow/Prefabs/UI");
            AssetDatabase.Refresh();
            const string backgroundPath="Assets/_Undertow/Art/UI/MenuBackground.png";
            var importer=(TextureImporter)AssetImporter.GetAtPath(backgroundPath);
            importer.textureType=TextureImporterType.Sprite; importer.spriteImportMode=SpriteImportMode.Single;
            importer.mipmapEnabled=false; importer.maxTextureSize=2048; importer.SaveAndReimport();
            var sprite=AssetDatabase.LoadAssetAtPath<Sprite>(backgroundPath);
            font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
            var camera=new GameObject("Menu Camera").AddComponent<Camera>();
            camera.tag="MainCamera"; camera.clearFlags=CameraClearFlags.SolidColor; camera.backgroundColor=Color.black;
            camera.gameObject.AddComponent<AudioListener>();
            var root=Rect("UndertowMenu",null);
            var canvas=root.gameObject.AddComponent<Canvas>(); canvas.renderMode=RenderMode.ScreenSpaceOverlay; canvas.sortingOrder=100;
            var scaler=root.gameObject.AddComponent<CanvasScaler>(); scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution=new Vector2(1600,900); scaler.matchWidthOrHeight=.5f;
            root.gameObject.AddComponent<GraphicRaycaster>();
            var controller=root.gameObject.AddComponent<MenuController>();
            var events=new GameObject("EventSystem",typeof(EventSystem),typeof(InputSystemUIInputModule));
            events.transform.SetParent(root,false); events.GetComponent<InputSystemUIInputModule>().AssignDefaultActions();
            var background=Image("Background_ReplaceSpriteHere",root,new Color(1,1,1,1)); Stretch(background.rectTransform);
            background.sprite=sprite;
            var fit=background.gameObject.AddComponent<AspectRatioFitter>(); fit.aspectMode=AspectRatioFitter.AspectMode.EnvelopeParent; fit.aspectRatio=sprite.rect.width/sprite.rect.height;
            controller.backdrop=background.gameObject;
            var veil=Image("DarkVeil",background.transform,new Color(0,0,0,.32f)); Stretch(veil.rectTransform);
            var side=Image("LeftShade",background.transform,new Color(.015f,.02f,.018f,.64f));
            side.rectTransform.anchorMin=Vector2.zero;side.rectTransform.anchorMax=new Vector2(.49f,1);side.rectTransform.offsetMin=Vector2.zero;side.rectTransform.offsetMax=Vector2.zero;
            var pauseShade=Image("PauseShade",root,new Color(.015f,.02f,.018f,.88f));Stretch(pauseShade.rectTransform);controller.pauseShade=pauseShade.gameObject;
            var home=Panel("Home",root,false);controller.homePanel=home.gameObject;
            Text("Title",home,"UNDERTOW",76,new Rect(100,125,650,100));
            Text("Subtitle",home,"PSİKOLOJİK GERİLİM",17,new Rect(105,225,500,30),Gold);
            var line=Image("Rule",home,Gold);Place(line.rectTransform,new Rect(105,272,80,2));
            Button("Play",home,"Oyna",new Rect(105,315,365,60),controller.Play);
            Button("Settings",home,"Ayarlar",new Rect(105,390,365,60),controller.OpenSettings);
            Button("Credits",home,"Credits",new Rect(105,465,365,60),controller.OpenCredits);
            Button("Quit",home,"Çıkış",new Rect(105,540,365,60),controller.Quit);
            Text("Footer",home,"EGE DEMİR  /  YASİR SAKALLI",14,new Rect(105,815,600,28),new Color(.55f,.55f,.48f));
            var pause=Panel("Pause",root,true);controller.pausePanel=pause.gameObject;
            Heading(pause,"DURAKLATILDI","Bir nefes al.");
            Button("Resume",pause,"Oyuna Devam Et",new Rect(65,215,730,60),controller.Resume);
            Button("MainMenu",pause,"Ana Menü",new Rect(65,295,730,60),controller.MainMenu);
            var settings=Panel("Settings",root,true);controller.settingsPanel=settings.gameObject;
            Heading(settings,"AYARLAR","Deneyimi kendine göre düzenle.");
            Button("Sound",settings,"Ses Ayarları",new Rect(65,215,730,60),controller.OpenSound);
            Button("Display",settings,"Görüntü Ayarları",new Rect(65,295,730,60),controller.OpenDisplay);
            Back(settings,controller);
            var sound=Panel("Sound",root,true);controller.soundPanel=sound.gameObject;
            Heading(sound,"SES AYARLARI","Ses seviyeleri");
            controller.masterSlider=SliderRow(sound,"Master","Genel Ses",215,controller.SetMaster,out controller.masterValue);
            controller.musicSlider=SliderRow(sound,"Music","Müzik",315,controller.SetMusic,out controller.musicValue);
            controller.effectsSlider=SliderRow(sound,"Effects","Ses Efektleri",415,controller.SetEffects,out controller.effectsValue);
            Back(sound,controller);
            var display=Panel("Display",root,true);controller.displayPanel=display.gameObject;
            Heading(display,"GÖRÜNTÜ AYARLARI","Ekran ve görsel konfor");
            Text("ResolutionLabel",display,"Çözünürlük",23,new Rect(65,190,340,40));
            Button("Previous",display,"‹",new Rect(430,190,60,45),controller.PreviousResolution);
            controller.resolutionValue=Text("ResolutionValue",display,"1920 × 1080",23,new Rect(495,190,235,45));controller.resolutionValue.alignment=TextAnchor.MiddleCenter;
            Button("Next",display,"›",new Rect(735,190,60,45),controller.NextResolution);
            Text("FullscreenLabel",display,"Ekran Modu",23,new Rect(65,265,330,45));
            var screenButton=Button("Fullscreen",display,"Tam ekran",new Rect(430,265,365,45),controller.ToggleFullscreen);
            controller.fullscreenValue=screenButton.GetComponentInChildren<Text>();
            controller.visualSlider=SliderRow(display,"Visual","Efekt Yoğunluğu",350,controller.SetVisual,out controller.visualValue);
            Text("ComfortHint",display,"Gren, ekran kenarı kararması ve görüntü bozulmalarını azaltır.",17,new Rect(65,440,730,45),new Color(.61f,.62f,.55f));
            Button("ApplyDisplay",display,"Uygula",new Rect(430,520,365,55),controller.ApplyDisplay);
            Back(display,controller);
            var credits=Panel("Credits",root,true);controller.creditsPanel=credits.gameObject;
            Heading(credits,"CREDITS","Undertow");
            Text("CreditsText_EditHere",credits,"GELİŞTİRME\nEge Demir\nYasir Sakallı\n\nGÖRSEL TASARIM\nSatenay Akcan\nNihal Alkış",25,new Rect(65,200,730,330));
            Back(credits,controller);
            controller.status=Text("Status",root,"",20,new Rect(100,860,1400,30));
            controller.Show(MenuController.Page.Home);
            PrefabUtility.SaveAsPrefabAssetAndConnect(root.gameObject,PrefabPath,InteractionMode.AutomatedAction);
            EditorSceneManager.SaveScene(scene,MainScene);
            var game=EditorSceneManager.OpenScene(BuildInteractionBlockout.ScenePath);
            var gameUI=(GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath));
            var gameController=gameUI.GetComponent<MenuController>();gameController.gameplay=true;
            gameController.Show(MenuController.Page.Hidden);
            PrefabUtility.RecordPrefabInstancePropertyModifications(gameController);
            Camera.main.gameObject.AddComponent<VisualComfortSettings>();
            var audio=new GameObject("Audio_SettingsChannels");
            foreach(var channel in new[]{SettingsAudioSource.Channel.Music,SettingsAudioSource.Channel.Effects})
            {
                var go=new GameObject(channel.ToString());go.transform.SetParent(audio.transform,false);
                var source=go.AddComponent<AudioSource>();source.playOnAwake=false;source.loop=channel==SettingsAudioSource.Channel.Music;
                go.AddComponent<SettingsAudioSource>().channel=channel;
            }
            EditorSceneManager.SaveScene(game);
            EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene(MainScene,true),new EditorBuildSettingsScene(BuildInteractionBlockout.ScenePath,true)}
                .Concat(EditorBuildSettings.scenes.Where(s=>s.path!=MainScene && s.path!=BuildInteractionBlockout.ScenePath)).ToArray();
            AssetDatabase.SaveAssets();
            Debug.Log("MENU_BUILD_PASS: prefab, main scene, gameplay pause, settings channels and startup scene order saved.");
            RenderPreviews();
        }
        private static RectTransform Rect(string name,Transform parent)
        {
            var t=new GameObject(name,typeof(RectTransform)).GetComponent<RectTransform>();if(parent!=null)t.SetParent(parent,false);return t;
        }
        private static Image Image(string name,Transform parent,Color color)
        {
            var image=Rect(name,parent).gameObject.AddComponent<Image>();image.color=color;return image;
        }
        private static void Stretch(RectTransform r) {r.anchorMin=Vector2.zero;r.anchorMax=Vector2.one;r.offsetMin=Vector2.zero;r.offsetMax=Vector2.zero;}
        private static void Place(RectTransform r,Rect area)
        {
            r.anchorMin=r.anchorMax=new Vector2(0,1);r.pivot=new Vector2(0,1);r.anchoredPosition=new Vector2(area.x,-area.y);r.sizeDelta=area.size;
        }
        private static RectTransform Panel(string name,Transform parent,bool card)
        {
            var r=Rect(name,parent);
            if(!card) {Stretch(r);return r;}
            r.anchorMin=r.anchorMax=new Vector2(.5f,.5f);r.pivot=new Vector2(.5f,.5f);r.sizeDelta=new Vector2(860,680);
            r.gameObject.AddComponent<Image>().color=Ink;
            var accent=Image("Accent",r,Gold);Place(accent.rectTransform,new Rect(65,55,60,3));
            return r;
        }
        private static Text Text(string name,Transform parent,string value,int size,Rect area,Color? color=null)
        {
            var text=Rect(name,parent).gameObject.AddComponent<Text>();Place(text.rectTransform,area);
            text.font=font;text.fontSize=size;text.text=value;text.color=color??Paper;
            text.alignment=TextAnchor.UpperLeft;text.raycastTarget=false;text.supportRichText=false;
            return text;
        }
        private static Button Button(string name,Transform parent,string label,Rect area,UnityAction action)
        {
            var image=Image(name,parent,new Color(.10f,.115f,.10f,.92f));Place(image.rectTransform,area);
            var button=image.gameObject.AddComponent<Button>();button.targetGraphic=image;
            var colors=button.colors;colors.normalColor=Color.white;colors.highlightedColor=new Color(1.7f,1.55f,1.25f);colors.selectedColor=colors.highlightedColor;
            colors.pressedColor=new Color(.7f,.65f,.5f);colors.fadeDuration=.12f;button.colors=colors;
            var text=Text("Label",image.transform,label,25,new Rect(24,0,area.width-36,area.height));text.alignment=TextAnchor.MiddleLeft;
            var accent=Image("Edge",image.transform,Gold);Place(accent.rectTransform,new Rect(0,0,2,area.height));accent.raycastTarget=false;
            UnityEventTools.AddPersistentListener(button.onClick,action);return button;
        }
        private static void Heading(Transform panel,string title,string subtitle)
        {
            Text("Heading",panel,title,38,new Rect(65,85,740,60));Text("Subtitle",panel,subtitle,18,new Rect(65,145,730,30),new Color(.62f,.62f,.55f));
        }
        private static void Back(Transform panel,MenuController controller) => Button("Back",panel,"Geri",new Rect(65,585,220,50),controller.Back);
        private static Slider SliderRow(Transform parent,string name,string label,float y,UnityAction<float> changed,out Text value)
        {
            Text(name+"Label",parent,label,23,new Rect(65,y,540,32));
            value=Text(name+"Value",parent,"100%",22,new Rect(690,y,105,32),Gold);value.alignment=TextAnchor.MiddleRight;
            var root=Rect(name+"Slider",parent);Place(root,new Rect(65,y+43,730,28));
            var slider=root.gameObject.AddComponent<Slider>();slider.minValue=0;slider.maxValue=1;
            var track=Image("Track",root,new Color(.2f,.22f,.19f));Stretch(track.rectTransform);track.rectTransform.offsetMin=new Vector2(0,10);track.rectTransform.offsetMax=new Vector2(0,-10);
            var fill=Image("Fill",root,Gold);Stretch(fill.rectTransform);fill.rectTransform.offsetMin=new Vector2(0,10);fill.rectTransform.offsetMax=new Vector2(0,-10);slider.fillRect=fill.rectTransform;
            var handleArea=Rect("HandleArea",root);Stretch(handleArea);handleArea.offsetMin=new Vector2(9,0);handleArea.offsetMax=new Vector2(-9,0);
            var handle=Image("Handle",handleArea,Paper);handle.rectTransform.sizeDelta=new Vector2(18,28);slider.handleRect=handle.rectTransform;slider.targetGraphic=handle;
            UnityEventTools.AddPersistentListener(slider.onValueChanged,changed);return slider;
        }
        public static void RenderPreviews()
        {
            EditorSceneManager.OpenScene(MainScene);font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            var controller=UnityEngine.Object.FindFirstObjectByType<MenuController>();var canvas=controller.GetComponent<Canvas>();var camera=Camera.main;
            canvas.renderMode=RenderMode.ScreenSpaceCamera;canvas.worldCamera=camera;canvas.planeDistance=1;
            var rt=new RenderTexture(1280,720,24);camera.targetTexture=rt;
            Directory.CreateDirectory("Artifacts/MenuPreview");
            foreach(var page in new[]{MenuController.Page.Home,MenuController.Page.Settings,MenuController.Page.Sound,MenuController.Page.Display,MenuController.Page.Credits,MenuController.Page.Pause})
            {
                controller.gameplay=page==MenuController.Page.Pause;controller.Show(page);controller.RefreshSliders();
                Canvas.ForceUpdateCanvases();camera.Render();RenderTexture.active=rt;
                var image=new Texture2D(1280,720,TextureFormat.RGB24,false);image.ReadPixels(new Rect(0,0,1280,720),0,0);image.Apply();
                File.WriteAllBytes("Artifacts/MenuPreview/"+page+".png",image.EncodeToPNG());UnityEngine.Object.DestroyImmediate(image);
            }
            RenderTexture.active=null;camera.targetTexture=null;UnityEngine.Object.DestroyImmediate(rt);Time.timeScale=1;AudioListener.pause=false;
        }
    }
}
