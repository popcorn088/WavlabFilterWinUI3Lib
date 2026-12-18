using System.Numerics;
using WavlabFilterWinUI3Lib;

namespace WavlabFilterWinUI3LibTest
{
    public class CharacteristicsTest
    {
        [Fact]
        public void FrequencyResponse()
        {
            var numCoefs = new double[] { 0.0, 1.0 };
            var denCoefs = new double[] { 1.0 };
            var complex = Characteristics.FrequencyResponse(numCoefs, denCoefs, 0.0);
            Assert.Equal(new Complex(0.5, 0.0), complex);

            complex = Characteristics.FrequencyResponse(numCoefs, denCoefs, 0.5);
            Assert.Equal(-0.5, complex.Real);
            Assert.Equal(0.0, complex.Imaginary, 1E-7);
        }

        [Fact]
        public void Type1FrequencyResponse()
        {
            var numCoefs = new double[] { 1.0, 1.0 };
            var response = Characteristics.Type1FrequencyResponse(numCoefs, 0.0);
            Assert.Equal(3.0, response);

            response = Characteristics.Type1FrequencyResponse(numCoefs, 0.5);
            Assert.Equal(-1.0, response);
        }

        [Fact]
        public void Type2FrequencyResponse()
        {
            var numCoefs = new double[] { 1.0, 1.0 };
            var response = Characteristics.Type2FrequencyResponse(numCoefs, 0.0);
            Assert.Equal(4.0, response);

            response = Characteristics.Type2FrequencyResponse(numCoefs, 0.5);
            Assert.Equal(0.0, response, 1E-15);
        }

        [Fact]
        public void Type3FrequencyResponse()
        {
            var numCoefs = new double[] { 1.0, 1.0 };
            var response = Characteristics.Type3FrequencyResponse(numCoefs, 0.0);
            Assert.Equal(1.0, response);

            response = Characteristics.Type3FrequencyResponse(numCoefs, 0.5);
            Assert.Equal(1.0, response, 1E-15);
        }

        [Fact]
        public void Type4FrequencyResponse()
        {
            var numCoefs = new double[] { 1.0, 1.0 };
            var response = Characteristics.Type4FrequencyResponse(numCoefs, 0.0);
            Assert.Equal(0.0, response);

            response = Characteristics.Type4FrequencyResponse(numCoefs, 0.5);
            Assert.Equal(0.0, response);
        }
    }
}
