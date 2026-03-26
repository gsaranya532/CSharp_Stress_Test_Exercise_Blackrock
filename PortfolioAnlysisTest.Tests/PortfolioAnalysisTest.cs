using PortfolioAnalysis.Helpers;
using PortfolioAnalysis.Models;
using System.Collections;
using System.Collections.Generic;
using Xunit;

namespace PortfolioAnlysisTest.Tests
{
    public class PortfolioAnlysisTest
    {
       
        // CalculateRecoveryRate Tests
        
        [Fact]
        public void CalculateRecoveryRate_NormalValues_ReturnsCorrect()
        {
            decimal collateral = 50000m;
            decimal outstanding = 100000m;

            var rr = CalcHelper.CalculateRecoveryRate(collateral, outstanding);

            Assert.Equal(0.5m, rr);
        }

        [Fact]
        public void CalculateRecoveryRate_ZeroCollateral_ReturnsZero()
        {
            var rr = CalcHelper.CalculateRecoveryRate(0m, 1000m);
            Assert.Equal(0m, rr);
        }

        [Fact]
        public void CalculateRecoveryRate_ZeroOutstanding_ReturnsZero()
        {
            var rr = CalcHelper.CalculateRecoveryRate(100m, 0m);
            Assert.Equal(0m, rr);
        }

        [Fact]
        public void CalculateRecoveryRate_CollateralGreaterThanOutstanding_ReturnsGreaterThanOne()
        {
            var rr = CalcHelper.CalculateRecoveryRate(1200m, 1000m);
            Assert.Equal(1.2m, rr);
        }

        [Fact]
        public void CalculateRecoveryRate_BothZero_ReturnsZero()
        {
            var rr = CalcHelper.CalculateRecoveryRate(0m, 0m);
            Assert.Equal(0m, rr);
        }

        
        // CalculateLGD Tests
      

        [Fact]
        public void CalculateExpectedLoss_NormalValues_ReturnsCorrect()
        {
            decimal pd = 0.1m;
            decimal lgd = 0.05m;
            decimal exposure = 1000m;

            var expectedLoss = CalcHelper.CalculateExpectedLoss(pd, lgd, exposure);

            Assert.Equal(5m, expectedLoss); // 0.1 * 0.05 * 1000 = 5
        }

        [Fact]
        public void CalculateExpectedLoss_ZeroPD_ReturnsZero()
        {
            decimal lgd = 0.5m;
            decimal exposure = 1000m;

            var expectedLoss = CalcHelper.CalculateExpectedLoss(0m, lgd, exposure);

            Assert.Equal(0m, expectedLoss);
        }

        [Fact]
        public void CalculateExpectedLoss_ZeroLGD_ReturnsZero()
        {
            decimal pd = 0.2m;
            decimal exposure = 1000m;

            var expectedLoss = CalcHelper.CalculateExpectedLoss(pd, 0m, exposure);

            Assert.Equal(0m, expectedLoss);
        }

        [Fact]
        public void CalculateExpectedLoss_ZeroExposure_ReturnsZero()
        {
            decimal pd = 0.2m;
            decimal lgd = 0.5m;

            var expectedLoss = CalcHelper.CalculateExpectedLoss(pd, lgd, 0m);

            Assert.Equal(0m, expectedLoss);
        }

        [Fact]
        public void CalculateExpectedLoss_AllOnes_ReturnsCorrect()
        {
            decimal pd = 1m;
            decimal lgd = 1m;
            decimal exposure = 100m;

            var expectedLoss = CalcHelper.CalculateExpectedLoss(pd, lgd, exposure);

            Assert.Equal(100m, expectedLoss);
        }

       
        // Countryratechanged Tests       

        [Fact]
        public void Countryratechanged_NullInput_ReturnsEmpty()
        {
            var result = CalcHelper.Countryratechanged(null);
            Assert.Empty(result);
        }

    }
}