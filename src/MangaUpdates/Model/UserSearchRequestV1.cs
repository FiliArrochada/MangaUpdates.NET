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
    /// UserSearchRequestV1
    /// </summary>
    [DataContract(Name = "UserSearchRequestV1")]
    public partial class UserSearchRequestV1 : IEquatable<UserSearchRequestV1>, IValidatableObject
    {
        /// <summary>
        /// Defines Orderby
        /// </summary>
        [JsonConverter(typeof(MangaUpdates.Client.JsonStringEnumMemberConverter))]
        public enum OrderbyEnum
        {
            /// <summary>
            /// Enum Username for value: username
            /// </summary>
            [EnumMember(Value = "username")]
            Username = 1,

            /// <summary>
            /// Enum TimeAdded for value: time_added
            /// </summary>
            [EnumMember(Value = "time_added")]
            TimeAdded = 2,

            /// <summary>
            /// Enum ForumPosts for value: forum_posts
            /// </summary>
            [EnumMember(Value = "forum_posts")]
            ForumPosts = 3,

            /// <summary>
            /// Enum AddedAuthors for value: added_authors
            /// </summary>
            [EnumMember(Value = "added_authors")]
            AddedAuthors = 4,

            /// <summary>
            /// Enum AddedReleases for value: added_releases
            /// </summary>
            [EnumMember(Value = "added_releases")]
            AddedReleases = 5,

            /// <summary>
            /// Enum AddedGroups for value: added_groups
            /// </summary>
            [EnumMember(Value = "added_groups")]
            AddedGroups = 6,

            /// <summary>
            /// Enum AddedPublishers for value: added_publishers
            /// </summary>
            [EnumMember(Value = "added_publishers")]
            AddedPublishers = 7,

            /// <summary>
            /// Enum AddedSeries for value: added_series
            /// </summary>
            [EnumMember(Value = "added_series")]
            AddedSeries = 8
        }

        /// <summary>
        /// Gets or Sets Orderby
        /// </summary>
        [JsonPropertyName("orderby")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        public OrderbyEnum? Orderby { get; set; }

        /// <summary>
        /// Defines Asc
        /// </summary>
        [JsonConverter(typeof(MangaUpdates.Client.JsonStringEnumMemberConverter))]
        public enum AscEnum
        {
            /// <summary>
            /// Enum Asc for value: asc
            /// </summary>
            [EnumMember(Value = "asc")]
            Asc = 1,

            /// <summary>
            /// Enum Desc for value: desc
            /// </summary>
            [EnumMember(Value = "desc")]
            Desc = 2
        }

        /// <summary>
        /// Gets or Sets Asc
        /// </summary>
        [JsonPropertyName("asc")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        public AscEnum? Asc { get; set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="UserSearchRequestV1" /> class.
        /// </summary>
        /// <param name="search">search.</param>
        /// <param name="page">page.</param>
        /// <param name="perpage">perpage.</param>
        /// <param name="letter">letter.</param>
        /// <param name="orderby">orderby.</param>
        /// <param name="asc">asc.</param>
        /// <param name="role">role.</param>
        public UserSearchRequestV1(string search = default(string), long page = default(long), long perpage = default(long), string letter = default(string), OrderbyEnum? orderby = default(OrderbyEnum?), AscEnum? asc = default(AscEnum?), string role = default(string))
        {
            this.Search = search;
            this.Page = page;
            this.Perpage = perpage;
            this.Letter = letter;
            this.Orderby = orderby;
            this.Asc = asc;
            this.Role = role;
        }

        /// <summary>
        /// Gets or Sets Search
        /// </summary>
        [JsonPropertyName("search")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        public string Search { get; set; }

        /// <summary>
        /// Gets or Sets Page
        /// </summary>
        [JsonPropertyName("page")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        public long Page { get; set; }

        /// <summary>
        /// Gets or Sets Perpage
        /// </summary>
        [JsonPropertyName("perpage")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        public long Perpage { get; set; }

        /// <summary>
        /// Gets or Sets Letter
        /// </summary>
        [JsonPropertyName("letter")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        public string Letter { get; set; }

        /// <summary>
        /// Gets or Sets Role
        /// </summary>
        [JsonPropertyName("role")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        public string Role { get; set; }

        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class UserSearchRequestV1 {\n");
            sb.Append("  Search: ").Append(Search).Append("\n");
            sb.Append("  Page: ").Append(Page).Append("\n");
            sb.Append("  Perpage: ").Append(Perpage).Append("\n");
            sb.Append("  Letter: ").Append(Letter).Append("\n");
            sb.Append("  Orderby: ").Append(Orderby).Append("\n");
            sb.Append("  Asc: ").Append(Asc).Append("\n");
            sb.Append("  Role: ").Append(Role).Append("\n");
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
            return this.Equals(input as UserSearchRequestV1);
        }

        /// <summary>
        /// Returns true if UserSearchRequestV1 instances are equal
        /// </summary>
        /// <param name="input">Instance of UserSearchRequestV1 to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(UserSearchRequestV1 input)
        {
            if (input == null)
            {
                return false;
            }
            return
                (
                    this.Search == input.Search ||
                    (this.Search != null &&
                    this.Search.Equals(input.Search))
                ) &&
                (
                    this.Page == input.Page ||
                    this.Page.Equals(input.Page)
                ) &&
                (
                    this.Perpage == input.Perpage ||
                    this.Perpage.Equals(input.Perpage)
                ) &&
                (
                    this.Letter == input.Letter ||
                    (this.Letter != null &&
                    this.Letter.Equals(input.Letter))
                ) &&
                (
                    this.Orderby == input.Orderby ||
                    this.Orderby.Equals(input.Orderby)
                ) &&
                (
                    this.Asc == input.Asc ||
                    this.Asc.Equals(input.Asc)
                ) &&
                (
                    this.Role == input.Role ||
                    (this.Role != null &&
                    this.Role.Equals(input.Role))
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
                if (this.Search != null)
                {
                    hashCode = (hashCode * 59) + this.Search.GetHashCode();
                }
                hashCode = (hashCode * 59) + this.Page.GetHashCode();
                hashCode = (hashCode * 59) + this.Perpage.GetHashCode();
                if (this.Letter != null)
                {
                    hashCode = (hashCode * 59) + this.Letter.GetHashCode();
                }
                hashCode = (hashCode * 59) + this.Orderby.GetHashCode();
                hashCode = (hashCode * 59) + this.Asc.GetHashCode();
                if (this.Role != null)
                {
                    hashCode = (hashCode * 59) + this.Role.GetHashCode();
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