using System.Collections;
using System.Data;
using System.Data.Common;
using System.Diagnostics.CodeAnalysis;
using System.Net;
using System.Text;
using NewLife.Collections;
using NewLife.Data;
using NewLife.Log;
using NewLife.Reflection;

namespace XCode.DataAccessLayer;

internal class PostgreSQL : RemoteDb
{
    #region 属性

    /// <summary>返回数据库类型。</summary>
    public override DatabaseType Type => DatabaseType.PostgreSQL;

    /// <summary>批量操作能力。PostgreSQL支持批量Insert/Upsert</summary>
    /// <summary>获取默认能力。PostgreSQL 支持自增及批量写入</summary>
    /// <returns>默认能力标志</returns>
    protected override DatabaseCapability GetDefaultCapabilities() => base.GetDefaultCapabilities()
        | DatabaseCapability.Identity
        | DatabaseCapability.BulkInsert
        | DatabaseCapability.BulkUpsert
        | DatabaseCapability.WindowFunctions
        | DatabaseCapability.WindowFrame
        | DatabaseCapability.Array;

    /// <summary>创建工厂</summary>
    /// <returns></returns>
    protected override DbProviderFactory? CreateFactory() => GetProviderFactory(null, "Npgsql.dll", "Npgsql.NpgsqlFactory");

    private const String Server_Key = "Server";

    protected override void OnSetConnectionString(ConnectionStringBuilder builder)
    {
        base.OnSetConnectionString(builder);

        var key = builder[Server_Key];
        if (key.EqualIgnoreCase(".", "localhost"))
        {
            //builder[Server_Key] = "127.0.0.1";
            builder[Server_Key] = IPAddress.Loopback.ToString();
        }

        //if (builder.TryGetValue("Database", out var db) && db != db.ToLower()) builder["Database"] = db.ToLower();

        // GreptimeDB/CrateDB 的 PostgreSQL 协议兼容层不支持 Npgsql 默认的 pg_catalog 类型加载与 DISCARD ALL
        if (Provider.EqualIgnoreCase("GreptimeDB", "CrateDB"))
        {
            if (builder["Server Compatibility Mode"].IsNullOrEmpty()) builder["Server Compatibility Mode"] = "NoTypeLoading";
            if (builder["No Reset On Close"].IsNullOrEmpty()) builder["No Reset On Close"] = "true";
        }
    }

    #endregion 属性

    #region 方法

    /// <summary>创建数据库会话</summary>
    /// <returns></returns>
    protected override IDbSession OnCreateSession() => new PostgreSQLSession(this);

    /// <summary>创建元数据对象</summary>
    /// <returns></returns>
    protected override IMetaData OnCreateMetaData() => new PostgreSQLMetaData();

    public override Boolean Support(String providerName)
    {
        providerName = providerName.ToLower();
        if (providerName.Contains("postgresql.data.postgresqlclient")) return true;
        if (providerName.Contains("postgresql")) return true;
        if (providerName.Contains("npgsql")) return true;

        // PostgreSQL 协议兼容的数据库，统一使用 PostgreSQL 提供者。
        // 注意：HighGo/KingBase/VastBase 有专属提供者且注册在本类之后，不能加入别名，否则会被本类抢先匹配
        if (_ProtocolAliases.Any(e => providerName.Contains(e))) return true;

        return false;
    }

    /// <summary>PostgreSQL 协议兼容的数据库别名。openGauss/Redshift/Greenplum 等均可直接使用 PostgreSQL 提供者</summary>
    private static readonly String[] _ProtocolAliases = ["opengauss", "gaussdb", "greenplum", "redshift", "cockroach", "yugabyte", "timescale", "questdb", "greptimedb", "cratedb"];

    #endregion 方法

    #region 数据库特性

    private static Boolean IsArrayField(Type? type) => type?.IsArray == true && type != typeof(Byte[]);
    protected override String ReservedWordsStr
    {
        get
        {
            return "ACCESSIBLE,ADD,ALL,ALTER,ANALYZE,AND,AS,ASC,ASENSITIVE,BEFORE,BETWEEN,BIGINT,BINARY,BLOB,BOTH,BY,CALL,CASCADE,CASE,CHANGE,CHAR,CHARACTER,CHECK,COLLATE,COLUMN,CONDITION,CONNECTION,CONSTRAINT,CONTINUE,CONTRIBUTORS,CONVERT,CREATE,CROSS,CURRENT_DATE,CURRENT_TIME,CURRENT_TIMESTAMP,CURRENT_USER,CURSOR,DATABASE,DATABASES,DAY_HOUR,DAY_MICROSECOND,DAY_MINUTE,DAY_SECOND,DEC,DECIMAL,DECLARE,DEFAULT,DELAYED,DELETE,DESC,DESCRIBE,DETERMINISTIC,DISTINCT,DISTINCTROW,DIV,DOUBLE,DROP,DUAL,EACH,ELSE,ELSEIF,ENCLOSED,ESCAPED,EXISTS,EXIT,EXPLAIN,FALSE,FETCH,FLOAT,FLOAT4,FLOAT8,FOR,FORCE,FOREIGN,FROM,FULLTEXT,GRANT,GROUP,HAVING,HIGH_PRIORITY,HOUR_MICROSECOND,HOUR_MINUTE,HOUR_SECOND,IF,IGNORE,IN,INDEX,INFILE,INNER,INOUT,INSENSITIVE,INSERT,INT,INT1,INT2,INT3,INT4,INT8,INTEGER,INTERVAL,INTO,IS,ITERATE,JOIN,KEY,KEYS,KILL,LEADING,LEAVE,LEFT,LIKE,LIMIT,LINEAR,LINES,LOAD,LOCALTIME,LOCALTIMESTAMP,LOCK,LONG,LONGBLOB,LONGTEXT,LOOP,LOW_PRIORITY,MATCH,MEDIUMBLOB,MEDIUMINT,MEDIUMTEXT,MIDDLEINT,MINUTE_MICROSECOND,MINUTE_SECOND,MOD,MODIFIES,NATURAL,NOT,NO_WRITE_TO_BINLOG,NULL,NUMERIC,ON,OPTIMIZE,OPTION,OPTIONALLY,OR,ORDER,OUT,OUTER,OUTFILE,PRECISION,PRIMARY,PROCEDURE,PURGE,RANGE,READ,READS,READ_ONLY,READ_WRITE,REAL,REFERENCES,REGEXP,RELEASE,RENAME,REPEAT,REPLACE,REQUIRE,RESTRICT,RETURN,REVOKE,RIGHT,RLIKE,SCHEMA,SCHEMAS,SECOND_MICROSECOND,SELECT,SENSITIVE,SEPARATOR,SET,SHOW,SMALLINT,SPATIAL,SPECIFIC,SQL,SQLEXCEPTION,SQLSTATE,SQLWARNING,SQL_BIG_RESULT,SQL_CALC_FOUND_ROWS,SQL_SMALL_RESULT,SSL,STARTING,STRAIGHT_JOIN,TABLE,TERMINATED,THEN,TINYBLOB,TINYINT,TINYTEXT,TO,TRAILING,TRIGGER,TRUE,UNDO,UNION,UNIQUE,UNLOCK,UNSIGNED,UPDATE,UPGRADE,USAGE,USE,USING,UTC_DATE,UTC_TIME,UTC_TIMESTAMP,VALUES,VARBINARY,VARCHAR,VARCHARACTER,VARYING,WHEN,WHERE,WHILE,WITH,WRITE,X509,XOR,YEAR_MONTH,ZEROFILL,Offset" +
                "LOG,User,Role,Admin,Rank,Member";
        }
    }

