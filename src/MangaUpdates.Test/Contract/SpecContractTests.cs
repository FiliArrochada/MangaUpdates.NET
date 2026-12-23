/*
 * Contract tests against the vendored OpenAPI spec (the highest api/openapi-<version>.yaml), offline.
 * The conformance sweep checks that each Refit method is well formed on its own; these check that the
 * client says what the spec says:
 *   - every spec operation (verb + path) has exactly one Refit method, and the reverse;
 *   - each operation's path, query and multipart parameters match the method's by wire name
 *     ([AliasAs] or the parameter name), its body presence matches, with a cheap type check;
 *   - every property of every components/schemas entry (and of the inline objects nested in them)
 *     maps to a model property with the same [JsonPropertyName], and the reverse, with a cheap type
 *     check; JSON request bodies and success responses are checked against the method's [Body]
 *     and Task<T> the same way (many are inline objects with a model of their own); every model
 *     class must be reached by one of these;
 *   - every spec enum list equals the [EnumMember] values of the model's enum.
 * Each test collects every mismatch and fails once with the full list. A deliberate gap goes into
 * the allow-list of its test, with the reason; an allow-list entry that no longer matches fails too.
 */

using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.Serialization;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;
using System.Threading;
using MangaUpdates.Model;
using Refit;
using Xunit;
using YamlDotNet.RepresentationModel;

namespace MangaUpdates.Test.Contract
{
    public class SpecContractTests
    {
        // ---- allow-lists: deliberate gaps, keyed by the exact mismatch text, with the reason ----

        // Shared reasons. The models predate the spec they are now checked against; what the spec
        // dropped or retyped stays in the public API until a breaking release removes it.
        private const string Dropped = "dropped from the spec; kept so the public API does not break";
        private const string UserGroups = "user groups were replaced by roles (UserRolesModelV1) in the spec; kept so the public API does not break";
        private const string LooseString = "the spec lists the values, the client takes a string; an enum type would break the public API";

        private static readonly Dictionary<string, string> OperationAllowList = new Dictionary<string, string>
        {
        };

        private static readonly Dictionary<string, string> ParameterAllowList = new Dictionary<string, string>
        {
            ["GET /lists/similar/{list_name}/{series_id} (IListsApi.RetrieveSimilarUsersBySeries) path list_name: spec enum [read, wish, complete, unfinished, hold], model type String"] = LooseString,
            ["GET /members/{id}/requests (IMembersApi.SearchMemberChangeRequests) query asc: spec enum [asc, desc], model type String"] = LooseString,
            ["GET /members/{id}/requests (IMembersApi.SearchMemberChangeRequests) query orderby: spec enum [score, time], model type String"] = LooseString,
        };

        private static readonly Dictionary<string, string> PropertyAllowList = new Dictionary<string, string>
        {
            ["ConvoMessageModelV1.is_admin: ConvoMessageModelV1.IsAdmin not in the spec"] = Dropped,
            ["ConvoParticipantModelV1.is_admin: ConvoParticipantModelV1.IsAdmin not in the spec"] = Dropped,
            ["ForumPollAnswerModelV1.image.filename: ForumPollAnswerModelV1Image.Filename not in the spec"] = "the spec now gives url and thumb_url instead; " + Dropped,
            ["ForumPostListResponseV1.results[].metadata.is_forum_admin: ForumPostListResponseV1ResultsMetadata.IsForumAdmin not in the spec"] = Dropped,
            ["MiscOnlineUsersModelV1.users[].metadata.super_moderator: MiscOnlineUsersModelV1UsersMetadata.SuperModerator not in the spec"] = Dropped,
            ["UserModelSearchV1.user_group: UserModelSearchV1.UserGroup not in the spec"] = UserGroups,
            ["UserModelSearchV1.user_group_name: UserModelSearchV1.UserGroupName not in the spec"] = UserGroups,
            ["UserModelV1.user_group: UserModelV1.UserGroup not in the spec"] = UserGroups,
            ["UserModelV1.user_group_name: UserModelV1.UserGroupName not in the spec"] = UserGroups,
            ["UserModelUpdateV1.user_group: UserModelUpdateV1.UserGroup not in the spec"] = UserGroups,
            ["UserModelV1.admin.forum_admin: UserModelV1Admin.ForumAdmin not in the spec"] = UserGroups,
            ["UserModelV1.admin.is_admin: UserModelV1Admin.IsAdmin not in the spec"] = UserGroups,
            ["UserModelV1.admin.permissions: UserModelV1Admin.Permissions not in the spec"] = UserGroups,
            ["UserModelUpdateV1.admin.forum_admin: UserModelUpdateV1Admin.ForumAdmin not in the spec"] = UserGroups,
            ["UserModelUpdateV1.admin.is_admin: UserModelUpdateV1Admin.IsAdmin not in the spec"] = UserGroups,
            ["UserModelUpdateV1.admin.permissions: UserModelUpdateV1Admin.Permissions not in the spec"] = UserGroups,
            ["UserModelV1AdminPermissions: model class not reached from any spec schema"] = "type of the dropped UserModelV1Admin.Permissions; " + UserGroups,
            ["UserModelUpdateV1AdminPermissions: model class not reached from any spec schema"] = "type of the dropped UserModelUpdateV1Admin.Permissions; " + UserGroups,
            ["UserGroupModelV1: model class not reached from any spec schema"] = UserGroups,
            ["UserGroupModelUpdateV1: model class not reached from any spec schema"] = UserGroups,
        };

