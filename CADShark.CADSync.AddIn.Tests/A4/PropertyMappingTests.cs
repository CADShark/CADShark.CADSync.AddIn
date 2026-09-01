using CADShark.Common.SolidWorks.Core;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using SolidWorks.Interop.swconst;

namespace CADShark.CADSync.Tests.A4
{
    /// <summary>
    /// Narrow regression coverage for the A4 property-access boundary seam
    /// (<see cref="PropertyMapping"/>). The seam is a pure, managed result-code
    /// interpreter with no COM calls, so it is exercised with the real swconst
    /// enum values exactly as the production <c>SwPropertyManager</c> uses them.
    /// </summary>
    [TestClass]
    public class PropertyMappingTests
    {
        [TestMethod]
        public void MapGetResult_ResolvedValue_ReturnsResolvedValue()
        {
            const string resolved = "АБВГ.12345.001";
            var result = PropertyMapping.MapGetResult(
                (int)swCustomInfoGetResult_e.swCustomInfoGetResult_ResolvedValue, resolved);
            Assert.AreEqual(resolved, result);
        }

        [TestMethod]
        public void MapGetResult_NotResolved_ReturnsEmptyString()
        {
            const string resolved = "unused";
            var result = PropertyMapping.MapGetResult(
                (int)swCustomInfoGetResult_e.swCustomInfoGetResult_NotPresent, resolved);
            Assert.AreEqual(string.Empty, result);
        }

        [TestMethod]
        public void MapGetResult_UnknownCode_ReturnsEmptyString()
        {
            const string resolved = "unused";
            var result = PropertyMapping.MapGetResult(int.MaxValue, resolved);
            Assert.AreEqual(string.Empty, result);
        }

        [TestMethod]
        public void IsAddSuccessful_AddedOrChanged_IsTrue()
        {
            var result = PropertyMapping.IsAddSuccessful(
                (int)swCustomInfoAddResult_e.swCustomInfoAddResult_AddedOrChanged);
            Assert.IsTrue(result);
        }

        [TestMethod]
        public void IsAddSuccessful_OtherOutcome_IsFalse()
        {
            var result = PropertyMapping.IsAddSuccessful(
                (int)swCustomInfoAddResult_e.swCustomInfoAddResult_GenericFail);
            Assert.IsFalse(result);
        }

        [TestMethod]
        public void IsAddSuccessful_UnknownCode_IsFalse()
        {
            var result = PropertyMapping.IsAddSuccessful(int.MinValue);
            Assert.IsFalse(result);
        }
    }
}