    /// <summary>格式化关键字</summary>
    /// <param name="keyWord">关键字</param>
    /// <returns></returns>
    public override String FormatKeyWord(String keyWord)
    {
        //if (String.IsNullOrEmpty(keyWord)) throw new ArgumentNullException("keyWord");
        if (String.IsNullOrEmpty(keyWord)) return keyWord;

        if (keyWord.StartsWith("\"") && keyWord.EndsWith("\"")) return keyWord;

        return $"\"{keyWord}\"";
    }

    /// <summary>格式化数据为SQL数据</summary>
    /// <param name="column">字段</param>
    /// <param name="value">数值</param>
    /// <returns></returns>
    public override String FormatValue(IDataColumn? column, Object? value)
    {
        var isNullable = true;
        var isArrayField = false;
        Type? type = null;
        if (column != null)
        {
            type = column.DataType;
            isNullable = column.Nullable;
        }
        else if (value != null)
        {
            type = value.GetType();
        }
        var fieldType = String.Empty;
        // 如果类型是Nullable的，则获取对应的类型
        type = Nullable.GetUnderlyingType(type!) ?? type;
        //如果是数组，就取数组的元素类型
        if (IsArrayField(type))
        {
            isArrayField = true;
            type = type!.GetElementType();
        }
        if (isArrayField)
        {
            // 优先使用反向工程拿到的元素类型，保留 varchar(n)、timestamptz 等精度与别名
            var castType = GetArrayCastType(column, type);
            var elementType = castType ?? GetArrayElementTypeName(type);
            fieldType = elementType ?? String.Empty;

            if (value is null || value is DBNull) return isNullable ? "NULL" : FormatEmptyArray(elementType);
            if (value is String || value is not IEnumerable)
                throw new NotSupportedException(L.T("Field [{0}] requires an array value.", column?.Name));

            var count = 0;
            var builder = Pool.StringBuilder.Get();
            builder.Append("ARRAY[");
            foreach (var v in (IEnumerable)value)
            {
                builder.Append(ValueToSQL(type, isNullable, v, ref fieldType));
                builder.Append(',');
                count++;
            }
            if (count != 0)
            {
                builder.Length--;
                builder.Append("]");
                // 显式指定数组类型，避免字符串/整数数组在运算或写入时被推断成不匹配的签名
                if (!String.IsNullOrWhiteSpace(fieldType))
                {
                    builder.Append("::").Append(fieldType).Append("[]");
                }
            }
            else
            {
                builder.Clear();
                builder.Append(FormatEmptyArray(elementType));
            }
            return builder.Return();
        }
        else
        {
            return ValueToSQL(type, isNullable, value, ref fieldType);
        }
    }

    /// <summary>取数组转换使用的元素类型，优先使用原始类型</summary>
    /// <param name="column">字段</param>
    /// <param name="elementType">元素 CLR 类型</param>
    /// <returns>元素类型名；未知返回空</returns>
    private static String? GetArrayCastType(IDataColumn? column, Type? elementType)
    {
        var rawType = column?.RawType;
        if (!rawType.IsNullOrEmpty() && rawType.EndsWith("[]")) rawType = rawType[..^2];
        if (rawType.IsNullOrEmpty() || rawType.EqualIgnoreCase("ARRAY")) return GetArrayElementTypeName(elementType);

        return rawType;
    }

    /// <summary>取数组元素对应的 PostgreSQL 类型名</summary>
    /// <param name="type">元素类型</param>
    /// <returns>类型名；未知类型返回空</returns>
    private static String? GetArrayElementTypeName(Type? type) => type switch
    {
        _ when type == typeof(String) => "varchar",
        _ when type == typeof(Int16) => "smallint",
        _ when type == typeof(Int32) => "integer",
        _ when type == typeof(Int64) => "bigint",
        _ when type == typeof(Single) => "real",
        _ when type == typeof(Double) => "double precision",
        _ when type == typeof(Decimal) => "numeric",
        _ when type == typeof(Boolean) => "boolean",
        _ when type == typeof(DateTime) => "timestamp",
        _ when type == typeof(TimeSpan) => "time",
        _ when type == typeof(Guid) => "uuid",
        _ => null,
    };

    /// <summary>格式化空数组。带类型转换，避免空数组被推断为 text[]</summary>
    /// <param name="elementType">元素类型</param>
    /// <returns>空数组 SQL</returns>
    private static String FormatEmptyArray(String? elementType) => elementType.IsNullOrEmpty() ? "'{}'" : $"ARRAY[]::{elementType}[]";


