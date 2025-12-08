using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using System.Text.Json.Serialization; // Quan trọng: Thêm dòng này
using System.Globalization;

namespace StudentManagementAPI.Models

{
    public class Student
    {
        public int Id { get; set; }
        public string FullName { get; set; }

        // --- ĐOẠN CODE QUAN TRỌNG ĐỂ CHỈNH NGÀY ---
        [JsonConverter(typeof(DateFormatConverter))]
        public DateTime DateOfBirth { get; set; }
        // ------------------------------------------

        public string Major { get; set; }
        public double GPA { get; set; }
    }

    // Class phụ trợ để format ngày thành dd/MM/yyyy
    public class DateFormatConverter : JsonConverter<DateTime>
    {
        private const string Format = "dd/MM/yyyy";

        public override DateTime Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            return DateTime.ParseExact(reader.GetString(), Format, CultureInfo.InvariantCulture);
        }

        public override void Write(Utf8JsonWriter writer, DateTime value, JsonSerializerOptions options)
        {
            writer.WriteStringValue(value.ToString(Format));
        }
    }
}
