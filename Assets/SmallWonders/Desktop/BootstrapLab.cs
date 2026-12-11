using UnityEngine;
using UnityEngine.UIElements;
using SmallWonders.Core;
namespace SmallWonders.Desktop
{
    public sealed class BootstrapLab : MonoBehaviour
    {
        ClockContract clock = new ClockContract(); Pcg32 rng = new Pcg32(42,54); Catalog catalog;
        double accumulator; Label status;
        void Start() {
            catalog=Catalog.Load(Resources.Load<TextAsset>("actions").text);
            var doc=gameObject.AddComponent<UIDocument>(); var panel=ScriptableObject.CreateInstance<PanelSettings>(); panel.scaleMode=PanelScaleMode.ScaleWithScreenSize; panel.referenceResolution=new Vector2Int(1280,720); panel.themeStyleSheet=Resources.Load<ThemeStyleSheet>("LabTheme"); doc.panelSettings=panel;
            status=new Label("B0 fixture"); status.style.fontSize=22; status.style.color=Color.white; status.style.backgroundColor=new Color(.07f,.1f,.14f,.95f); doc.rootVisualElement.Add(status);
        }
        void Update() { accumulator+=Time.unscaledDeltaTime; int count=0; while(accumulator>=.25 && count++<8) { accumulator-=.25; clock.Step(); rng.Next(); } if(status!=null) status.text=$"Small Wonders • B0 fixture | tick {clock.Tick} | {new BootstrapSnapshot(clock,rng,catalog.SourceHash).Hash.Substring(0,16)}"; }
    }
}
