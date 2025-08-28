using PtrinhBacII;

namespace Test_PtrinhBacII
{
    [TestClass]
    public class UnitTest1
    {
        [TestMethod]
        public void Test_NotQuadraticEquation()
        {
            double a = 0, b = 2, c = 1;
            string expected = "not a ptrinhbac2";
            
            string result = GiaiPT.findX(a, b, c);
            Assert.AreEqual(expected, result);
        }

        [TestMethod]
        public void Test_TwoDistinctRealRoots()
        {
            double a = 1, b = -3, c = 2;
            string expected = "x1 = 2, x2 = 1";
            string result = GiaiPT.findX(a, b, c);
            Assert.AreEqual(expected, result);
        }

        [TestMethod]
        public void Test_OneDoubleRoot()
        {
            double a = 1, b = 2, c = 1;
            string expected = "nghiemkep: x = -1";
            string result = GiaiPT.findX(a, b, c);
            Assert.AreEqual(expected, result);
        }

        [TestMethod]
        public void Test_NoRealRoots()
        {
            double a = 1, b = 0, c = 1;
            string expected = "vo nghiem";
            string result = GiaiPT.findX(a, b, c);
            Assert.AreEqual(expected, result);
        }
    }
}