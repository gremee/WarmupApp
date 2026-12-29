using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Diagnostics;

namespace MathLib.Tests
{
    [TestClass]
    public class UnitTest1
    {
        [TestMethod]
        public void Divide_10By2_Returns5()
        {
            var calc = new Calculator();
            double actual = calc.Divide(10, 2);
            Assert.AreEqual(5, actual);
        }
    }
}
