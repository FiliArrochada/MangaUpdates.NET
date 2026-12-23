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
    /// ForumPostModelSearchV1Topic
    /// </summary>
    [DataContract(Name = "ForumPostModelSearchV1Topic")]
    public partial class ForumPostModelSearchV1Topic : IEquatable<ForumPostModelSearchV1Topic>, IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ForumPostModelSearchV1Topic" /> class.
        /// </summary>
        /// <param name="forumId">forumId.</param>
        /// <param name="topicId">topicId.</param>
        /// <param name="topic">topic.</param>
        /// <param name="topicUrl">topicUrl.</param>
        public ForumPostModelSearchV1Topic(long forumId = default(long), long topicId = default(long), string topic = default(string), string topicUrl = default(string))
        {
            this.ForumId = forumId;
            this.TopicId = topicId;
            this.Topic = topic;
            this.TopicUrl = topicUrl;
        }

        /// <summary>
        /// Gets or Sets ForumId
        /// </summary>
        [JsonPropertyName("forum_id")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        public long ForumId { get; set; }

        /// <summary>
        /// Gets or Sets TopicId
        /// </summary>
        [JsonPropertyName("topic_id")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        public long TopicId { get; set; }

        /// <summary>
        /// Gets or Sets Topic
        /// </summary>
        [JsonPropertyName("topic")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        public string Topic { get; set; }

        /// <summary>
        /// Gets or Sets TopicUrl
        /// </summary>
        [JsonPropertyName("topic_url")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        public string TopicUrl { get; set; }

        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class ForumPostModelSearchV1Topic {\n");
            sb.Append("  ForumId: ").Append(ForumId).Append("\n");
            sb.Append("  TopicId: ").Append(TopicId).Append("\n");
            sb.Append("  Topic: ").Append(Topic).Append("\n");
            sb.Append("  TopicUrl: ").Append(TopicUrl).Append("\n");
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
            return this.Equals(input as ForumPostModelSearchV1Topic);
        }

        /// <summary>
        /// Returns true if ForumPostModelSearchV1Topic instances are equal
        /// </summary>
        /// <param name="input">Instance of ForumPostModelSearchV1Topic to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(ForumPostModelSearchV1Topic input)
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
                    this.TopicId == input.TopicId ||
                    this.TopicId.Equals(input.TopicId)
                ) &&
                (
                    this.Topic == input.Topic ||
                    (this.Topic != null &&
                    this.Topic.Equals(input.Topic))
                ) &&
                (
                    this.TopicUrl == input.TopicUrl ||
                    (this.TopicUrl != null &&
                    this.TopicUrl.Equals(input.TopicUrl))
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
                hashCode = (hashCode * 59) + this.TopicId.GetHashCode();
                if (this.Topic != null)
                {
                    hashCode = (hashCode * 59) + this.Topic.GetHashCode();
                }
                if (this.TopicUrl != null)
                {
                    hashCode = (hashCode * 59) + this.TopicUrl.GetHashCode();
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