    private String ValueToSQL(Type? type, Boolean isNullable, Object? value, ref String fieldType)
    {
        // 数组元素需要显式类型，标量调用时该值不影响最终 SQL
        if (fieldType.IsNullOrWhiteSpace()) fieldType = GetArrayElementTypeName(type) ?? fieldType;

        if (type == typeof(String))
        {
            if (String.IsNullOrWhiteSpace(fieldType)) fieldType = "varchar";
            if (value is null) return isNullable ? "null" : "''";
            return "'" + value.ToString()!.Replace("'", "''") + "'";
        }
        if (type == typeof(DateTime))
        {
            if (value == null) return isNullable ? "null" : "''";
            var dt = Convert.ToDateTime(value);

            if (isNullable && (dt <= DateTime.MinValue || dt >= DateTime.MaxValue)) return "null";

            return FormatDateTime(dt);
        }
        if (type == typeof(TimeSpan))
        {
            if (value == null) return isNullable ? "null" : "''";

            return "'" + value + "'";
        }
        if (type == typeof(Boolean))
        {
            if (value == null) return isNullable ? "null" : "";
            return Convert.ToBoolean(value) ? "true" : "false";
        }
        if (type == typeof(Byte[]))
        {
            if (value is not Byte[] bts || bts.Length <= 0) return isNullable ? "null" : "0x0";

            return "0x" + BitConverter.ToString(bts).Replace("-", null);
        }
        if (type == typeof(Guid))
        {
            if (value == null) return isNullable ? "null" : "''";

            return $"'{value}'";
        }

        if (value == null) return isNullable ? "null" : "";
        // 枚举
        if (type != null && type.IsEnum) type = typeof(Int32);

        // 转为目标类型，比如枚举转为数字
        if (type != null) value = value.ChangeType(type);
        if (value == null) return isNullable ? "null" : "";

        return value.ToString() ?? "";
    }

    /// <summary>长文本长度</summary>
    public override Int32 LongTextLength => 4000;

    protected internal override String ParamPrefix => "@";

    /// <summary>系统数据库名</summary>
    public override String SystemDatabaseName => "postgres";

    /// <inheritdoc/>
    public override NameFormats DefaultNameFormat => NameFormats.Underline;

    /// <summary>字符串相加</summary>
    /// <param name="left"></param>
    /// <param name="right"></param>
    /// <returns></returns>
    public override String StringConcat(String left, String right) => (!String.IsNullOrEmpty(left) ? left : "''") + "||" + (!String.IsNullOrEmpty(right) ? right : "''");

    /// <inheritdoc/>
    public override String FormatName(String name)
    {
        name = base.FormatName(name);

        if (name.StartsWith("\"") || name.EndsWith("\"")) return name;

        ////如果包含大写字符，就加上引号
        //if (name.Any(Char.IsUpper)) return $"\"{name}\"";

        return name;
    }

    /// <inheritdoc/>
    public override String? BuildDeleteSql(String tableName, String where, Int32 batchSize)
    {
        if (batchSize <= 0) return base.BuildDeleteSql(tableName, where, 0);

        var xWhere = String.Empty;
        var xTable = FormatName(tableName);
        if (!String.IsNullOrWhiteSpace(where)) xWhere = " Where " + where;
        var sql = $"WITH to_delete AS (SELECT ctid FROM {xTable} {xWhere} LIMIT {batchSize}) ";
        sql += $"DELETE FROM {xTable} where ctid in (SELECT ctid from to_delete)";
        return sql;
    }
    #endregion 数据库特性

    #region 分页

    /// <summary>已重写。获取分页</summary>
    /// <param name="sql">SQL语句</param>
    /// <param name="startRowIndex">开始行，0表示第一行</param>
    /// <param name="maximumRows">最大返回行数，0表示所有行</param>
    /// <param name="keyColumn">主键列。用于not in分页</param>
    /// <returns></returns>
    public override String PageSplit(String sql, Int64 startRowIndex, Int64 maximumRows, String? keyColumn) => PageSplitByOffsetLimit(sql, startRowIndex, maximumRows);

    /// <summary>构造分页SQL</summary>
    /// <param name="builder">查询生成器</param>
    /// <param name="startRowIndex">开始行，0表示第一行</param>
    /// <param name="maximumRows">最大返回行数，0表示所有行</param>
    /// <returns>分页SQL</returns>
    public override SelectBuilder PageSplit(SelectBuilder builder, Int64 startRowIndex, Int64 maximumRows) => PageSplitByOffsetLimit(builder, startRowIndex, maximumRows);

    /// <summary>已重写。获取分页</summary>
    /// <param name="sql">SQL语句</param>
    /// <param name="startRowIndex">开始行，0表示第一行</param>
    /// <param name="maximumRows">最大返回行数，0表示所有行</param>
    /// <returns></returns>
    public static String PageSplitByOffsetLimit(String sql, Int64 startRowIndex, Int64 maximumRows)
    {
        // 从第一行开始，不需要分页
        if (startRowIndex <= 0)
        {
            if (maximumRows < 1) return sql;

            return $"{sql} limit {maximumRows}";
        }
        if (maximumRows < 1) throw new NotSupportedException(L.T("Fetching all rows after a given row is not supported!"));

        return $"{sql} offset {startRowIndex} limit {maximumRows}";
    }

    /// <summary>构造分页SQL</summary>
    /// <param name="builder">查询生成器</param>
    /// <param name="startRowIndex">开始行，0表示第一行</param>
    /// <param name="maximumRows">最大返回行数，0表示所有行</param>
    /// <returns>分页SQL</returns>
    public static SelectBuilder PageSplitByOffsetLimit(SelectBuilder builder, Int64 startRowIndex, Int64 maximumRows)
    {
        // 从第一行开始，不需要分页
        if (startRowIndex <= 0)
        {
            if (maximumRows > 0) builder.Limit = $"limit {maximumRows}";
            return builder;
        }
        if (maximumRows < 1) throw new NotSupportedException(L.T("Fetching all rows after a given row is not supported!"));

        builder.Limit = $"offset {startRowIndex} limit {maximumRows}";
        return builder;
    }

    #endregion 分页
}

/// <summary>PostgreSQL数据库</summary>
internal class PostgreSQLSession(IDatabase db) : RemoteDbSession(db)
{
    #region 快速查询单表记录数

    /// <summary>快速查询单表记录数。PostgreSQL通过pg_class.reltuples估算</summary>
    /// <param name="tableName"></param>
    /// <returns></returns>
    public override Int64 QueryCountFast(String tableName)
    {
        if (tableName.IsNullOrEmpty()) return 0;

        tableName = tableName.Replace("'", "''");
        var sql = $"select greatest(reltuples, 0)::bigint from pg_class where oid = to_regclass('{tableName}')";
        return ExecuteScalar<Int64>(sql);
    }

    public override Task<Int64> QueryCountFastAsync(String tableName)
    {
        if (tableName.IsNullOrEmpty()) return Task.FromResult(0L);

        tableName = tableName.Replace("'", "''");
        var sql = $"select greatest(reltuples, 0)::bigint from pg_class where oid = to_regclass('{tableName}')";
        return ExecuteScalarAsync<Int64>(sql);
    }

