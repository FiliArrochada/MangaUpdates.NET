/*
 * MangaUpdates API
 *
 * This API powers our website. Most API functions are public and do not require an account. For user-based functions, you must register an account. Currently, user registration must be done through our main website and is disabled via this API.  Download OpenAPI Specification: [openapi.yaml](openapi.yaml)  Please contact us at the following emails if you have questions:  * lambchopsil@mangaupdates.com * manick@mangaupdates.com  ## Warranties  MangaUpdates makes no warranties about service availability, correctness of the data, or anything else. The service is provided as is, and may change at any time.  ## Acceptable Use Policy  * You will credit MangaUpdates when using data provided by this API. * You will use reasonable spacing between requests so as not to overwhelm the MangaUpdates servers, and employ caching mechanisms when accessing data. * You will NOT use MangaUpdates data or API in a way that will:     * Deceive or defraud users     * Assist or perform an illegal action     * Create spam     * Damage the database  We reserve the right to change this policy at any time.
 *
 */


using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Text.Json.Serialization;

namespace MangaUpdates.Model
{
    /// <summary>
    /// StatusDateModelV1
    /// </summary>
    [DataContract(Name = "StatusDateModelV1")]
    public partial class StatusDateModelV1 : IEquatable<StatusDateModelV1>, IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="StatusDateModelV1" /> class.
        /// </summary>
        /// <param name="month">month.</param>
        /// <param name="day">day.</param>
        /// <param name="year">year.</param>
        /// <param name="asString">asString.</param>
        public StatusDateModelV1(long month = default(long), long day = default(long), long year = default(long), string asString = default(string))
        {
            this.Month = month;
            this.Day = day;
            this.Year = year;
            this.AsString = asString;
        }

        /// <summary>
        /// Gets or Sets Month
        /// </summary>
        [JsonPropertyName("month")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        public long Month { get; set; }

        /// <summary>
        /// Gets or Sets Day
        /// </summary>
        [JsonPropertyName("day")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        public long Day { get; set; }

        /// <summary>
        /// Gets or Sets Year
        /// </summary>
        [JsonPropertyName("year")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        public long Year { get; set; }

        /// <summary>
        /// Gets or Sets AsString
        /// </summary>
        [JsonPropertyName("as_string")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        public string AsString { get; set; }

        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class StatusDateModelV1 {\n");
            sb.Append("  Month: ").Append(Month).Append("\n");
            sb.Append("  Day: ").Append(Day).Append("\n");
            sb.Append("  Year: ").Append(Year).Append("\n");
            sb.Append("  AsString: ").Append(AsString).Append("\n");
            sb.Append("}\n");
            return sb.ToString();
        }

        /// <summary>
        /// Returns the JSON string presentation of the object
        /// </summary>
        /// <returns>JSON string presentation of the object</returns>
        public virtual string ToJson()
        {
            return System.Text.Json.JsonSerializer.Serialize(this);
        }

        /// <summary>
        /// Returns true if objects are equal
        /// </summary>
        /// <param name="input">Object to be compared</param>
        /// <returns>Boolean</returns>
        public override bool Equals(object input)
        {
            return this.Equals(input as StatusDateModelV1);
        }

        /// <summary>
        /// Returns true if StatusDateModelV1 instances are equal
        /// </summary>
        /// <param name="input">Instance of StatusDateModelV1 to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(StatusDateModelV1 input)
        {
            if (input == null)
            {
                return false;
            }
            return
                (
                    this.Month == input.Month ||
                    this.Month.Equals(input.Month)
                ) &&
                (
                    this.Day == input.Day ||
                    this.Day.Equals(input.Day)
                ) &&
                (
                    this.Year == input.Year ||
                    this.Year.Equals(input.Year)
                ) &&
                (
                    this.AsString == input.AsString ||
                    (this.AsString != null &&
                    this.AsString.Equals(input.AsString))
                );
        }

        /// <summary>
        /// Gets the hash code
        /// </summary>
        /// <returns>Hash code</returns>
        public override int GetHashCode()
        {
            unchecked // Overflow is fine, just wrap
            {
                int hashCode = 41;
                hashCode = (hashCode * 59) + this.Month.GetHashCode();
                hashCode = (hashCode * 59) + this.Day.GetHashCode();
                hashCode = (hashCode * 59) + this.Year.GetHashCode();
                if (this.AsString != null)
                {
                    hashCode = (hashCode * 59) + this.AsString.GetHashCode();
                }
                return hashCode;
            }
        }

        /// <summary>
        /// To validate all properties of the instance
        /// </summary>
        /// <param name="validationContext">Validation context</param>
        /// <returns>Validation Result</returns>
        IEnumerable<System.ComponentModel.DataAnnotations.ValidationResult> IValidatableObject.Validate(ValidationContext validationContext)
        {
            yield break;
        }
    }
}
