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
    /// SeriesModelV1RelatedSeries
    /// </summary>
    [DataContract(Name = "SeriesModelV1RelatedSeries")]
    public partial class SeriesModelV1RelatedSeries : IEquatable<SeriesModelV1RelatedSeries>, IValidatableObject
    {
        /// <summary>
        /// Defines RelationType
        /// </summary>
        [JsonConverter(typeof(MangaUpdates.Client.JsonStringEnumMemberConverter))]
        public enum RelationTypeEnum
        {
            /// <summary>
            /// Enum Prequel for value: Prequel
            /// </summary>
            [EnumMember(Value = "Prequel")]
            Prequel = 1,

            /// <summary>
            /// Enum Sequel for value: Sequel
            /// </summary>
            [EnumMember(Value = "Sequel")]
            Sequel = 2,

            /// <summary>
            /// Enum SideStory for value: Side Story
            /// </summary>
            [EnumMember(Value = "Side Story")]
            SideStory = 3,

            /// <summary>
            /// Enum SpinOff for value: Spin-Off
            /// </summary>
            [EnumMember(Value = "Spin-Off")]
            SpinOff = 4,

            /// <summary>
            /// Enum AdaptedFrom for value: Adapted From
            /// </summary>
            [EnumMember(Value = "Adapted From")]
            AdaptedFrom = 5,

            /// <summary>
            /// Enum AlternateStory for value: Alternate Story
            /// </summary>
            [EnumMember(Value = "Alternate Story")]
            AlternateStory = 6,

            /// <summary>
            /// Enum MainStory for value: Main Story
            /// </summary>
            [EnumMember(Value = "Main Story")]
            MainStory = 7,

            /// <summary>
            /// Enum AlternateVersion for value: Alternate Version
            /// </summary>
            [EnumMember(Value = "Alternate Version")]
            AlternateVersion = 8,

            /// <summary>
            /// Enum FullAnthology for value: Full Anthology
            /// </summary>
            [EnumMember(Value = "Full Anthology")]
            FullAnthology = 9,

            /// <summary>
            /// Enum PartOfAnthology for value: Part of Anthology
            /// </summary>
            [EnumMember(Value = "Part of Anthology")]
            PartOfAnthology = 10,

            /// <summary>
            /// Enum Other for value: Other
            /// </summary>
            [EnumMember(Value = "Other")]
            Other = 11
        }

        /// <summary>
        /// Gets or Sets RelationType
        /// </summary>
        [JsonPropertyName("relation_type")]
        public RelationTypeEnum RelationType { get; set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="SeriesModelV1RelatedSeries" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected SeriesModelV1RelatedSeries()
        { }

        /// <summary>
        /// Initializes a new instance of the <see cref="SeriesModelV1RelatedSeries" /> class.
        /// </summary>
        /// <param name="relationId">relationId.</param>
        /// <param name="relationType">relationType (required).</param>
        /// <param name="relatedSeriesId">relatedSeriesId (required).</param>
        /// <param name="relatedSeriesName">relatedSeriesName.</param>
        /// <param name="triggeredByRelationId">triggeredByRelationId.</param>
        /// <param name="relatedSeriesUrl">relatedSeriesUrl.</param>
        public SeriesModelV1RelatedSeries(long relationId = default(long), RelationTypeEnum relationType = default(RelationTypeEnum), long relatedSeriesId = default(long), string relatedSeriesName = default(string), long triggeredByRelationId = default(long), string relatedSeriesUrl = default(string))
        {
            this.RelationType = relationType;
            this.RelatedSeriesId = relatedSeriesId;
            this.RelationId = relationId;
            this.RelatedSeriesName = relatedSeriesName;
            this.TriggeredByRelationId = triggeredByRelationId;
            this.RelatedSeriesUrl = relatedSeriesUrl;
        }

        /// <summary>
        /// Gets or Sets RelationId
        /// </summary>
        [JsonPropertyName("relation_id")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        public long RelationId { get; set; }

        /// <summary>
        /// Gets or Sets RelatedSeriesId
        /// </summary>
        [JsonPropertyName("related_series_id")]
        public long RelatedSeriesId { get; set; }

        /// <summary>
        /// Gets or Sets RelatedSeriesName
        /// </summary>
        [JsonPropertyName("related_series_name")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        public string RelatedSeriesName { get; set; }

        /// <summary>
        /// Gets or Sets TriggeredByRelationId
        /// </summary>
        [JsonPropertyName("triggered_by_relation_id")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        public long TriggeredByRelationId { get; set; }

        /// <summary>
        /// Gets or Sets RelatedSeriesUrl
        /// </summary>
        [JsonPropertyName("related_series_url")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        public string RelatedSeriesUrl { get; set; }

        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class SeriesModelV1RelatedSeries {\n");
            sb.Append("  RelationId: ").Append(RelationId).Append("\n");
            sb.Append("  RelationType: ").Append(RelationType).Append("\n");
            sb.Append("  RelatedSeriesId: ").Append(RelatedSeriesId).Append("\n");
            sb.Append("  RelatedSeriesName: ").Append(RelatedSeriesName).Append("\n");
            sb.Append("  TriggeredByRelationId: ").Append(TriggeredByRelationId).Append("\n");
            sb.Append("  RelatedSeriesUrl: ").Append(RelatedSeriesUrl).Append("\n");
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
            return this.Equals(input as SeriesModelV1RelatedSeries);
        }

        /// <summary>
        /// Returns true if SeriesModelV1RelatedSeries instances are equal
        /// </summary>
        /// <param name="input">Instance of SeriesModelV1RelatedSeries to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(SeriesModelV1RelatedSeries input)
        {
            if (input == null)
            {
                return false;
            }
            return
                (
                    this.RelationId == input.RelationId ||
                    this.RelationId.Equals(input.RelationId)
                ) &&
                (
                    this.RelationType == input.RelationType ||
                    this.RelationType.Equals(input.RelationType)
                ) &&
                (
                    this.RelatedSeriesId == input.RelatedSeriesId ||
                    this.RelatedSeriesId.Equals(input.RelatedSeriesId)
                ) &&
                (
                    this.RelatedSeriesName == input.RelatedSeriesName ||
                    (this.RelatedSeriesName != null &&
                    this.RelatedSeriesName.Equals(input.RelatedSeriesName))
                ) &&
                (
                    this.TriggeredByRelationId == input.TriggeredByRelationId ||
                    this.TriggeredByRelationId.Equals(input.TriggeredByRelationId)
                ) &&
                (
                    this.RelatedSeriesUrl == input.RelatedSeriesUrl ||
                    (this.RelatedSeriesUrl != null &&
                    this.RelatedSeriesUrl.Equals(input.RelatedSeriesUrl))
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
                hashCode = (hashCode * 59) + this.RelationId.GetHashCode();
                hashCode = (hashCode * 59) + this.RelationType.GetHashCode();
                hashCode = (hashCode * 59) + this.RelatedSeriesId.GetHashCode();
                if (this.RelatedSeriesName != null)
                {
                    hashCode = (hashCode * 59) + this.RelatedSeriesName.GetHashCode();
                }
                hashCode = (hashCode * 59) + this.TriggeredByRelationId.GetHashCode();
                if (this.RelatedSeriesUrl != null)
                {
                    hashCode = (hashCode * 59) + this.RelatedSeriesUrl.GetHashCode();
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