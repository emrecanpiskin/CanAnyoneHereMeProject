#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

public class DeveloperNotes : EditorWindow
{
    private string notes = "";

    // Üst menüye buton ekler: Window > Notlarım
    [MenuItem("Window/Notlarım")]
    public static void ShowWindow()
    {
        GetWindow<DeveloperNotes>("Notlarım");
    }

    private void OnEnable()
    {
        // Notları EditorPrefs ile bilgisayara kaydeder (Unity kapansa da silinmez)
        notes = EditorPrefs.GetString("DevNotes_SesimiDuyanVarMi", "Buraya notlarını yazabilirsin...");
    }

    private void OnGUI()
    {
        GUILayout.Label("Sesimi Duyan Var Mı? - Geliştirici Notları", EditorStyles.boldLabel);

        // Metin yazma alanı
        notes = EditorGUILayout.TextArea(notes, GUILayout.ExpandHeight(true));

        // Kaydet butonu
        if (GUILayout.Button("Notları Kaydet"))
        {
            EditorPrefs.SetString("DevNotes_SesimiDuyanVarMi", notes);
            Debug.Log("Notlar başarıyla kaydedildi!");
        }
    }
}
#endif