        private static readonly Dictionary<string, string> TypeAllowList = new Dictionary<string, string>
        {
            ["PollArchiveSearchRequestV1.orderby: spec enum [time_finished, total_votes, score], model type String"] = LooseString,
            ["SeriesModelV1.publications[].publisher_id: spec integer, model type String"] = "the spec says integer, SeriesModelV1Publications.PublisherId is a string; retyping it would break the public API (and needs a live payload to confirm)",
        };

        private static readonly Dictionary<string, string> EnumAllowList = new Dictionary<string, string>
        {
            ["SeriesModelV1.related_series[].relation_type: SeriesModelV1RelatedSeries.RelationTypeEnum value 'Alternate Story' not in the spec"] = Dropped,
            ["SeriesModelUpdateV1.related_series[].relation_type: SeriesModelUpdateV1RelatedSeries.RelationTypeEnum value 'Alternate Story' not in the spec"] = Dropped,
        };

        /// <summary>
        /// Schemas with no properties of their own: free-form maps, which the models surface as
        /// <c>object</c> (<c>ApiResponseV1.Context</c>) rather than as a class.
        /// </summary>
        private static readonly Dictionary<string, string> SchemasWithoutModel = new Dictionary<string, string>
        {
            ["ApiContextV1"] = "free-form map (additionalProperties: true); one branch of ApiResponseV1.context, typed object",
            ["ApiValidationErrorsV1"] = "map of field name to errors; the other branch of ApiResponseV1.context, typed object",
        };

        // ---------------------------------------------------------------- tests

        [Fact]
        public void Every_Spec_Operation_Has_One_Refit_Method_And_The_Reverse()
        {
            var problems = new List<string>();
            var spec = SpecOperations().ToDictionary(o => o.Key);
            var refit = RefitOperations().ToList();

            foreach (var group in refit.GroupBy(r => r.Key).Where(g => g.Count() > 1))
            {
                problems.Add($"{group.Key}: {group.Count()} Refit methods ({string.Join(", ", group.Select(r => r.Id))})");
            }

            var refitKeys = refit.Select(r => r.Key).ToHashSet(StringComparer.Ordinal);
            foreach (var op in spec.Values.Where(o => !refitKeys.Contains(o.Key)))
            {
                problems.Add($"{op.Key} ({op.OperationId}): in the spec, no Refit method");
            }
            foreach (var method in refit.Where(r => !spec.ContainsKey(r.Key)))
            {
                problems.Add($"{method.Key} ({method.Id}): Refit method not in the spec");
            }

            AssertNone(problems, OperationAllowList, $"operations (spec {spec.Count}, Refit {refit.Count})");
        }

        [Fact]
        public void Operation_Parameters_And_Bodies_Match_The_Spec()
        {
            var problems = new List<string>();
            var refit = RefitOperations().GroupBy(r => r.Key).ToDictionary(g => g.Key, g => g.First());

            foreach (var op in SpecOperations())
            {
                if (!refit.TryGetValue(op.Key, out var method))
                {
                    continue; // reported by the operations test
                }
                CompareParameters(op, method, problems);
            }

            AssertNone(problems, ParameterAllowList, "operation parameters");
        }

