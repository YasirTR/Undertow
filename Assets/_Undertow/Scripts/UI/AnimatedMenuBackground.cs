using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

namespace Undertow.UI
{
    [DisallowMultipleComponent]
    public sealed class AnimatedMenuBackground : MonoBehaviour
    {
        [SerializeField] private VideoClip clip;

        private RawImage background;
        private VideoPlayer player;

        private void Awake()
        {
            if (!clip) return;

            var frame = new GameObject("Animated background", typeof(RectTransform), typeof(RawImage));
            var rect = (RectTransform)frame.transform;
            rect.SetParent(transform, false);
            rect.SetAsFirstSibling();
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = rect.offsetMax = Vector2.zero;
            background = frame.GetComponent<RawImage>();
            background.raycastTarget = false;
            background.enabled = false;

            player = gameObject.AddComponent<VideoPlayer>();
            player.playOnAwake = false;
            player.source = VideoSource.VideoClip;
            player.clip = clip;
            player.renderMode = VideoRenderMode.APIOnly;
            player.audioOutputMode = VideoAudioOutputMode.None;
            player.timeUpdateMode = VideoTimeUpdateMode.UnscaledGameTime;
            player.isLooping = true;
            player.waitForFirstFrame = true;
        }

        private void OnEnable()
        {
            if (!player) return;
            player.frameReady += ShowFirstFrame;
            player.errorReceived += KeepStillBackground;
            player.sendFrameReadyEvents = true;
            player.Play();
        }

        private void ShowFirstFrame(VideoPlayer source, long frame)
        {
            if (!source.texture) return;
            background.texture = source.texture;
            background.enabled = true;
            source.sendFrameReadyEvents = false;
        }

        private void KeepStillBackground(VideoPlayer source, string error)
        {
            background.enabled = false;
            Debug.LogWarning($"Animated menu background could not play: {error}", this);
        }

        private void OnDisable()
        {
            if (!player) return;
            player.frameReady -= ShowFirstFrame;
            player.errorReceived -= KeepStillBackground;
            player.Stop();
            background.enabled = false;
            background.texture = null;
        }
    }
}
