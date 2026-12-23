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
    /// ForumSearchResponseV1PostResultsMetadataForumInfo
    /// </summary>
    [DataContract(Name = "ForumSearchResponseV1PostResultsMetadataForumInfo")]
    public partial class ForumSearchResponseV1PostResultsMetadataForumInfo : IEquatable<ForumSearchResponseV1PostResultsMetadataForumInfo>, IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ForumSearchResponseV1PostResultsMetadataForumInfo" /> class.
        /// </summary>
        /// <param name="forumId">forumId.</param>
        /// <param name="forumName">forumName.</param>
        /// <param name="url">url.</param>
        public ForumSearchResponseV1PostResultsMetadataForumInfo(long forumId = default(long), string forumName = default(string), string url = default(string))
        {
            this.ForumId = forumId;
            this.ForumName = forumName;
            this.Url = url;
        }

        /// <summary>
        /// Gets or Sets ForumId
        /// </summary>
        [JsonPropertyName("forum_id")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        public long ForumId { get; set; }

        /// <summary>
        /// Gets or Sets ForumName
        /// </summary>
        [JsonPropertyName("forum_name")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        public string ForumName { get; set; }

        /// <summary>
        /// Gets or Sets Url
        /// </summary>
        [JsonPropertyName("url")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        public string Url { get; set; }

        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class ForumSearchResponseV1PostResultsMetadataForumInfo {\n");
            sb.Append("  ForumId: ").Append(ForumId).Append("\n");
            sb.Append("  ForumName: ").Append(ForumName).Append("\n");
            sb.Append("  Url: ").Append(Url).Append("\n");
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
            return this.Equals(input as ForumSearchResponseV1PostResultsMetadataForumInfo);
        }

        /// <summary>
        /// Returns true if ForumSearchResponseV1PostResultsMetadataForumInfo instances are equal
        /// </summary>
        /// <param name="input">Instance of ForumSearchResponseV1PostResultsMetadataForumInfo to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(ForumSearchResponseV1PostResultsMetadataForumInfo input)
        {
            if (input == null)
            {
                return false;
            }
            return
                (
                    this.ForumId == input.ForumId ||
                    this.ForumId.Equals(input.ForumId)
                ) &&
                (
                    this.ForumName == input.ForumName ||
                    (this.ForumName != null &&
                    this.ForumName.Equals(input.ForumName))
                ) &&
                (
                    this.Url == input.Url ||
                    (this.Url != null &&
                    this.Url.Equals(input.Url))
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
                hashCode = (hashCode * 59) + this.ForumId.GetHashCode();
                if (this.ForumName != null)
                {
                    hashCode = (hashCode * 59) + this.ForumName.GetHashCode();
                }
                if (this.Url != null)
                {
                    hashCode = (hashCode * 59) + this.Url.GetHashCode();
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