        [Fact]
        public void Schema_Properties_Match_Model_Json_Names_And_The_Reverse()
        {
            AssertNone(SchemaWalk.Value.Properties, PropertyAllowList, "schema properties");
        }

        [Fact]
        public void Schema_Property_Types_Match_Model_Types()
        {
            AssertNone(SchemaWalk.Value.Types, TypeAllowList, "schema property types");
        }

        [Fact]
        public void Schema_Enums_Match_Model_EnumMembers()
        {
            AssertNone(SchemaWalk.Value.Enums, EnumAllowList, "schema enums");
        }

        // ---------------------------------------------------------------- reporting

        private static void AssertNone(List<string> problems, Dictionary<string, string> allowList, string what)
        {
            var found = problems.Distinct().ToList();
            var unexpected = found.Where(p => !allowList.ContainsKey(p)).OrderBy(p => p, StringComparer.Ordinal).ToList();
            var stale = allowList.Keys.Where(k => !found.Contains(k)).Select(k => "stale allow-list entry: " + k).ToList();
            var all = unexpected.Concat(stale).ToList();
            Assert.True(all.Count == 0,
                $"{all.Count} {what} mismatch(es) against {SpecFileName.Value}:\n  - " + string.Join("\n  - ", all));
        }

        // ---------------------------------------------------------------- spec loading

        private static readonly Lazy<string> SpecPath = new Lazy<string>(FindLatestSpec);
        private static readonly Lazy<string> SpecFileName = new Lazy<string>(() => Path.GetFileName(SpecPath.Value));
        private static readonly Lazy<YamlMappingNode> Root = new Lazy<YamlMappingNode>(() =>
        {
            var stream = new YamlStream();
            using (var reader = new StreamReader(SpecPath.Value))
            {
                stream.Load(reader);
            }
            return (YamlMappingNode)stream.Documents[0].RootNode;
        });

        private static string FindLatestSpec()
        {
            var dir = new DirectoryInfo(AppContext.BaseDirectory);
            while (dir != null && !File.Exists(Path.Combine(dir.FullName, "MangaUpdates.sln")))
            {
                dir = dir.Parent;
            }
            if (dir == null)
            {
                throw new InvalidOperationException("MangaUpdates.sln not found above " + AppContext.BaseDirectory);
            }
            var latest = Directory.GetFiles(Path.Combine(dir.FullName, "api"), "openapi-*.yaml")
                .Select(f => new { File = f, Version = Version.Parse(Path.GetFileNameWithoutExtension(f).Substring("openapi-".Length)) })
                .OrderByDescending(f => f.Version)
                .FirstOrDefault();
            if (latest == null)
            {
                throw new InvalidOperationException("no api/openapi-<version>.yaml in " + dir.FullName);
            }
            return latest.File;
        }

        private static YamlNode Get(YamlNode node, string key)
        {
            return node is YamlMappingNode map && map.Children.TryGetValue(new YamlScalarNode(key), out var value) ? value : null;
        }

        private static string Text(YamlNode node, string key)
        {
            return (Get(node, key) as YamlScalarNode)?.Value;
        }

        private static IEnumerable<KeyValuePair<string, YamlNode>> Entries(YamlNode node)
        {
            return node is YamlMappingNode map
                ? map.Children.Select(c => new KeyValuePair<string, YamlNode>(((YamlScalarNode)c.Key).Value, c.Value))
                : Enumerable.Empty<KeyValuePair<string, YamlNode>>();
        }

        private static IEnumerable<YamlNode> Items(YamlNode node)
        {
            return node is YamlSequenceNode seq ? seq.Children : Enumerable.Empty<YamlNode>();
        }

        private static YamlNode Schema(string name)
        {
            return Get(Get(Get(Root.Value, "components"), "schemas"), name);
        }

        private static string RefName(YamlNode schema)
        {
            var reference = Text(schema, "$ref");
            return reference?.Substring(reference.LastIndexOf('/') + 1);
        }

        // ---------------------------------------------------------------- operations

        private sealed class SpecOperation
        {
            public string Key;
            public string OperationId;
            public List<YamlNode> Parameters;
            public YamlNode RequestBody;
            public YamlNode Node;
        }

        private sealed class RefitOperation
        {
            public string Key;
            public string Id;
            public string Route;
            public MethodInfo Method;
        }

        private static readonly string[] Verbs = { "get", "post", "put", "delete", "patch" };

