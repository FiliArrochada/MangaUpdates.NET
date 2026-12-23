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
    /// SeriesModelUpdateV1
    /// </summary>
    [DataContract(Name = "SeriesModelUpdateV1")]
    public partial class SeriesModelUpdateV1 : IEquatable<SeriesModelUpdateV1>, IValidatableObject
    {
        /// <summary>
        /// Defines Type
        /// </summary>
        [JsonConverter(typeof(MangaUpdates.Client.JsonStringEnumMemberConverter))]
        public enum TypeEnum
        {
            /// <summary>
            /// Enum Artbook for value: Artbook
            /// </summary>
            [EnumMember(Value = "Artbook")]
            Artbook = 1,

            /// <summary>
            /// Enum Doujinshi for value: Doujinshi
            /// </summary>
            [EnumMember(Value = "Doujinshi")]
            Doujinshi = 2,

            /// <summary>
            /// Enum DramaCD for value: Drama CD
            /// </summary>
            [EnumMember(Value = "Drama CD")]
            DramaCD = 3,

            /// <summary>
            /// Enum Filipino for value: Filipino
            /// </summary>
            [EnumMember(Value = "Filipino")]
            Filipino = 4,

            /// <summary>
            /// Enum Indonesian for value: Indonesian
            /// </summary>
            [EnumMember(Value = "Indonesian")]
            Indonesian = 5,

            /// <summary>
            /// Enum Manga for value: Manga
            /// </summary>
            [EnumMember(Value = "Manga")]
            Manga = 6,

            /// <summary>
            /// Enum Manhwa for value: Manhwa
            /// </summary>
            [EnumMember(Value = "Manhwa")]
            Manhwa = 7,

            /// <summary>
            /// Enum Manhua for value: Manhua
            /// </summary>
            [EnumMember(Value = "Manhua")]
            Manhua = 8,

            /// <summary>
            /// Enum Novel for value: Novel
            /// </summary>
            [EnumMember(Value = "Novel")]
            Novel = 9,

            /// <summary>
            /// Enum OEL for value: OEL
            /// </summary>
            [EnumMember(Value = "OEL")]
            OEL = 10,

            /// <summary>
            /// Enum Thai for value: Thai
            /// </summary>
            [EnumMember(Value = "Thai")]
            Thai = 11,

            /// <summary>
            /// Enum Vietnamese for value: Vietnamese
            /// </summary>
            [EnumMember(Value = "Vietnamese")]
            Vietnamese = 12,

            /// <summary>
            /// Enum Malaysian for value: Malaysian
            /// </summary>
            [EnumMember(Value = "Malaysian")]
            Malaysian = 13,

            /// <summary>
            /// Enum Nordic for value: Nordic
            /// </summary>
            [EnumMember(Value = "Nordic")]
            Nordic = 14,

            /// <summary>
            /// Enum French for value: French
            /// </summary>
            [EnumMember(Value = "French")]
            French = 15,

            /// <summary>
            /// Enum Spanish for value: Spanish
            /// </summary>
            [EnumMember(Value = "Spanish")]
            Spanish = 16,

            /// <summary>
            /// Enum German for value: German
            /// </summary>
            [EnumMember(Value = "German")]
            German = 17
        }

        /// <summary>
        /// Gets or Sets Type
        /// </summary>
        [JsonPropertyName("type")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        public TypeEnum? Type { get; set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="SeriesModelUpdateV1" /> class.
        /// </summary>
        /// <param name="title">title.</param>
        /// <param name="associated">associated.</param>
        /// <param name="description">description.</param>
        /// <param name="type">type.</param>
        /// <param name="year">year.</param>
        /// <param name="genres">genres.</param>
        /// <param name="categories">categories.</param>
        /// <param name="status">status.</param>
        /// <param name="licensed">licensed.</param>
        /// <param name="completed">completed.</param>
        /// <param name="anime">anime.</param>
        /// <param name="relatedSeries">relatedSeries.</param>
        /// <param name="authors">authors.</param>
        /// <param name="publishers">publishers.</param>
        /// <param name="publications">publications.</param>
        /// <param name="admin">admin.</param>
        public SeriesModelUpdateV1(string title = default(string), List<SeriesModelUpdateV1Associated> associated = default(List<SeriesModelUpdateV1Associated>), string description = default(string), TypeEnum? type = default(TypeEnum?), string year = default(string), List<SeriesModelUpdateV1Genres> genres = default(List<SeriesModelUpdateV1Genres>), List<CategoriesModelUpdateV1> categories = default(List<CategoriesModelUpdateV1>), string status = default(string), bool licensed = default(bool), bool completed = default(bool), SeriesModelUpdateV1Anime anime = default(SeriesModelUpdateV1Anime), List<SeriesModelUpdateV1RelatedSeries> relatedSeries = default(List<SeriesModelUpdateV1RelatedSeries>), List<SeriesModelUpdateV1Authors> authors = default(List<SeriesModelUpdateV1Authors>), List<SeriesModelUpdateV1Publishers> publishers = default(List<SeriesModelUpdateV1Publishers>), List<SeriesModelUpdateV1Publications> publications = default(List<SeriesModelUpdateV1Publications>), SeriesModelUpdateV1Admin admin = default(SeriesModelUpdateV1Admin))
        {
            this.Title = title;
            this.Associated = associated;
            this.Description = description;
            this.Type = type;
            this.Year = year;
            this.Genres = genres;
            this.Categories = categories;
            this.Status = status;
            this.Licensed = licensed;
            this.Completed = completed;
            this.Anime = anime;
            this.RelatedSeries = relatedSeries;
            this.Authors = authors;
            this.Publishers = publishers;
            this.Publications = publications;
            this.Admin = admin;
        }

        /// <summary>
        /// Gets or Sets Title
        /// </summary>
        [JsonPropertyName("title")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        public string Title { get; set; }

        /// <summary>
        /// Gets or Sets Associated
        /// </summary>
        [JsonPropertyName("associated")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        public List<SeriesModelUpdateV1Associated> Associated { get; set; }

        /// <summary>
        /// Gets or Sets Description
        /// </summary>
        [JsonPropertyName("description")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        public string Description { get; set; }

        /// <summary>
        /// Gets or Sets Year
        /// </summary>
        [JsonPropertyName("year")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        public string Year { get; set; }

        /// <summary>
        /// Gets or Sets Genres
        /// </summary>
        [JsonPropertyName("genres")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        public List<SeriesModelUpdateV1Genres> Genres { get; set; }

        /// <summary>
        /// Gets or Sets Categories
        /// </summary>
        [JsonPropertyName("categories")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        public List<CategoriesModelUpdateV1> Categories { get; set; }

        /// <summary>
        /// Gets or Sets Status
        /// </summary>
        [JsonPropertyName("status")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        public string Status { get; set; }

        /// <summary>
        /// Gets or Sets Licensed
        /// </summary>
        [JsonPropertyName("licensed")]
        public bool Licensed { get; set; }

        /// <summary>
        /// Gets or Sets Completed
        /// </summary>
        [JsonPropertyName("completed")]
        public bool Completed { get; set; }

        /// <summary>
        /// Gets or Sets Anime
        /// </summary>
        [JsonPropertyName("anime")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        public SeriesModelUpdateV1Anime Anime { get; set; }

        /// <summary>
        /// Gets or Sets RelatedSeries
        /// </summary>
        [JsonPropertyName("related_series")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        public List<SeriesModelUpdateV1RelatedSeries> RelatedSeries { get; set; }

        /// <summary>
        /// Gets or Sets Authors
        /// </summary>
        [JsonPropertyName("authors")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        public List<SeriesModelUpdateV1Authors> Authors { get; set; }

        /// <summary>
        /// Gets or Sets Publishers
        /// </summary>
        [JsonPropertyName("publishers")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        public List<SeriesModelUpdateV1Publishers> Publishers { get; set; }

        /// <summary>
        /// Gets or Sets Publications
        /// </summary>
        [JsonPropertyName("publications")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        public List<SeriesModelUpdateV1Publications> Publications { get; set; }

        /// <summary>
        /// Gets or Sets Admin
        /// </summary>
        [JsonPropertyName("admin")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        public SeriesModelUpdateV1Admin Admin { get; set; }

        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class SeriesModelUpdateV1 {\n");
            sb.Append("  Title: ").Append(Title).Append("\n");
            sb.Append("  Associated: ").Append(Associated).Append("\n");
            sb.Append("  Description: ").Append(Description).Append("\n");
            sb.Append("  Type: ").Append(Type).Append("\n");
            sb.Append("  Year: ").Append(Year).Append("\n");
            sb.Append("  Genres: ").Append(Genres).Append("\n");
            sb.Append("  Categories: ").Append(Categories).Append("\n");
            sb.Append("  Status: ").Append(Status).Append("\n");
            sb.Append("  Licensed: ").Append(Licensed).Append("\n");
            sb.Append("  Completed: ").Append(Completed).Append("\n");
            sb.Append("  Anime: ").Append(Anime).Append("\n");
            sb.Append("  RelatedSeries: ").Append(RelatedSeries).Append("\n");
            sb.Append("  Authors: ").Append(Authors).Append("\n");
            sb.Append("  Publishers: ").Append(Publishers).Append("\n");
            sb.Append("  Publications: ").Append(Publications).Append("\n");
            sb.Append("  Admin: ").Append(Admin).Append("\n");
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
            return this.Equals(input as SeriesModelUpdateV1);
        }

        /// <summary>
        /// Returns true if SeriesModelUpdateV1 instances are equal
        /// </summary>
        /// <param name="input">Instance of SeriesModelUpdateV1 to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(SeriesModelUpdateV1 input)
        {
            if (input == null)
            {
                return false;
            }
            return
                (
                    this.Title == input.Title ||
                    (this.Title != null &&
                    this.Title.Equals(input.Title))
                ) &&
                (
                    this.Associated == input.Associated ||
                    this.Associated != null &&
                    input.Associated != null &&
                    this.Associated.SequenceEqual(input.Associated)
                ) &&
                (
                    this.Description == input.Description ||
                    (this.Description != null &&
                    this.Description.Equals(input.Description))
                ) &&
                (
                    this.Type == input.Type ||
                    this.Type.Equals(input.Type)
                ) &&
                (
                    this.Year == input.Year ||
                    (this.Year != null &&
                    this.Year.Equals(input.Year))
                ) &&
                (
                    this.Genres == input.Genres ||
                    this.Genres != null &&
                    input.Genres != null &&
                    this.Genres.SequenceEqual(input.Genres)
                ) &&
                (
                    this.Categories == input.Categories ||
                    this.Categories != null &&
                    input.Categories != null &&
                    this.Categories.SequenceEqual(input.Categories)
                ) &&
                (
                    this.Status == input.Status ||
                    (this.Status != null &&
                    this.Status.Equals(input.Status))
                ) &&
                (
                    this.Licensed == input.Licensed ||
                    this.Licensed.Equals(input.Licensed)
                ) &&
                (
                    this.Completed == input.Completed ||
                    this.Completed.Equals(input.Completed)
                ) &&
                (
                    this.Anime == input.Anime ||
                    (this.Anime != null &&
                    this.Anime.Equals(input.Anime))
                ) &&
                (
                    this.RelatedSeries == input.RelatedSeries ||
                    this.RelatedSeries != null &&
                    input.RelatedSeries != null &&
                    this.RelatedSeries.SequenceEqual(input.RelatedSeries)
                ) &&
                (
                    this.Authors == input.Authors ||
                    this.Authors != null &&
                    input.Authors != null &&
                    this.Authors.SequenceEqual(input.Authors)
                ) &&
                (
                    this.Publishers == input.Publishers ||
                    this.Publishers != null &&
                    input.Publishers != null &&
                    this.Publishers.SequenceEqual(input.Publishers)
                ) &&
                (
                    this.Publications == input.Publications ||
                    this.Publications != null &&
                    input.Publications != null &&
                    this.Publications.SequenceEqual(input.Publications)
                ) &&
                (
                    this.Admin == input.Admin ||
                    (this.Admin != null &&
                    this.Admin.Equals(input.Admin))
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
                if (this.Title != null)
                {
                    hashCode = (hashCode * 59) + this.Title.GetHashCode();
                }
                if (this.Associated != null)
                {
                    hashCode = (hashCode * 59) + this.Associated.GetHashCode();
                }
                if (this.Description != null)
                {
                    hashCode = (hashCode * 59) + this.Description.GetHashCode();
                }
                hashCode = (hashCode * 59) + this.Type.GetHashCode();
                if (this.Year != null)
                {
                    hashCode = (hashCode * 59) + this.Year.GetHashCode();
                }
                if (this.Genres != null)
                {
                    hashCode = (hashCode * 59) + this.Genres.GetHashCode();
                }
                if (this.Categories != null)
                {
                    hashCode = (hashCode * 59) + this.Categories.GetHashCode();
                }
                if (this.Status != null)
                {
                    hashCode = (hashCode * 59) + this.Status.GetHashCode();
                }
                hashCode = (hashCode * 59) + this.Licensed.GetHashCode();
                hashCode = (hashCode * 59) + this.Completed.GetHashCode();
                if (this.Anime != null)
                {
                    hashCode = (hashCode * 59) + this.Anime.GetHashCode();
                }
                if (this.RelatedSeries != null)
                {
                    hashCode = (hashCode * 59) + this.RelatedSeries.GetHashCode();
                }
                if (this.Authors != null)
                {
                    hashCode = (hashCode * 59) + this.Authors.GetHashCode();
                }
                if (this.Publishers != null)
                {
                    hashCode = (hashCode * 59) + this.Publishers.GetHashCode();
                }
                if (this.Publications != null)
                {
                    hashCode = (hashCode * 59) + this.Publications.GetHashCode();
                }
                if (this.Admin != null)
                {
                    hashCode = (hashCode * 59) + this.Admin.GetHashCode();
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