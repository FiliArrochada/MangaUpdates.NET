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
    /// AboutusUserModelV1
    /// </summary>
    [DataContract(Name = "AboutusUserModelV1")]
    public partial class AboutusUserModelV1 : IEquatable<AboutusUserModelV1>, IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="AboutusUserModelV1" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected AboutusUserModelV1()
        { }

        /// <summary>
        /// Initializes a new instance of the <see cref="AboutusUserModelV1" /> class.
        /// </summary>
        /// <param name="entryId">entryId (required).</param>
        /// <param name="position">position.</param>
        /// <param name="username">username.</param>
        /// <param name="userId">userId.</param>
        /// <param name="url">url.</param>
        public AboutusUserModelV1(long entryId = default(long), long position = default(long), string username = default(string), long userId = default(long), string url = default(string))
        {
            this.EntryId = entryId;
            this.Position = position;
            this.Username = username;
            this.UserId = userId;
            this.Url = url;
        }

        /// <summary>
        /// Gets or Sets EntryId
        /// </summary>
        [JsonPropertyName("entry_id")]
        public long EntryId { get; set; }

        /// <summary>
        /// Gets or Sets Position
        /// </summary>
        [JsonPropertyName("position")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        public long Position { get; set; }

        /// <summary>
        /// Gets or Sets Username
        /// </summary>
        [JsonPropertyName("username")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        public string Username { get; set; }

        /// <summary>
        /// Gets or Sets UserId
        /// </summary>
        [JsonPropertyName("user_id")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        public long UserId { get; set; }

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
            sb.Append("class AboutusUserModelV1 {\n");
            sb.Append("  EntryId: ").Append(EntryId).Append("\n");
            sb.Append("  Position: ").Append(Position).Append("\n");
            sb.Append("  Username: ").Append(Username).Append("\n");
            sb.Append("  UserId: ").Append(UserId).Append("\n");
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
            return this.Equals(input as AboutusUserModelV1);
        }

        /// <summary>
        /// Returns true if AboutusUserModelV1 instances are equal
        /// </summary>
        /// <param name="input">Instance of AboutusUserModelV1 to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(AboutusUserModelV1 input)
        {
            if (input == null)
            {
                return false;
            }
            return
                (
                    this.EntryId == input.EntryId ||
                    this.EntryId.Equals(input.EntryId)
                ) &&
                (
                    this.Position == input.Position ||
                    this.Position.Equals(input.Position)
                ) &&
                (
                    this.Username == input.Username ||
                    (this.Username != null &&
                    this.Username.Equals(input.Username))
                ) &&
                (
                    this.UserId == input.UserId ||
                    this.UserId.Equals(input.UserId)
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
                hashCode = (hashCode * 59) + this.EntryId.GetHashCode();
                hashCode = (hashCode * 59) + this.Position.GetHashCode();
                if (this.Username != null)
                {
                    hashCode = (hashCode * 59) + this.Username.GetHashCode();
                }
                hashCode = (hashCode * 59) + this.UserId.GetHashCode();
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