        private static IEnumerable<SpecOperation> SpecOperations()
        {
            foreach (var path in Entries(Get(Root.Value, "paths")))
            {
                var shared = Items(Get(path.Value, "parameters")).ToList();
                foreach (var verb in Entries(path.Value).Where(e => Verbs.Contains(e.Key)))
                {
                    var own = Items(Get(verb.Value, "parameters")).ToList();
                    yield return new SpecOperation
                    {
                        Key = verb.Key.ToUpperInvariant() + " " + path.Key,
                        OperationId = Text(verb.Value, "operationId"),
                        Parameters = own.Concat(shared.Where(s => !own.Any(o => Text(o, "name") == Text(s, "name") && Text(o, "in") == Text(s, "in")))).ToList(),
                        RequestBody = Get(verb.Value, "requestBody"),
                        Node = verb.Value,
                    };
                }
            }
        }

        private static IEnumerable<RefitOperation> RefitOperations()
        {
            var interfaces = typeof(MangaUpdates.Api.ISeriesApi).Assembly.GetTypes()
                .Where(t => t.IsInterface && t.Namespace == "MangaUpdates.Api");
            foreach (var api in interfaces)
            {
                foreach (var method in api.GetMethods())
                {
                    foreach (var http in method.GetCustomAttributes<HttpMethodAttribute>(inherit: true))
                    {
                        yield return new RefitOperation
                        {
                            Key = http.Method.Method.ToUpperInvariant() + " " + http.Path,
                            Id = api.Name + "." + method.Name,
                            Route = http.Path,
                            Method = method,
                        };
                    }
                }
            }
        }

        private static string WireName(ParameterInfo p)
        {
            return p.GetCustomAttribute<AliasAsAttribute>()?.Name ?? p.Name;
        }

        private static void CompareParameters(SpecOperation op, RefitOperation method, List<string> problems)
        {
            var label = $"{op.Key} ({method.Id})";
            var placeholders = Regex.Matches(method.Route, @"\{(\w+)\}").Cast<Match>()
                .Select(m => m.Groups[1].Value).ToHashSet(StringComparer.Ordinal);
            var isMultipart = method.Method.GetCustomAttribute<MultipartAttribute>() != null;
            var sink = new Sink();

            var parameters = method.Method.GetParameters().Where(p => p.ParameterType != typeof(CancellationToken)).ToList();
            var bodies = parameters.Where(p => p.GetCustomAttribute<BodyAttribute>() != null).ToList();
            var rest = parameters.Except(bodies).ToList();
            var pathParams = rest.Where(p => p.GetCustomAttribute<QueryAttribute>() == null && placeholders.Contains(WireName(p))).ToList();
            var others = rest.Except(pathParams).ToList();
            var queryParams = isMultipart ? new List<ParameterInfo>() : others;
            var formParts = isMultipart ? others : new List<ParameterInfo>();

            CompareParameterSet(label, "path", op.Parameters.Where(p => Text(p, "in") == "path").ToList(), pathParams, problems, sink);
            CompareParameterSet(label, "query", op.Parameters.Where(p => Text(p, "in") == "query").ToList(), queryParams, problems, sink);
            foreach (var p in op.Parameters.Where(p => Text(p, "in") != "path" && Text(p, "in") != "query"))
            {
                problems.Add($"{label}: {Text(p, "in")} parameter '{Text(p, "name")}' is not modelled");
            }

            var content = Get(op.RequestBody, "content");
            var json = Get(content, "application/json");
            var multipart = Get(content, "multipart/form-data");
            if (op.RequestBody == null)
            {
                if (bodies.Count > 0)
                {
                    problems.Add($"{label}: [Body] '{bodies[0].Name}' but the spec has no requestBody");
                }
                if (isMultipart)
                {
                    problems.Add($"{label}: [Multipart] but the spec has no requestBody");
                }
            }
            else if (json != null)
            {
                if (bodies.Count == 0)
                {
                    problems.Add($"{label}: the spec has a JSON requestBody, the method no [Body]");
                }
                // the body's type is checked by the schema walk, which also follows inline objects
            }
            else if (multipart != null)
            {
                if (!isMultipart)
                {
                    problems.Add($"{label}: the spec has a multipart/form-data requestBody, the method is not [Multipart]");
                }
                var schema = Get(multipart, "schema");
                var specParts = Entries(Get(schema, "properties")).ToList();
                var specNames = specParts.Select(e => e.Key).ToHashSet(StringComparer.Ordinal);
                foreach (var part in specParts.Where(e => formParts.All(p => WireName(p) != e.Key)))
                {
                    problems.Add($"{label}: multipart part '{part.Key}' in the spec, no method parameter");
                }
                foreach (var part in formParts.Where(p => !specNames.Contains(WireName(p))))
                {
                    problems.Add($"{label}: multipart parameter '{WireName(part)}' not in the spec");
                }
                foreach (var part in specParts)
                {
                    var p = formParts.FirstOrDefault(f => WireName(f) == part.Key);
                    if (p != null)
                    {
                        CheckType($"{label} part {part.Key}", part.Value, p.ParameterType, null, sink);
                    }
                }
            }
            else
            {
                problems.Add($"{label}: requestBody content '{string.Join(", ", Entries(content).Select(e => e.Key))}' is not checked");
            }

            problems.AddRange(sink.Properties.Concat(sink.Types).Concat(sink.Enums));
        }

