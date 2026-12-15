using NUnit.Framework;
using UnityEngine;
using SmallWonders.Core;
using SmallWonders.Validation;
namespace SmallWonders.Tests
{
    public sealed class B11BehaviorTests
    {
        Catalog Catalog()=>SmallWonders.Core.Catalog.Load(Resources.Load<TextAsset>("actions").text);
        [Test]public void PracticeHasRealEffectsWithoutLearning()=>B11Acceptance.Practice(Catalog());
        [Test]public void DecorationRetainsObjectIdentity()=>B11Acceptance.Decoration(Catalog());
        [Test]public void BeddingTasksFollowActualUse()=>B11Acceptance.Bedding(Catalog());
        [Test]public void CommunalAndSolitaryLeisureAreDistinct()=>B11Acceptance.Company(Catalog());
        [Test]public void CandidateBudgetProtectsSurvival()=>B11Acceptance.BoundedCandidates(Catalog());
    }
}
