using UnityEngine;
using SmallWonders.Core;
using SmallWonders.Presentation;
namespace SmallWonders.Spatial
{
    public sealed class SettlementPresenter : MonoBehaviour
    {
        public Material materialTemplate;
        public Font labelFont;
        public SettlementPresentation View { get; private set; }
        public void Initialize(Simulation simulation,Transform habitat,Camera camera){View?.Dispose();View=new SettlementPresentation(simulation,habitat,camera,true,materialTemplate,labelFont);}
        public void Draw(HabitatCalibration calibration){View?.Draw(calibration.paused?0:Time.unscaledDeltaTime*calibration.activitySpeed,calibration.labels,calibration.frame,calibration.diagnostics);}
        void OnDestroy(){View?.Dispose();}
    }
}
