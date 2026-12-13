using System;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;

namespace WavlabFilterWinUI3Lib
{
    public class CoefsData
    {
        public double[] NumCoefs { get; set; }
        public double[] DenCoefs { get; set; }
    }

    [JsonSerializable(typeof(CoefsData))]
    public partial class CoefsDataJsonContext : JsonSerializerContext
    {

    }
}