    #endregion

    #region 基本方法 查询/执行

    /// <summary>执行SQL查询，返回记录集</summary>
    /// <param name="builder">查询生成器</param>
    /// <returns>总记录数</returns>
    public override DbTable Query(SelectBuilder builder)
    {
        if (Transaction != null)
        {
            builder = builder.Clone();
            builder.Limit += " For Update ";
        }
        var sql = builder.ToString();

        return Query(sql, builder.Parameters.ToArray());
    }

    /// <summary>执行插入语句并返回新增行的自动编号</summary>
    /// <param name="sql">SQL语句</param>
    /// <param name="type">命令类型，默认SQL文本</param>
    /// <param name="ps">命令参数</param>
    /// <returns>新增行的自动编号</returns>
    public override Int64 InsertAndGetIdentity(String sql, CommandType type = CommandType.Text, params IDataParameter[]? ps)
    {
        sql += $" RETURNING *";
        return base.InsertAndGetIdentity(sql, type, ps);
    }

    public override Task<Int64> InsertAndGetIdentityAsync(String sql, CommandType type = CommandType.Text, params IDataParameter[]? ps)
    {
        sql += $" RETURNING *";
        return base.InsertAndGetIdentityAsync(sql, type, ps);
    }

    #endregion 基本方法 查询/执行

    #region 批量操作
    public override Int32 Insert(IDataTable table, IDataColumn[] columns, IEnumerable<IModel> list)
    {
        const String action = "Insert Into";

        var sb = Pool.StringBuilder.Get();
        var db = (Database as DbBase)!;

        // 字段列表
        columns ??= table.Columns.ToArray();
        BuildInsert(sb, db, action, table, columns);
        DefaultSpan.Current?.AppendTag(sb.ToString());

        // 值列表
        sb.Append(" Values");
        BuildBatchValues(sb, db, action, table, columns, list);

        var sql = sb.Return(true);
        return Execute(sql);
    }

    /// <summary>批量插入或更新</summary>
    /// <param name="table">数据表</param>
    /// <param name="columns">要插入的字段，默认所有字段</param>
    /// <param name="updateColumns">主键已存在时，要更新的字段。属性名，不是字段名</param>
    /// <param name="addColumns">主键已存在时，要累加更新的字段。属性名，不是字段名</param>
    /// <param name="list">实体列表</param>
    /// <returns></returns>
    public override Int32 Upsert(IDataTable table, IDataColumn[] columns, ICollection<String>? updateColumns, ICollection<String>? addColumns, IEnumerable<IModel> list)
    {
        /*
         * INSERT INTO table_name (列1, 列2, 列3, ...)
         * VALUES (值1, 值2, 值3, ...),(值1, 值2, 值3, ...),(值1, 值2, 值3, ...)...
         * ON conflict ( 索引列，主键或者唯一索引 ) 
         * DO UPDATE
         * SET 列1 = EXCLUDED.列1, ...
         *     列2 = EXCLUDED.列1 + table_name.列2 ...
         *  ;
         */
        const String action = "Insert Into";

        var sb = Pool.StringBuilder.Get();
        var db = (Database as DbBase)!;

        // 字段列表
        columns ??= table.Columns.ToArray();
        BuildInsert(sb, db, action, table, columns);
        DefaultSpan.Current?.AppendTag(sb.ToString());

        // 值列表
        sb.Append(" Values");
        BuildBatchValues(sb, db, action, table, columns, list);

        if (updateColumns is { Count: > 0 } || addColumns is { Count: > 0 })
        {
            //取唯一索引或主键
            var keys = table.PrimaryKeys.Select(f => f.ColumnName).ToArray();
            foreach (var idx in table.Indexes)
            {
                if (idx.Unique && idx.Columns is { Length: > 0 })
                {
                    if (idx.Columns.All(c => columns.Any(f => f.ColumnName == c)))
                    {
                        keys = idx.Columns;
                        break;
                    }
                }
            }

            if (keys is { Length: > 0 })
            {
                var conflict = String.Join(",", keys.Select(f => db.FormatName(f)));
                var tb = db.FormatName(table);
                var setters = new List<String>(columns.Length);

                if (updateColumns is { Count: > 0 })
                {
                    foreach (var dc in columns)
                    {
                        if (dc.Identity || dc.PrimaryKey) continue;

                        if (updateColumns.Contains(dc.Name) && (addColumns?.Contains(dc.Name) != true))
                        {
                            if (dc.Nullable)
                            {
                                setters.Add(String.Format("{0} = EXCLUDED.{0}", db.FormatName(dc)));
                            }
                            else
                            {
                                setters.Add(String.Format("{0} = COALESCE(EXCLUDED.{0},{1}.{0})", db.FormatName(dc), tb));
                            }
                        }
                    }
                }

                if (addColumns is { Count: > 0 })
                {
                    foreach (var dc in columns)
                    {
                        if (dc.Identity || dc.PrimaryKey) continue;

                        if (addColumns.Contains(dc.Name))
                        {
                            setters.Add(String.Format("{0} = EXCLUDED.{0} + {1}.{0}", db.FormatName(dc), tb));
                        }
                    }
                }

                if (setters.Count != 0)
                {
                    sb.Append($" ON conflict ({conflict}) DO UPDATE SET ");
                    sb.Append(String.Join(",", setters));
                }
            }
        }

        var sql = sb.Return(true);
        return Execute(sql);
    }

    #endregion 批量操作
}

/// <summary>PostgreSQL元数据</summary>
internal class PostgreSQLMetaData : RemoteDbMetaData
{
    public PostgreSQLMetaData() => Types = _DataTypes;

    #region 数据类型

    //protected override List<KeyValuePair<Type, Type>> FieldTypeMaps
    //{
    //    get
    //    {
    //        if (_FieldTypeMaps == null)
    //        {
    //            var list = base.FieldTypeMaps;
    //            if (!list.Any(e => e.Key == typeof(Byte) && e.Value == typeof(Boolean)))
    //                list.Add(new(typeof(Byte), typeof(Boolean)));
    //        }
    //        return base.FieldTypeMaps;
    //    }
    //}