        private static void CompareParameterSet(string label, string kind, List<YamlNode> spec, List<ParameterInfo> method, List<string> problems, Sink sink)
        {
            var specNames = spec.Select(p => Text(p, "name")).ToHashSet(StringComparer.Ordinal);
            foreach (var name in specNames.Where(n => method.All(p => WireName(p) != n)))
            {
                problems.Add($"{label}: {kind} parameter '{name}' in the spec, no method parameter");
            }
            foreach (var p in method.Where(p => !specNames.Contains(WireName(p))))
            {
                problems.Add($"{label}: {kind} parameter '{WireName(p)}' ({p.Name}) not in the spec");
            }
            foreach (var s in spec)
            {
                var p = method.FirstOrDefault(m => WireName(m) == Text(s, "name"));
                if (p != null)
                {
                    CheckType($"{label} {kind} {Text(s, "name")}", Get(s, "schema"), p.ParameterType, null, sink);
                }
            }
        }

        // ---------------------------------------------------------------- schemas

        private sealed class Sink
        {
            public readonly List<string> Properties = new List<string>();
            public readonly List<string> Types = new List<string>();
            public readonly List<string> Enums = new List<string>();
        }

        private static readonly Lazy<Sink> SchemaWalk = new Lazy<Sink>(WalkSchemas);

        private static Sink WalkSchemas()
        {
            var result = new Sink();
            var visited = new HashSet<Type>();
            var modelAssembly = typeof(ApiResponseV1).Assembly;
            foreach (var schema in Entries(Get(Get(Root.Value, "components"), "schemas")))
            {
                var type = modelAssembly.GetType("MangaUpdates.Model." + schema.Key);
                if (SchemasWithoutModel.ContainsKey(schema.Key))
                {
                    if (type != null)
                    {
                        result.Properties.Add($"{schema.Key}: listed as having no model, but MangaUpdates.Model.{schema.Key} exists");
                    }
                    continue;
                }
                if (type == null)
                {
                    result.Properties.Add($"{schema.Key}: schema has no model class MangaUpdates.Model.{schema.Key}");
                    continue;
                }
                CompareObject(schema.Key, schema.Value, type, visited, result);
            }

            // request bodies and JSON responses, many of them inline objects with a model of their own
            var refit = RefitOperations().GroupBy(r => r.Key).ToDictionary(g => g.Key, g => g.First());
            foreach (var op in SpecOperations())
            {
                if (refit.TryGetValue(op.Key, out var method))
                {
                    WalkOperation(op, method, visited, result);
                }
            }

            var modelClasses = modelAssembly.GetTypes()
                .Where(t => t.Namespace == "MangaUpdates.Model" && t.IsClass && !t.IsNested && t.IsPublic);
            foreach (var t in modelClasses.Where(t => !visited.Contains(t)))
            {
                result.Properties.Add($"{t.Name}: model class not reached from any spec schema");
            }
            return result;
        }

