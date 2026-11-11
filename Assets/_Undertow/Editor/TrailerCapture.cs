using System;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.Media;
using UnityEngine;

[InitializeOnLoad] public static class TrailerCapture
{
 const string Out="Artifacts/Trailer";
 static TrailerCapture(){EditorApplication.update+=Poll;}
 static void Poll(){if(EditorApplication.isCompiling||EditorApplication.isUpdating)return;var p="Temp/Trailer.probe";if(!File.Exists(p))return;File.Delete(p);try{Directory.CreateDirectory(Out);var b=new StringBuilder();foreach(var t in typeof(MediaEncoder).Assembly.GetTypes().Where(t=>t.Namespace=="UnityEditor.Media")){if(!t.Name.Contains("Encoder")&&!t.Name.Contains("Track")&&!t.Name.Contains("Rational")&&!t.IsEnum)continue;b.AppendLine(t.FullName);if(t.IsEnum)b.AppendLine(string.Join(",",Enum.GetNames(t)));foreach(var c in t.GetConstructors())b.AppendLine(c.ToString());foreach(var f in t.GetFields())b.AppendLine(f.FieldType+" "+f.Name);}File.WriteAllText(Out+"/MediaApi.txt",b.ToString());}catch(Exception e){File.WriteAllText(Out+"/Error.txt",e.ToString());}}
}
