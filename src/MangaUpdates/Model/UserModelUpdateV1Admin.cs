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
    /// UserModelUpdateV1Admin
    /// </summary>
    [DataContract(Name = "UserModelUpdateV1Admin")]
    public partial class UserModelUpdateV1Admin : IEquatable<UserModelUpdateV1Admin>, IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="UserModelUpdateV1Admin" /> class.
        /// </summary>
        /// <param name="isAdmin">isAdmin.</param>
        /// <param name="permissions">permissions.</param>
        /// <param name="approved">approved.</param>
        /// <param name="emailApproved">emailApproved.</param>
        /// <param name="forumAdmin">forumAdmin.</param>
        /// <param name="banned">banned.</param>
        /// <param name="upgrade">upgrade.</param>
        public UserModelUpdateV1Admin(bool isAdmin = default(bool), UserModelUpdateV1AdminPermissions permissions = default(UserModelUpdateV1AdminPermissions), bool approved = default(bool), bool emailApproved = default(bool), bool forumAdmin = default(bool), bool banned = default(bool), UserModelUpdateV1AdminUpgrade upgrade = default(UserModelUpdateV1AdminUpgrade))
        {
            this.IsAdmin = isAdmin;
            this.Permissions = permissions;
            this.Approved = approved;
            this.EmailApproved = emailApproved;
            this.ForumAdmin = forumAdmin;
            this.Banned = banned;
            this.Upgrade = upgrade;
        }

        /// <summary>
        /// Gets or Sets IsAdmin
        /// </summary>
        [JsonPropertyName("is_admin")]
        public bool IsAdmin { get; set; }

        /// <summary>
        /// Gets or Sets Permissions
        /// </summary>
        [JsonPropertyName("permissions")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        public UserModelUpdateV1AdminPermissions Permissions { get; set; }

        /// <summary>
        /// Gets or Sets Approved
        /// </summary>
        [JsonPropertyName("approved")]
        public bool Approved { get; set; }

        /// <summary>
        /// Gets or Sets EmailApproved
        /// </summary>
        [JsonPropertyName("email_approved")]
        public bool EmailApproved { get; set; }

        /// <summary>
        /// Gets or Sets ForumAdmin
        /// </summary>
        [JsonPropertyName("forum_admin")]
        public bool ForumAdmin { get; set; }

        /// <summary>
        /// Gets or Sets Banned
        /// </summary>
        [JsonPropertyName("banned")]
        public bool Banned { get; set; }

        /// <summary>
        /// Gets or Sets Upgrade
        /// </summary>
        [JsonPropertyName("upgrade")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        public UserModelUpdateV1AdminUpgrade Upgrade { get; set; }

        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class UserModelUpdateV1Admin {\n");
            sb.Append("  IsAdmin: ").Append(IsAdmin).Append("\n");
            sb.Append("  Permissions: ").Append(Permissions).Append("\n");
            sb.Append("  Approved: ").Append(Approved).Append("\n");
            sb.Append("  EmailApproved: ").Append(EmailApproved).Append("\n");
            sb.Append("  ForumAdmin: ").Append(ForumAdmin).Append("\n");
            sb.Append("  Banned: ").Append(Banned).Append("\n");
            sb.Append("  Upgrade: ").Append(Upgrade).Append("\n");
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
            return this.Equals(input as UserModelUpdateV1Admin);
        }

        /// <summary>
        /// Returns true if UserModelUpdateV1Admin instances are equal
        /// </summary>
        /// <param name="input">Instance of UserModelUpdateV1Admin to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(UserModelUpdateV1Admin input)
        {
            if (input == null)
            {
                return false;
            }
            return
                (
                    this.IsAdmin == input.IsAdmin ||
                    this.IsAdmin.Equals(input.IsAdmin)
                ) &&
                (
                    this.Permissions == input.Permissions ||
                    (this.Permissions != null &&
                    this.Permissions.Equals(input.Permissions))
                ) &&
                (
                    this.Approved == input.Approved ||
                    this.Approved.Equals(input.Approved)
                ) &&
                (
                    this.EmailApproved == input.EmailApproved ||
                    this.EmailApproved.Equals(input.EmailApproved)
                ) &&
                (
                    this.ForumAdmin == input.ForumAdmin ||
                    this.ForumAdmin.Equals(input.ForumAdmin)
                ) &&
                (
                    this.Banned == input.Banned ||
                    this.Banned.Equals(input.Banned)
                ) &&
                (
                    this.Upgrade == input.Upgrade ||
                    (this.Upgrade != null &&
                    this.Upgrade.Equals(input.Upgrade))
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
                hashCode = (hashCode * 59) + this.IsAdmin.GetHashCode();
                if (this.Permissions != null)
                {
                    hashCode = (hashCode * 59) + this.Permissions.GetHashCode();
                }
                hashCode = (hashCode * 59) + this.Approved.GetHashCode();
                hashCode = (hashCode * 59) + this.EmailApproved.GetHashCode();
                hashCode = (hashCode * 59) + this.ForumAdmin.GetHashCode();
                hashCode = (hashCode * 59) + this.Banned.GetHashCode();
                if (this.Upgrade != null)
                {
                    hashCode = (hashCode * 59) + this.Upgrade.GetHashCode();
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