        private static void WalkOperation(SpecOperation op, RefitOperation method, HashSet<Type> visited, Sink sink)
        {
            var label = $"{op.Key} ({method.Id})";
            var jsonBody = Get(Get(Get(op.RequestBody, "content"), "application/json"), "schema");
            var body = method.Method.GetParameters().FirstOrDefault(p => p.GetCustomAttribute<BodyAttribute>() != null);
            if (jsonBody != null && body != null)
            {
                CheckType(label + " body", jsonBody, body.ParameterType, visited, sink);
            }

            var success = Entries(Get(op.Node, "responses")).FirstOrDefault(r => r.Key.Length == 3 && r.Key[0] == '2');
            var content = Get(success.Value, "content");
            var jsonResponse = Get(Get(content, "application/json"), "schema");
            var returnType = method.Method.ReturnType;
            var result = returnType.IsGenericType ? returnType.GetGenericArguments()[0] : null;
            if (jsonResponse != null)
            {
                if (result == null)
                {
                    sink.Types.Add($"{label} response: the spec returns JSON, the method returns Task");
                }
                else
                {
                    CheckType(label + " response", jsonResponse, result, visited, sink);
                }
            }
            else if (content != null && result != null && result != typeof(string))
            {
                sink.Types.Add($"{label} response: the spec returns {string.Join(", ", Entries(content).Select(e => e.Key))}, the method {Describe(result)}");
            }
        }

        private static void CompareObject(string label, YamlNode schema, Type type, HashSet<Type> visited, Sink sink)
        {
            visited.Add(type);
            var specProps = Entries(Get(schema, "properties")).ToList();
            var specNames = specProps.Select(e => e.Key).ToHashSet(StringComparer.Ordinal);

            var modelProps = new Dictionary<string, PropertyInfo>(StringComparer.Ordinal);
            foreach (var p in type.GetProperties(BindingFlags.Public | BindingFlags.Instance))
            {
                var ignore = p.GetCustomAttribute<JsonIgnoreAttribute>();
                if (ignore != null && ignore.Condition == JsonIgnoreCondition.Always)
                {
                    continue;
                }
                var name = p.GetCustomAttribute<JsonPropertyNameAttribute>()?.Name;
                if (name == null)
                {
                    sink.Properties.Add($"{label}: model property {type.Name}.{p.Name} has no [JsonPropertyName]");
                    continue;
                }
                modelProps[name] = p;
            }

            foreach (var name in specNames.Where(n => !modelProps.ContainsKey(n)))
            {
                sink.Properties.Add($"{label}.{name}: in the spec, no property in {type.Name}");
            }
            foreach (var name in modelProps.Keys.Where(n => !specNames.Contains(n)))
            {
                sink.Properties.Add($"{label}.{name}: {type.Name}.{modelProps[name].Name} not in the spec");
            }
            foreach (var prop in specProps)
            {
                if (modelProps.TryGetValue(prop.Key, out var p))
                {
                    CheckType($"{label}.{prop.Key}", prop.Value, p.PropertyType, visited, sink);
                }
            }
        }

        // ---------------------------------------------------------------- types and enums

        private static readonly Type[] Integers = { typeof(long), typeof(int), typeof(short), typeof(byte) };
        private static readonly Type[] Numbers = { typeof(double), typeof(decimal), typeof(float) };

