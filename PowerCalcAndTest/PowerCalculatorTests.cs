using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using PowerCalc;

namespace PowerCalcAndTest
{
    [TestClass]
    public class PowerCalculatorTests
    {
        [TestMethod] 
        public void TestPositiveExponent()
        {
            Assert.AreEqual(PowerCalculator.CalculatePower(2, 3), 8);
        }
        [TestMethod] 
        public void TestZeroExponent()
        {
            Assert.AreEqual(PowerCalculator.CalculatePower(2, 0), 1);
        }
        [TestMethod] 
        public void TestNegativeExponent()
        {
            Assert.AreEqual(PowerCalculator.CalculatePower(2, -2), 0.25);
        }
        [TestMethod] 
        public void TestZeroBasePositiveExponent()
        {
            Assert.AreEqual(PowerCalculator.CalculatePower(0, 5), 0);
        }
        [TestMethod] 
        public void TestZeroBaseZeroExponent()
        {
            Assert.AreEqual(PowerCalculator.CalculatePower(0, 0), 1);
        }
        [TestMethod] 
        public void TestOneBaseAnyExponent()
        {
            Assert.AreEqual(PowerCalculator.CalculatePower(1, 100), 1);
        }
        [TestMethod] 
        public void TestNegativeBaseEvenExponent()
        {
            Assert.AreEqual(PowerCalculator.CalculatePower(-3, 4), 81);
        }
        [TestMethod] 
        public void TestNegativeBaseOddExponent()
        {
            Assert.AreEqual(PowerCalculator.CalculatePower(-2, 3), -8);
        }
        [TestMethod] 
        public void TestNegativeBaseNegativeExponent()
        {
            Assert.AreEqual(PowerCalculator.CalculatePower(-2, -2), 0.25);
        }
    }
}
