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
    /// ListsPublicSearchResponseV1Results
    /// </summary>
    [DataContract(Name = "ListsPublicSearchResponseV1Results")]
    public partial class ListsPublicSearchResponseV1Results : IEquatable<ListsPublicSearchResponseV1Results>, IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ListsPublicSearchResponseV1Results" /> class.
        /// </summary>
        /// <param name="seriesId">seriesId.</param>
        /// <param name="seriesTitle">seriesTitle.</param>
        /// <param name="volume">volume.</param>
        /// <param name="chapter">chapter.</param>
        /// <param name="metadata">metadata.</param>
        /// <param name="seriesUrl">seriesUrl.</param>
        public ListsPublicSearchResponseV1Results(long seriesId = default(long), string seriesTitle = default(string), long volume = default(long), long chapter = default(long), ListsPublicSearchResponseV1ResultsMetadata metadata = default(ListsPublicSearchResponseV1ResultsMetadata), string seriesUrl = default(string))
        {
            this.SeriesId = seriesId;
            this.SeriesTitle = seriesTitle;
            this.Volume = volume;
            this.Chapter = chapter;
            this.Metadata = metadata;
            this.SeriesUrl = seriesUrl;
        }

        /// <summary>
        /// Gets or Sets SeriesId
        /// </summary>
        [JsonPropertyName("series_id")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        public long SeriesId { get; set; }

        /// <summary>
        /// Gets or Sets SeriesTitle
        /// </summary>
        [JsonPropertyName("series_title")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        public string SeriesTitle { get; set; }

        /// <summary>
        /// Gets or Sets Volume
        /// </summary>
        [JsonPropertyName("volume")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        public long Volume { get; set; }

        /// <summary>
        /// Gets or Sets Chapter
        /// </summary>
        [JsonPropertyName("chapter")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        public long Chapter { get; set; }

        /// <summary>
        /// Gets or Sets Metadata
        /// </summary>
        [JsonPropertyName("metadata")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        public ListsPublicSearchResponseV1ResultsMetadata Metadata { get; set; }

        /// <summary>
        /// Gets or Sets SeriesUrl
        /// </summary>
        [JsonPropertyName("series_url")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        public string SeriesUrl { get; set; }

        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class ListsPublicSearchResponseV1Results {\n");
            sb.Append("  SeriesId: ").Append(SeriesId).Append("\n");
            sb.Append("  SeriesTitle: ").Append(SeriesTitle).Append("\n");
            sb.Append("  Volume: ").Append(Volume).Append("\n");
            sb.Append("  Chapter: ").Append(Chapter).Append("\n");
            sb.Append("  Metadata: ").Append(Metadata).Append("\n");
            sb.Append("  SeriesUrl: ").Append(SeriesUrl).Append("\n");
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
            return this.Equals(input as ListsPublicSearchResponseV1Results);
        }

        /// <summary>
        /// Returns true if ListsPublicSearchResponseV1Results instances are equal
        /// </summary>
        /// <param name="input">Instance of ListsPublicSearchResponseV1Results to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(ListsPublicSearchResponseV1Results input)
        {
            if (input == null)
            {
                return false;
            }
            return
                (
                    this.SeriesId == input.SeriesId ||
                    this.SeriesId.Equals(input.SeriesId)
                ) &&
                (
                    this.SeriesTitle == input.SeriesTitle ||
                    (this.SeriesTitle != null &&
                    this.SeriesTitle.Equals(input.SeriesTitle))
                ) &&
                (
                    this.Volume == input.Volume ||
                    this.Volume.Equals(input.Volume)
                ) &&
                (
                    this.Chapter == input.Chapter ||
                    this.Chapter.Equals(input.Chapter)
                ) &&
                (
                    this.Metadata == input.Metadata ||
                    (this.Metadata != null &&
                    this.Metadata.Equals(input.Metadata))
                ) &&
                (
                    this.SeriesUrl == input.SeriesUrl ||
                    (this.SeriesUrl != null &&
                    this.SeriesUrl.Equals(input.SeriesUrl))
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
                hashCode = (hashCode * 59) + this.SeriesId.GetHashCode();
                if (this.SeriesTitle != null)
                {
                    hashCode = (hashCode * 59) + this.SeriesTitle.GetHashCode();
                }
                hashCode = (hashCode * 59) + this.Volume.GetHashCode();
                hashCode = (hashCode * 59) + this.Chapter.GetHashCode();
                if (this.Metadata != null)
                {
                    hashCode = (hashCode * 59) + this.Metadata.GetHashCode();
                }
                if (this.SeriesUrl != null)
                {
                    hashCode = (hashCode * 59) + this.SeriesUrl.GetHashCode();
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