using System;
using NUnit.Framework;
using UnityEngine;
namespace SmallWonders.Spatial.Tests
{
    public sealed class HabitatMappingTests
    {
        [Test]public void DefaultPeopleAreEightToTenCentimetres(){var c=new HabitatCalibration();c.Validate();Assert.That(c.StandingHeightMetres,Is.InRange(.08f,.10f));}
        [Test]public void GridAxesMapThroughAnchorYawAndScale(){var c=new HabitatCalibration{x=2,y=.6f,z=3,yaw=90,metresPerCell=.085f};Vector3 a=c.WorldPosition(0),x=c.WorldPosition(1),z=c.WorldPosition(16);Assert.Less((x-a-new Vector3(0,0,-.085f)).magnitude,.00001f);Assert.Less((z-a-new Vector3(.085f,0,0)).magnitude,.00001f);Assert.AreEqual(.6f,a.y);}
        [Test]public void InvalidCalibrationIsRejected(){Assert.Throws<ArgumentException>(()=>new HabitatCalibration{metresPerCell=0}.Validate());Assert.Throws<ArgumentException>(()=>new HabitatCalibration{x=float.NaN}.Validate());}
    }
}