    /// <summary>数据类型映射</summary>
    private static readonly Dictionary<Type, String[]> _DataTypes = new()
    {
        { typeof(Byte[]), new String[] { "bytea" } },
        { typeof(Boolean), new String[] { "boolean", "bool" } },
        { typeof(Int16), new String[] { "smallint", "int2" } },
        { typeof(Int32), new String[] { "integer", "int", "int4" } },
        { typeof(Int64), new String[] { "bigint", "int8" } },
        { typeof(Single), new String[] { "float", "real", "float4" } },
        { typeof(Double), new String[] { "float8", "double precision" } },
        { typeof(Decimal), new String[] { "decimal", "numeric" } },
        { typeof(DateTime), new String[] { "timestamp", "timestamp without time zone", "timestamp with time zone", "timestamptz", "date" } },
        { typeof(TimeSpan), new String[] { "time", "time without time zone", "time with time zone", "timetz" } },
        { typeof(Guid), new String[] { "uuid" } },
        { typeof(String), new String[] { "varchar({0})", "character varying", "text", "char", "bpchar", "character", "json", "jsonb" } },
    };

    protected override String? ArrayTypePostfix => "[]";

    [UnconditionalSuppressMessage("AOT", "IL3050", Justification = "数组类型按字段类型动态创建，AOT 下由应用侧保证字段类型可用")]
    protected override Type? GetDataType(IDataColumn field)
    {
        var postfix = ArrayTypePostfix!;
        if (field.RawType?.EndsWith(postfix) == true)
        {
            var clone = field.Clone(field.Table);
            clone.RawType = field.RawType.Substring(0, field.RawType.Length - postfix.Length);

            var type = base.GetDataType(clone);
            if (type != null) return type.MakeArrayType();
        }
        return base.GetDataType(field);
    }

    /// <summary>把 PostgreSQL 数组的 udt_name 还原成 element[] 形式的原始类型</summary>
    /// <param name="element">元素类型名，如 int8、varchar</param>
    /// <param name="field">字段，用于取长度</param>
    /// <returns>数组原始类型，如 int8[]、varchar(50)[]</returns>
    internal static String FormatArrayType(String element, IDataColumn field)
    {
        var name = element;
        if (field.Length > 0 && name.EqualIgnoreCase("varchar", "bpchar", "char"))
            name += $"({field.Length})";
        else if (field.Precision > 0 && name.EqualIgnoreCase("numeric", "decimal"))
            name += $"({field.Precision},{field.Scale})";

        return name + "[]";
    }
    #endregion 数据类型

    protected override void FixTable(IDataTable table, DataRow dr, IDictionary<String, DataTable?>? data)
    {
        if (TryGetDataRowValue(dr, "TABLE_SCHEMA", out String? schema)) table.Owner = schema;

        // 注释
        if (TryGetDataRowValue(dr, "TABLE_COMMENT", out String? comment)) table.Description = comment;

        base.FixTable(table, dr, data);
    }

    protected override void FixField(IDataColumn field, DataRow dr)
    {
        // PostgreSQL 数组在 information_schema 中 data_type=ARRAY、udt_name=_text，需要还原元素类型
        if (TryGetDataRowValue(dr, "UDT_NAME", out String? udt) && !udt.IsNullOrEmpty())
        {
            if (udt[0] == '_')
                field.RawType = FormatArrayType(udt[1..], field);
            else if (field.RawType.EqualIgnoreCase("ARRAY"))
                field.RawType = FormatArrayType(udt, field);
        }

        // 修正原始类型
        if (TryGetDataRowValue(dr, "COLUMN_TYPE", out String? rawType)) field.RawType = rawType;

        // 修正自增字段
        if (TryGetDataRowValue(dr, "EXTRA", out String? extra) && extra == "auto_increment") field.Identity = true;

        // 修正主键
        if (TryGetDataRowValue(dr, "COLUMN_KEY", out String? key)) field.PrimaryKey = key == "PRI";

        // 注释
        if (TryGetDataRowValue(dr, "COLUMN_COMMENT", out String? comment)) field.Description = comment;

        // 布尔类型
        if (field.RawType == "enum")
        {
            // PostgreSQL中没有布尔型，这里处理YN枚举作为布尔型
            if (field.RawType is "enum('N','Y')" or "enum('Y','N')")
            {
                field.DataType = typeof(Boolean);
                //// 处理默认值
                //if (!String.IsNullOrEmpty(field.Default))
                //{
                //    if (field.Default == "Y")
                //        field.Default = "true";
                //    else if (field.Default == "N")
                //        field.Default = "false";
                //}
                return;
            }
        }

        base.FixField(field, dr);
    }

    public override String FieldClause(IDataColumn field, Boolean onlyDefine)
    {
        if (field.Identity)
        {
            if (field.DataType == typeof(Int64))
            {
                return $"{FormatName(field)} serial8 NOT NULL";
            }
            return $"{FormatName(field)} serial NOT NULL";
        }

        var sql = base.FieldClause(field, onlyDefine);

        //// 加上注释
        //if (!String.IsNullOrEmpty(field.Description)) sql = $"{sql} COMMENT '{field.Description}'";

        return sql;
    }

    protected override String? GetFieldConstraints(IDataColumn field, Boolean onlyDefine)
    {
        String? str = null;
        if (!field.Nullable) str = " NOT NULL";

        if (field.Identity) str = " serial NOT NULL";

        // 默认值
        if (!field.Nullable && !field.Identity)
        {
            str += GetDefault(field, onlyDefine);
        }

        return str;
    }

    /// <summary>默认值</summary>
    /// <param name="field"></param>
    /// <param name="onlyDefine"></param>
    /// <returns></returns>
    protected override String? GetDefault(IDataColumn field, Boolean onlyDefine)
    {
        if (field.DataType == typeof(Boolean))
            return $" DEFAULT {(field.DefaultValue.ToBoolean())}";

        return base.GetDefault(field, onlyDefine);
    }

    #region 架构定义

    //public override object SetSchema(DDLSchema schema, params object[] values)
    //{
    //    if (schema == DDLSchema.DatabaseExist)
    //    {
    //        IDbSession session = Database.CreateSession();

    //        DataTable dt = GetSchema(_.Databases, new String[] { values != null && values.Length > 0 ? (String)values[0] : session.DatabaseName });
    //        if (dt == null || dt.Rows == null || dt.Rows.Count <= 0) return false;
    //        return true;
    //    }

    //    return base.SetSchema(schema, values);
    //}