        /// <summary>
        /// A cheap check of a CLR type against a spec schema; recurses into inline objects
        /// (when <paramref name="visited"/> is given, i.e. while walking the schemas).
        /// </summary>
        private static void CheckType(string label, YamlNode schema, Type clr, HashSet<Type> visited, Sink sink)
        {
            if (schema == null)
            {
                return;
            }
            var t = Nullable.GetUnderlyingType(clr) ?? clr;
            var specType = Text(schema, "type");

            var refName = RefName(schema);
            if (refName != null)
            {
                var target = Schema(refName);
                if (SchemasWithoutModel.ContainsKey(refName))
                {
                    ExpectFreeForm(label, "$ref " + refName, t, sink);
                }
                else if (Get(target, "enum") != null)
                {
                    CheckType(label, target, clr, visited, sink);
                }
                else if (t.Name != refName)
                {
                    sink.Types.Add($"{label}: spec $ref {refName}, model type {Describe(clr)}");
                }
                return;
            }

            if (Get(schema, "oneOf") != null || Get(schema, "anyOf") != null || Get(schema, "allOf") != null)
            {
                ExpectFreeForm(label, "a composed schema (oneOf/anyOf/allOf)", t, sink);
                return;
            }

            if (specType == "array")
            {
                var element = ElementType(t);
                if (element == null)
                {
                    sink.Types.Add($"{label}: spec array, model type {Describe(clr)}");
                    return;
                }
                CheckType(label + "[]", Get(schema, "items"), element, visited, sink);
                return;
            }

            if (Get(schema, "properties") != null)
            {
                if (t.Namespace != "MangaUpdates.Model" || !t.IsClass)
                {
                    sink.Types.Add($"{label}: spec inline object, model type {Describe(clr)}");
                }
                else if (visited != null)
                {
                    CompareObject(label, schema, t, visited, sink);
                }
                return;
            }

            if (specType == "object" || (specType == null && Get(schema, "additionalProperties") != null))
            {
                ExpectFreeForm(label, "a free-form object", t, sink);
                return;
            }

            var enumValues = Items(Get(schema, "enum")).Select(n => ((YamlScalarNode)n).Value).ToList();
            if (enumValues.Count > 0 && t.IsEnum)
            {
                CompareEnum(label, enumValues, t, sink);
                return;
            }
            if (t.IsEnum)
            {
                sink.Types.Add($"{label}: spec {specType} without an enum list, model enum {Describe(clr)}");
                return;
            }

            switch (specType)
            {
                case "integer":
                    Expect(label, specType, clr, Integers.Contains(t), sink);
                    break;
                case "number":
                    Expect(label, specType, clr, Numbers.Contains(t), sink);
                    break;
                case "boolean":
                    Expect(label, specType, clr, t == typeof(bool), sink);
                    break;
                case "string":
                    if (Text(schema, "format") == "binary")
                    {
                        Expect(label, "string (binary)", clr, t == typeof(StreamPart) || t == typeof(Stream) || t == typeof(byte[]), sink);
                    }
                    else if (enumValues.Count > 0)
                    {
                        sink.Types.Add($"{label}: spec enum [{string.Join(", ", enumValues)}], model type {Describe(clr)}");
                    }
                    else
                    {
                        Expect(label, specType, clr, t == typeof(string) || t == typeof(DateTime) || t == typeof(DateTimeOffset), sink);
                    }
                    break;
                case null:
                    break; // untyped: anything goes
                default:
                    sink.Types.Add($"{label}: spec type '{specType}' is not checked");
                    break;
            }
        }

        private static void Expect(string label, string specType, Type clr, bool ok, Sink sink)
        {
            if (!ok)
            {
                sink.Types.Add($"{label}: spec {specType}, model type {Describe(clr)}");
            }
        }

        private static void ExpectFreeForm(string label, string what, Type t, Sink sink)
        {
            var ok = t == typeof(object)
                || t == typeof(System.Text.Json.JsonElement)
                || typeof(IDictionary).IsAssignableFrom(t)
                || (t.IsGenericType && t.GetInterfaces().Any(i => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IDictionary<,>)));
            if (!ok)
            {
                sink.Types.Add($"{label}: spec {what}, model type {Describe(t)}");
            }
        }

        private static Type ElementType(Type t)
        {
            if (t == typeof(string))
            {
                return null;
            }
            if (t.IsArray)
            {
                return t.GetElementType();
            }
            var enumerable = t.IsGenericType && t.GetGenericTypeDefinition() == typeof(IEnumerable<>)
                ? t
                : t.GetInterfaces().FirstOrDefault(i => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IEnumerable<>));
            return enumerable?.GetGenericArguments()[0];
        }

        private static void CompareEnum(string label, List<string> specValues, Type enumType, Sink sink)
        {
            var modelValues = enumType.GetFields(BindingFlags.Public | BindingFlags.Static)
                .Select(f => f.GetCustomAttribute<EnumMemberAttribute>()?.Value ?? f.Name)
                .ToList();
            foreach (var v in specValues.Where(v => !modelValues.Contains(v)))
            {
                sink.Enums.Add($"{label}: enum value '{v}' in the spec, not in {Describe(enumType)}");
            }
            foreach (var v in modelValues.Where(v => !specValues.Contains(v)))
            {
                sink.Enums.Add($"{label}: {Describe(enumType)} value '{v}' not in the spec");
            }
        }

        private static string Describe(Type t)
        {
            var underlying = Nullable.GetUnderlyingType(t);
            if (underlying != null)
            {
                return Describe(underlying) + "?";
            }
            var name = t.IsNested ? t.DeclaringType.Name + "." + t.Name : t.Name;
            if (!t.IsGenericType)
            {
                return name;
            }
            return name.Substring(0, name.IndexOf('`')) + "<" + string.Join(", ", t.GetGenericArguments().Select(Describe)) + ">";
        }
    }
}
