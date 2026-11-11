using UnityEngine;

namespace Undertow.UI
{
    public static class GameTypography
    {
        private static Font font;

        public static Font Font
        {
            get
            {
                if (!font) font = Resources.Load<Font>("AkwaRoughDemo-Bold") ??
                    Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
                return font;
            }
        }

        public static GUIStyle Style(GUIStyle source) =>
            new GUIStyle(source) { font = Font, fontStyle = FontStyle.Normal };
    }
}
