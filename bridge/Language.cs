using SQLite;

namespace LunaBot.Bridge;

#nullable disable

[Table("languages")]
public class Language {

    /// <summary>
    /// Auto Increment ID in table
    /// </summary>
    [Column("id")]
    [PrimaryKey]
    [AutoIncrement]
    public long Id { get; set; }

    /// <summary>
    /// Key for message
    /// </summary>
    [Column("key")]
    public string Key { get; set; }

    [Column("lang_code")]
    public string LangCode { get; set; }

    [Column("value")]
    public string Value { get; set; }
}