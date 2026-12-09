using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Share.Sys
{
    public class Sys_GridModel
    {
        [Key][JsonPropertyName("PR_KEY")] public Guid PR_KEY { get; set; }
        [JsonPropertyName("STT")] public int? STT { get; set; }
        [JsonPropertyName("MENU_ID")] public string MENU_ID { get; set; } = string.Empty;
        [JsonPropertyName("GRID_NAME")] public string GRID_NAME { get; set; } = string.Empty;
        [JsonPropertyName("DATA_TYPE")] public string DATA_TYPE { get; set; } = string.Empty;
        [JsonPropertyName("COLUMN_NAME")] public string COLUMN_NAME { get; set; } = string.Empty;
        [JsonPropertyName("TITLE")] public string TITLE { get; set; } = string.Empty;
        [JsonPropertyName("WIDTH")] public int WIDTH { get; set; }
        [JsonPropertyName("VISIBLE")] public bool VISIBLE { get; set; }
        [JsonPropertyName("VISIBLEINDEX")] public int VISIBLEINDEX { get; set; }
        [JsonPropertyName("REQUIRE")] public bool REQUIRE { get; set; }
        [JsonPropertyName("FIXCOLUMN")] public bool FIXCOLUMN { get; set; }
        [JsonPropertyName("IS_SUM")] public bool IS_SUM { get; set; }
        [JsonPropertyName("AGGREGATE")] public string AGGREGATE { get; set; } = string.Empty;
        [JsonPropertyName("SORT")] public string SORT { get; set; } = string.Empty;
        [JsonPropertyName("FORMAT")] public string FORMAT { get; set; } = string.Empty;
        [JsonPropertyName("EDITOR_TYPE")] public string EDITOR_TYPE { get; set; } = string.Empty;
        [JsonPropertyName("EDITOR")] public string EDITOR { get; set; } = string.Empty;
        [JsonPropertyName("IS_GROUP")] public bool IS_GROUP { get; set; }
        [JsonPropertyName("IS_READONLY")] public bool IS_READONLY { get; set; }
        [JsonPropertyName("IS_SHOW_NAME")] public int IS_SHOW_NAME { get; set; }
        [JsonPropertyName("IS_PRIMARY_KEY")] public bool IS_PRIMARY_KEY { get; set; }
        [JsonPropertyName("EXPRESSION")] public string EXPRESSION { get; set; } = string.Empty;
        [JsonPropertyName("DEFAULT_VALUE")] public string DEFAULT_VALUE { get; set; } = string.Empty;
        [JsonPropertyName("MIN_L")] public string MIN_L { get; set; } = string.Empty;
        [JsonPropertyName("MAX_L")] public string MAX_L { get; set; } = string.Empty;
    }

    public class SchemaTypeModel
    {
        public string? ColumnName { get; set; }
        public string? DataType { get; set; }
        public string? MaxLength { get; set; }
    }
}
