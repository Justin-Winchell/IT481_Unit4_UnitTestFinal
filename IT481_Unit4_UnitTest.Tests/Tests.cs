using IT481_Unit4_UnitTest.Code;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace IT481_Unit4_UnitTest.Tests
{
    [TestClass]
    public class Tests
    {
        [TestMethod]
        public void Example1_Test_FirstThreeItems()
        {
            int[] data = { 10, 5, 8, 3, 12 };
            int result = Program.Example1(data, 3); // look at first 3 items
            Assert.AreEqual(5, result, "Example1 should return the smallest value in the first 3 items");
        }

        [TestMethod]
        public void Example1_Test_AllItems()
        {
            int[] data = { 7, 2, 9, 4 };
            int result = Program.Example1(data, data.Length); // look at all items
            Assert.AreEqual(2, result, "Example1 should return the smallest value in the entire array");
        }

        [TestMethod]
        public void Example2_Test_SmallArray()
        {
            int[] data = { 1, 2, 3 };
            Program.Example2(data);
            Assert.IsTrue(true, "Example2 executed without errors on small array.");
        }

        [TestMethod]
        public void Example2_Test_LargerArray()
        {
            int[] data = { 10, 20, 30, 40, 50 };
            Program.Example2(data);
            Assert.IsTrue(true, "Example2 executed without errors on larger array.");
        }

        [TestMethod]
        public void Example3_Test_FoundA()
        {
            int[] data = { 10, 1, 2 };
            bool found = Program.Example3(data);
            Assert.IsTrue(found, "Example3 should return true because 'a' is in the array");
        }

        [TestMethod]
        public void Example3_Test_NoneFound()
        {
            int[] data = { 7, 8, 9 };
            bool found = Program.Example3(data);
            Assert.IsFalse(found, "Example3 should return false because neither 'a' nor 'b' are in the array");
        }
    }
}