    /// <summary>判断数据库是否存在。直接查询 pg_database，目标库不可达时切换到系统库重试</summary>
    /// <param name="databaseName">数据库名。为空时使用当前数据库</param>
    /// <returns></returns>
    public override Boolean DatabaseExist(String? databaseName)
    {
        databaseName ??= Database.DatabaseName;
        if (databaseName.IsNullOrEmpty()) return false;

        var sql = BuildDatabaseExistQuery(databaseName);
        var session = Database.CreateSession();
        using var _ = session.SetShowSql(false);

        try
        {
            return session.ExecuteScalar<Int64>(sql) > 0;
        }
        catch
        {
            if (session is RemoteDbSession rds)
            {
                var r = rds.ProcessWithSystem((_, conn) =>
                {
                    using var cmd = Database.Factory.CreateCommand()!;
                    cmd.Connection = conn;
                    cmd.CommandText = sql;
                    var val = cmd.ExecuteScalar();
                    return val != null && val != DBNull.Value && Convert.ToInt64(val) > 0;
                });
                return r is Boolean exists && exists;
            }

            throw;
        }
    }

    internal static String BuildDatabaseExistQuery(String databaseName)
        => $"Select Count(*) From pg_catalog.pg_database Where datname='{EscapeSqlLiteral(databaseName)}'";

    /// <summary>建立数据库</summary>
    /// <remarks>PostgreSQL 不支持 CREATE DATABASE IF NOT EXISTS，先判断存在性，已存在时视为成功</remarks>
    /// <param name="databaseName">数据库名</param>
    /// <param name="file">数据文件路径</param>
    /// <returns>是否成功</returns>
    public override Boolean CreateDatabase(String databaseName, String? file = null)
    {
        if (DatabaseExist(databaseName)) return true;

        try
        {
            return base.CreateDatabase(databaseName, file);
        }
        catch
        {
            // 并发创建时可能已被其它连接建好
            if (DatabaseExist(databaseName)) return true;

            throw;
        }
    }

    /// <summary>
    /// 创建数据库的 SQL 语句，强制带上双引号。默认使用 UTF8 编码。
    /// </summary>
    public override String CreateDatabaseSQL(String dbname, String? file)
    {
        return String.Format("Create Database \"{0}\" ENCODING \"UTF8\"", dbname.Replace("\"", "\"\""));
    }

    public override String DropDatabaseSQL(String dbname) => $"Drop Database If Exists {Database.FormatName(dbname)}";

    /// <inheritdoc/>
    public override String DropIndexSQL(IDataIndex index)
    {
        var name = QuoteIdentifier(index.Name!);
        var schema = index.Table.Owner;
        return $"Drop Index {(schema.IsNullOrEmpty() ? name : $"{QuoteIdentifier(schema)}.{name}")}";
    }

