using Newtonsoft.Json;
using System.Drawing;

namespace LabelPrinterApp.Services
{
    public class ColorJsonConverter : JsonConverter<Color>
    {
        public override Color ReadJson(JsonReader reader, Type objectType, Color existingValue, bool hasExistingValue, JsonSerializer serializer)
        {
            if (reader.TokenType == JsonToken.String)
            {
                var colorString = reader.Value?.ToString();
                if (!string.IsNullOrEmpty(colorString))
                {
                    try
                    {
                        if (colorString.StartsWith("#"))
                        {
                            return ColorTranslator.FromHtml(colorString);
                        }

                        if (colorString.StartsWith("Color ["))
                        {
                            var parts = colorString
                                .Replace("Color [", "")
                                .Replace("]", "")
                                .Split(',');

                            byte a = 255, r = 0, g = 0, b = 0;
                            foreach (var part in parts)
                            {
                                var keyValue = part.Trim().Split('=');
                                if (keyValue.Length != 2)
                                    continue;

                                var key = keyValue[0].Trim();
                                if (!byte.TryParse(keyValue[1].Trim(), out var byteValue))
                                    continue;

                                switch (key)
                                {
                                    case "A": a = byteValue; break;
                                    case "R": r = byteValue; break;
                                    case "G": g = byteValue; break;
                                    case "B": b = byteValue; break;
                                }
                            }

                            return Color.FromArgb(a, r, g, b);
                        }

                        return Color.FromName(colorString);
                    }
                    catch
                    {
                        return Color.Black;
                    }
                }
            }

            return Color.Black;
        }

        public override void WriteJson(JsonWriter writer, Color value, JsonSerializer serializer)
        {
            writer.WriteValue($"#{value.A:X2}{value.R:X2}{value.G:X2}{value.B:X2}");
        }
    }
}