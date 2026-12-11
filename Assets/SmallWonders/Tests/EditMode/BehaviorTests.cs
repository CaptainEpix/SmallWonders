using NUnit.Framework;
using System.IO;
using SmallWonders.Core;
using SmallWonders.Validation;
namespace SmallWonders.Tests
{
    public class BehaviorTests
    {
        Catalog c;
        [SetUp]public void Setup()=>c=Catalog.Load(File.ReadAllText("Assets/SmallWonders/Content/Resources/actions.txt"));
        [Test] public void B01_Replay()=>TestContext.WriteLine(Acceptance.B01(c));
        [Test] public void B02_Utility()=>TestContext.WriteLine(Acceptance.B02(c));
        [Test] public void B03_Emergency()=>TestContext.WriteLine(Acceptance.B03(c));
        [Test] public void B04_Claims()=>TestContext.WriteLine(Acceptance.B04(c));
        [Test] public void B05_Ledger()=>TestContext.WriteLine(Acceptance.B05(c));
        [Test] public void B06_Soak()=>TestContext.WriteLine(Acceptance.B06(c,out string _));
        [Test] public void B07_Individuality()=>TestContext.WriteLine(Acceptance.B07(c));
    }
}
