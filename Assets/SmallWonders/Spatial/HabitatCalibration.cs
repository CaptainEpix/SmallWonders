using System;
using UnityEngine;

namespace SmallWonders.Spatial
{
    [Serializable] public sealed class HabitatCalibration
    {
        // Manually calibrated against the emulator bedroom; no room recognition.
        public float x=0, y=.85f, z=2.6f, yaw=0, metresPerCell=.085f;
        public int activitySpeed=1;
        public bool paused,controller;
        public int advanceTo; // Optional absolute study tick. Only steps forward while paused.
        public bool labels=false, frame=false, diagnostics=false;
        public bool marks=true; // V04: placeholder response marks over the residents' own body language
        public void Validate()
        {
            foreach(float v in new[]{x,y,z,yaw,metresPerCell})if(float.IsNaN(v)||float.IsInfinity(v))throw new ArgumentException("Calibration must be finite");
            if(advanceTo<0||advanceTo>6000||Mathf.Abs(x)>20||Mathf.Abs(y)>10||Mathf.Abs(z)>20||metresPerCell<.025f||metresPerCell>.15f||activitySpeed<1||activitySpeed>16)throw new ArgumentException("Calibration outside developer bounds");
        }
        public Vector3 LogicalPosition(int cell)=>new Vector3(cell%16-7.5f,0,cell/16-5.5f);
        public Vector3 WorldPosition(int cell)=>new Vector3(x,y,z)+Quaternion.Euler(0,yaw,0)*(LogicalPosition(cell)*metresPerCell);
        public float StandingHeightMetres=>1.08f*metresPerCell;
    }
}