    private static String QuoteIdentifier(String name) => $"\"{name.Replace("\"", "\"\"")}\"";

    public override String CreateTableSQL(IDataTable table)
    {
        var fs = new List<IDataColumn>(table.Columns);

        var sb = new StringBuilder(32 + fs.Count * 20);

        sb.AppendFormat("Create Table {0}(", FormatName(table));
        for (var i = 0; i < fs.Count; i++)
        {
            sb.AppendLine();
            sb.Append('\t');
            sb.Append(FieldClause(fs[i], true));
            if (i < fs.Count - 1) sb.Append(',');
        }
        if (table.PrimaryKeys.Length > 0) sb.AppendFormat(",\r\n\tPrimary Key ({0})", table.PrimaryKeys.Join(",", FormatName));
        sb.AppendLine();
        sb.Append(')');

        return sb.ToString();
    }

    /// <summary>创建数据表，包括注释与索引。PostgreSQL 下将单表的建表、注释与索引合并为一次批量执行以减少往返</summary>
    /// <param name="sb"></param>
    /// <param name="table"></param>
    /// <param name="onlySql"></param>
    public override void CreateTable(StringBuilder sb, IDataTable table, Boolean onlySql)
    {
        if (onlySql)
        {
            base.CreateTable(sb, table, true);
            return;
        }

        var statements = BuildCreateTableStatements(table);
        if (statements.Count <= 1)
        {
            base.CreateTable(sb, table, false);
            return;
        }

        var sql = String.Join(";\n", statements);
        try
        {
            var db = Database as DbBase;
            using var span = db?.Tracer?.NewSpan($"db:{db.ConnName}:CreateTable", sql);
            if (span != null) span.Tag += Environment.NewLine + sql;

            Database.CreateSession().Execute(sql);
        }
        catch
        {
            // 批量执行失败（如兼容库不支持多语句或个别注释/索引异常）时，回退逐条执行以保留建表并输出具体失败日志
            base.CreateTable(sb, table, false);
        }
    }

    /// <summary>构建单张表完整创建所需的 DDL 语句列表（建表、表注释、列注释、非主键索引）</summary>
    /// <param name="table">表模型</param>
    /// <returns>按执行顺序排列的 DDL 语句列表</returns>
    internal List<String> BuildCreateTableStatements(IDataTable table)
    {
        var list = new List<String>();

        var createSql = CreateTableSQL(table);
        if (createSql.IsNullOrEmpty()) return list;
        list.Add(createSql);

        if (!String.IsNullOrEmpty(table.Description))
        {
            var descSql = AddTableDescriptionSQL(table);
            if (!descSql.IsNullOrEmpty()) list.Add(descSql);
        }

        foreach (var item in table.Columns)
        {
            if (!String.IsNullOrEmpty(item.Description))
            {
                var colDescSql = AddColumnDescriptionSQL(item);
                if (!colDescSql.IsNullOrEmpty()) list.Add(colDescSql);
            }
        }

        if (table.Indexes != null)
        {
            var ids = new List<String>();
            foreach (var item in table.Indexes)
            {
                if (item.PrimaryKey) continue;
                if (table.GetColumns(item.Columns).All(e => e.PrimaryKey)) continue;

                var key = item.Columns.Join(",").ToLower();
                if (ids.Contains(key))
                {
                    WriteLog("[{0}] duplicate index {1}({2})", table.TableName, item.Name, item.Columns.Join(","));
                    continue;
                }

                ids.Add(key);
                var idxSql = CreateIndexSQL(item);
                if (!idxSql.IsNullOrEmpty()) list.Add(idxSql);
            }
        }

        return list;
    }

    public override String AddTableDescriptionSQL(IDataTable table) => $"Comment On Table {FormatName(table)} is '{FormatComment(table.Description)}'";

    public override String DropTableDescriptionSQL(IDataTable table) => $"Comment On Table {FormatName(table)} is ''";

    public override String AddColumnDescriptionSQL(IDataColumn field) => $"Comment On Column {FormatName(field.Table)}.{FormatName(field)} is '{FormatComment(field.Description)}'";


    public override String DropColumnDescriptionSQL(IDataColumn field) => $"Comment On Column {FormatName(field.Table)}.{FormatName(field)} is ''";

    /// <summary>修改字段类型。PostgreSQL 使用单独的 TYPE 子句，不能直接复用带约束的字段片段</summary>
    /// <param name="field">字段</param>
    /// <param name="oldfield">旧字段</param>
    /// <returns></returns>
    public override String? AlterColumnSQL(IDataColumn field, IDataColumn? oldfield)
    {
        var typeName = Database.Type == field.Table.DbType && !field.RawType.IsNullOrEmpty() ? field.RawType : GetFieldType(field);

        return $"Alter Table {FormatName(field.Table)} Alter Column {FormatName(field)} Type {typeName}";
    }

    #endregion 架构定义

    #region 表构架
    private const Int32 CatalogOidBatchSize = 500;

    private static String EscapeSqlLiteral(String value) => value.Replace("'", "''");

    private static String? GetNullableString(Object? value) => value == null || value == DBNull.Value ? null : Convert.ToString(value);

    internal static String BuildTablesQuery(String[]? names, Boolean includeComment)
    {
        var sb = Pool.StringBuilder.Get();
        if (includeComment)
        {
            sb.Append(
                "select c.oid, ns.nspname as table_schema, c.relname as table_name, d.description as table_comment " +
                "from pg_catalog.pg_class c " +
                "join pg_catalog.pg_namespace ns on ns.oid = c.relnamespace " +
                "left join pg_catalog.pg_description d on d.objoid = c.oid and d.objsubid = 0 ");
        }
        else
        {
            sb.Append(
                "select c.relname as table_name " +
                "from pg_catalog.pg_class c " +
                "join pg_catalog.pg_namespace ns on ns.oid = c.relnamespace ");
        }

        sb.Append(
            "where c.relkind in ('r', 'p', 'f') " +
            "and ns.nspname not in ('pg_catalog', 'pg_toast', 'information_schema') " +
            "and ns.nspname not like 'pg_temp_%' " +
            "and ns.nspname not like 'pg_toast_temp_%'");

        if (names != null && names.Length > 0)
        {
            var filtered = new List<String>(names.Length);
            var seen = new HashSet<String>(StringComparer.OrdinalIgnoreCase);
            foreach (var raw in names)
            {
                if (raw.IsNullOrWhiteSpace()) continue;
                var name = raw.Trim();
                var dot = name.LastIndexOf('.');
                if (dot >= 0 && dot < name.Length - 1) name = name.Substring(dot + 1);
                name = name.Trim('"');
                if (name.IsNullOrEmpty()) continue;

                var lower = name.ToLowerInvariant();
                if (seen.Add(lower)) filtered.Add($"'{EscapeSqlLiteral(lower)}'");
            }

            if (filtered.Count > 0)
            {
                sb.Append(" and lower(c.relname) in (");
                sb.Append(String.Join(",", filtered));
                sb.Append(')');
            }
        }

        sb.Append(" order by ns.nspname, c.relname");
        return sb.Return(true);
    }

    internal static String BuildColumnsQuery(IList<Int64> oids)
    {
        var oidList = String.Join(",", oids);
        return
            "select a.attrelid, a.attname as column_name, a.attnotnull, a.atttypmod, " +
            "t.typname as udt_name, pg_catalog.format_type(a.atttypid, null) as data_type, " +
            "pg_catalog.pg_get_expr(ad.adbin, ad.adrelid) as column_default, d.description as column_comment " +
            "from pg_catalog.pg_attribute a " +
            "join pg_catalog.pg_type t on t.oid = a.atttypid " +
            "left join pg_catalog.pg_attrdef ad on ad.adrelid = a.attrelid and ad.adnum = a.attnum " +
            "left join pg_catalog.pg_description d on d.objoid = a.attrelid and d.objsubid = a.attnum " +
            $"where a.attrelid in ({oidList}) and a.attnum > 0 and not a.attisdropped " +
            "order by a.attrelid, a.attnum";
    }

    internal static String BuildIndexesQuery(IList<Int64> oids)
    {
        var oidList = String.Join(",", oids);
        return
            "select i.indrelid, idx.relname as index_name, i.indisunique, i.indisprimary, a.attname as column_name " +
            "from pg_catalog.pg_index i " +
            "join pg_catalog.pg_class idx on idx.oid = i.indexrelid " +
            "join unnest(i.indkey) with ordinality as k(attnum, ord) on true " +
            "join pg_catalog.pg_attribute a on a.attrelid = i.indrelid and a.attnum = k.attnum " +
            $"where i.indrelid in ({oidList}) and idx.relkind in ('i', 'I') " +
            "order by i.indrelid, idx.relname, k.ord";
    }

    internal IDataColumn CreateColumnFromCatalog(
        IDataTable table,
        String columnName,
        String? dataType,
        String? udtName,
        Int32 typmod,
        Boolean notNull,
        String? defaultValue,
        String? comment)
    {
        var field = table.CreateColumn();
        field.ColumnName = columnName;
        field.Nullable = !notNull;
        field.DefaultValue = defaultValue;
        field.Description = comment;
        field.RawType = dataType;

        var isArray = !udtName.IsNullOrEmpty() && udtName[0] == '_';
        var elementUdt = isArray ? udtName!.Substring(1) : udtName;

        if (typmod > 4 && !elementUdt.IsNullOrEmpty())
        {
            if (elementUdt.EqualIgnoreCase("varchar", "bpchar", "char"))
            {
                field.Length = typmod - 4;
            }
            else if (elementUdt.EqualIgnoreCase("numeric", "decimal"))
            {
                var mod = typmod - 4;
                field.Precision = (mod >> 16) & 0xFFFF;
                field.Scale = mod & 0xFFFF;
                if (field.Length == 0) field.Length = field.Precision;
            }
        }

        if (isArray)
            field.RawType = FormatArrayType(elementUdt!, field);
        else if (field.RawType.EqualIgnoreCase("ARRAY") && !elementUdt.IsNullOrEmpty())
            field.RawType = FormatArrayType(elementUdt, field);

        if (!defaultValue.IsNullOrEmpty() && defaultValue.StartsWithIgnoreCase("nextval("))
            field.Identity = true;

        if (field.DataType == null) field.DataType = GetDataType(field)!;

        if (field.DataType == null)
            WriteLog("Unable to recognize type {2} of {0}.{1}!", table.TableName, field.ColumnName, field.RawType);

        field.Fix();
        return field;
    }

    /// <summary>快速取得所有表名</summary>
    /// <returns></returns>
    public override IList<String> GetTableNames()
    {
        var list = new List<String>();
        var session = Database.CreateSession();
        using var _ = session.SetShowSql(false);

        var dt = session.Query(BuildTablesQuery(null, includeComment: false), null);
        if (dt.Rows == null || dt.Rows.Count == 0) return list;

        var col = dt.GetColumn("table_name");
        if (col < 0) return list;

        foreach (var row in dt.Rows)
        {
            var tn = GetNullableString(row[col]);
            if (!tn.IsNullOrEmpty()) list.Add(tn);
        }

        return list;
    }

    protected override List<IDataTable> OnGetTables(String[]? names)
    {
        var session = Database.CreateSession();
        using var _ = session.SetShowSql(false);

        // 直接查询 pg_catalog 并按目标表名下推过滤，避免 Npgsql.GetSchema("Columns") 无条件扫描系统目录与 information_schema
        var tableDt = session.Query(BuildTablesQuery(names, includeComment: true), null);
        if (tableDt.Rows == null || tableDt.Rows.Count == 0) return [];

        var oidCol = tableDt.GetColumn("oid");
        var schemaCol = tableDt.GetColumn("table_schema");
        var nameCol = tableDt.GetColumn("table_name");
        var commentCol = tableDt.GetColumn("table_comment");

        var tables = new List<IDataTable>(tableDt.Rows.Count);
        var byOid = new Dictionary<Int64, IDataTable>(tableDt.Rows.Count);
        var oids = new List<Int64>(tableDt.Rows.Count);

        foreach (var row in tableDt.Rows)
        {
            var tableName = GetNullableString(row[nameCol]);
            if (tableName.IsNullOrEmpty()) continue;

            var oid = Convert.ToInt64(row[oidCol]);
            var table = DAL.CreateTable();
            table.TableName = tableName;
            table.Owner = GetNullableString(row[schemaCol]);
            table.Description = GetNullableString(row[commentCol]);
            table.DbType = Database.Type;

            tables.Add(table);
            byOid[oid] = table;
            oids.Add(oid);
        }

        if (oids.Count == 0) return tables;

        for (var offset = 0; offset < oids.Count; offset += CatalogOidBatchSize)
        {
            var count = Math.Min(CatalogOidBatchSize, oids.Count - offset);
            var batch = oids.GetRange(offset, count);

            LoadColumns(session, batch, byOid);
            LoadIndexes(session, batch, byOid);
        }

        foreach (var table in tables)
        {
            table.Fix();
        }

        return tables;
    }

    private void LoadColumns(IDbSession session, List<Int64> oids, Dictionary<Int64, IDataTable> byOid)
    {
        var dt = session.Query(BuildColumnsQuery(oids), null);
        if (dt.Rows == null || dt.Rows.Count == 0) return;

        var oidCol = dt.GetColumn("attrelid");
        var nameCol = dt.GetColumn("column_name");
        var notNullCol = dt.GetColumn("attnotnull");
        var typmodCol = dt.GetColumn("atttypmod");
        var udtCol = dt.GetColumn("udt_name");
        var dataTypeCol = dt.GetColumn("data_type");
        var defaultCol = dt.GetColumn("column_default");
        var commentCol = dt.GetColumn("column_comment");

        foreach (var row in dt.Rows)
        {
            var oid = Convert.ToInt64(row[oidCol]);
            if (!byOid.TryGetValue(oid, out var table)) continue;

            var columnName = GetNullableString(row[nameCol]);
            if (columnName.IsNullOrEmpty()) continue;

            var field = CreateColumnFromCatalog(
                table,
                columnName,
                GetNullableString(row[dataTypeCol]),
                GetNullableString(row[udtCol]),
                row[typmodCol].ToInt(),
                row[notNullCol].ToBoolean(),
                GetNullableString(row[defaultCol]),
                GetNullableString(row[commentCol]));

            table.Columns.Add(field);
        }
    }

    private static void LoadIndexes(IDbSession session, List<Int64> oids, Dictionary<Int64, IDataTable> byOid)
    {
        var dt = session.Query(BuildIndexesQuery(oids), null);
        if (dt.Rows == null || dt.Rows.Count == 0) return;

        var oidCol = dt.GetColumn("indrelid");
        var nameCol = dt.GetColumn("index_name");
        var uniqueCol = dt.GetColumn("indisunique");
        var primaryCol = dt.GetColumn("indisprimary");
        var colNameCol = dt.GetColumn("column_name");

        var indexMap = new Dictionary<(Int64 Oid, String IndexName), (IDataIndex Index, List<String> Columns)>();

        foreach (var row in dt.Rows)
        {
            var oid = Convert.ToInt64(row[oidCol]);
            if (!byOid.TryGetValue(oid, out var table)) continue;

            var indexName = GetNullableString(row[nameCol]);
            var columnName = GetNullableString(row[colNameCol]);
            if (indexName.IsNullOrEmpty() || columnName.IsNullOrEmpty()) continue;

            var key = (oid, indexName);
            if (!indexMap.TryGetValue(key, out var entry))
            {
                var di = table.CreateIndex();
                di.Name = indexName;
                di.Unique = row[uniqueCol].ToBoolean();
                di.PrimaryKey = row[primaryCol].ToBoolean();

                var cols = new List<String>();
                entry = (di, cols);
                indexMap[key] = entry;
                table.Indexes.Add(di);
            }

            if (!entry.Columns.Contains(columnName)) entry.Columns.Add(columnName);
        }

        foreach (var item in indexMap)
        {
            var di = item.Value.Index;
            di.Columns = item.Value.Columns.ToArray();

            if (di.PrimaryKey && byOid.TryGetValue(item.Key.Oid, out var table))
            {
                foreach (var colName in di.Columns)
                {
                    var col = table.GetColumn(colName);
                    if (col != null) col.PrimaryKey = true;
                }
            }
        }
    }
    #endregion
}
