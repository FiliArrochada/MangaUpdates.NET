/*
 * MangaUpdates API
 *
 * This API powers our website. Most API functions are public and do not require an account. For user-based functions, you must register an account. Currently, user registration must be done through our main website and is disabled via this API.  Download OpenAPI Specification: [openapi.yaml](openapi.yaml)  Please contact us at the following emails if you have questions:  * lambchopsil@mangaupdates.com * manick@mangaupdates.com  ## Warranties  MangaUpdates makes no warranties about service availability, correctness of the data, or anything else. The service is provided as is, and may change at any time.  ## Acceptable Use Policy  * You will credit MangaUpdates when using data provided by this API. * You will use reasonable spacing between requests so as not to overwhelm the MangaUpdates servers, and employ caching mechanisms when accessing data. * You will NOT use MangaUpdates data or API in a way that will:     * Deceive or defraud users     * Assist or perform an illegal action     * Create spam     * Damage the database  We reserve the right to change this policy at any time.
 *
 */

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Runtime.Serialization;
using System.Text;
using System.Text.Json.Serialization;

namespace MangaUpdates.Model
{
    /// <summary>
    /// SeriesRecommendationsModelV1
    /// </summary>
    [DataContract(Name = "SeriesRecommendationsModelV1")]
    public partial class SeriesRecommendationsModelV1 : IEquatable<SeriesRecommendationsModelV1>, IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="SeriesRecommendationsModelV1" /> class.
        /// </summary>
        /// <param name="seriesName">seriesName.</param>
        /// <param name="seriesId">seriesId.</param>
        /// <param name="weight">weight.</param>
        /// <param name="seriesUrl">seriesUrl.</param>
        /// <param name="seriesImage">seriesImage.</param>
        public SeriesRecommendationsModelV1(string seriesName = default(string), long seriesId = default(long), long weight = default(long), string seriesUrl = default(string), ImageModelV1 seriesImage = default(ImageModelV1))
        {
            this.SeriesName = seriesName;
            this.SeriesId = seriesId;
            this.Weight = weight;
            this.SeriesUrl = seriesUrl;
            this.SeriesImage = seriesImage;
        }

        /// <summary>
        /// Gets or Sets SeriesName
        /// </summary>
        [JsonPropertyName("series_name")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        public string SeriesName { get; set; }

        /// <summary>
        /// Gets or Sets SeriesId
        /// </summary>
        [JsonPropertyName("series_id")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        public long SeriesId { get; set; }

        /// <summary>
        /// Gets or Sets Weight
        /// </summary>
        [JsonPropertyName("weight")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        public long Weight { get; set; }

        /// <summary>
        /// Gets or Sets SeriesUrl
        /// </summary>
        [JsonPropertyName("series_url")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        public string SeriesUrl { get; set; }

        /// <summary>
        /// Gets or Sets SeriesImage
        /// </summary>
        [JsonPropertyName("series_image")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        public ImageModelV1 SeriesImage { get; set; }

        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class SeriesRecommendationsModelV1 {\n");
            sb.Append("  SeriesName: ").Append(SeriesName).Append("\n");
            sb.Append("  SeriesId: ").Append(SeriesId).Append("\n");
            sb.Append("  Weight: ").Append(Weight).Append("\n");
            sb.Append("  SeriesUrl: ").Append(SeriesUrl).Append("\n");
            sb.Append("  SeriesImage: ").Append(SeriesImage).Append("\n");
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
            return this.Equals(input as SeriesRecommendationsModelV1);
        }

        /// <summary>
        /// Returns true if SeriesRecommendationsModelV1 instances are equal
        /// </summary>
        /// <param name="input">Instance of SeriesRecommendationsModelV1 to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(SeriesRecommendationsModelV1 input)
        {
            if (input == null)
            {
                return false;
            }
            return
                (
                    this.SeriesName == input.SeriesName ||
                    (this.SeriesName != null &&
                    this.SeriesName.Equals(input.SeriesName))
                ) &&
                (
                    this.SeriesId == input.SeriesId ||
                    this.SeriesId.Equals(input.SeriesId)
                ) &&
                (
                    this.Weight == input.Weight ||
                    this.Weight.Equals(input.Weight)
                ) &&
                (
                    this.SeriesUrl == input.SeriesUrl ||
                    (this.SeriesUrl != null &&
                    this.SeriesUrl.Equals(input.SeriesUrl))
                ) &&
                (
                    this.SeriesImage == input.SeriesImage ||
                    (this.SeriesImage != null &&
                    this.SeriesImage.Equals(input.SeriesImage))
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
                if (this.SeriesName != null)
                {
                    hashCode = (hashCode * 59) + this.SeriesName.GetHashCode();
                }
                hashCode = (hashCode * 59) + this.SeriesId.GetHashCode();
                hashCode = (hashCode * 59) + this.Weight.GetHashCode();
                if (this.SeriesUrl != null)
                {
                    hashCode = (hashCode * 59) + this.SeriesUrl.GetHashCode();
                }
                if (this.SeriesImage != null)
                {
                    hashCode = (hashCode * 59) + this.SeriesImage.GetHashCode();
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