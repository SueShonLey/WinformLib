
using System.Collections.Concurrent;
using System.Text.Json;


namespace WinformLib
{
    /// <summary>
    /// 临时字典数据
    /// </summary>
    public static class DictTempDataExtentions
    {
        /// <summary>
        /// 临时内存缓存，程序退出自动释放
        /// </summary>
        private static ConcurrentDictionary<string, object?> _tempCache = new ConcurrentDictionary<string, object?>();

        #region 临时内存缓存操作
        /// <summary>
        /// 获取缓存，key不存在返回null
        /// </summary>
        public static object? Get(string key)
        {
            _tempCache.TryGetValue(key, out var value);
            return value;
        }

        /// <summary>
        /// 获取缓存，key不存在返回null（泛型实体）
        /// </summary>
        public static T? Get<T>(string key)
        {
            var obj = Get(key);
            if (obj == null)
            {
                return default(T);
            }
            return JsonSerializer.Deserialize<T>(obj?.ToString());
        }

        /// <summary>
        /// 移除指定缓存
        /// </summary>
        public static void Remove(string key)
        {
            _tempCache.TryRemove(key, out _);
        }

        /// <summary>
        /// 判断key是否存在缓存中
        /// </summary>
        public static bool ContainsKey(string key)
        {
            return _tempCache.ContainsKey(key);
        }

        /// <summary>
        /// 设置缓存
        /// </summary>
        /// <param name="key">键</param>
        /// <param name="value">缓存对象</param>
        /// <param name="overwrite">已存在时是否覆盖</param>
        public static void Set(string key, object value, bool overwrite = true)
        {
            if (ContainsKey(key))
            {
                if (overwrite)
                {
                    _tempCache[key] = value;
                }
            }
            else
            {
                _tempCache[key] = value;
            }
        }


        /// <summary>
        /// 清空所有数据
        /// </summary>
        public static void Clear()
        {
            _tempCache.Clear();
        }
        #endregion
    }


    /// <summary>
    /// 持久化字典数据
    /// </summary>
    public static class DictPersistentDataExtensions
    {
        /// <summary>
        /// 持久化缓存内存镜像
        /// </summary>
        private static readonly ConcurrentDictionary<string, object?> _persistentCache = new();

        /// <summary>
        /// 存储文件路径：\Data\DictPersistentData.txt
        /// </summary>
        private static readonly string _filePath = Path.Combine(AppContext.BaseDirectory, @"Data\DictPersistentData.txt");

        /// <summary>
        /// 信号量互斥，保护文件读写(文件锁)
        /// </summary>
        private static readonly SemaphoreSlim _semaphore = new SemaphoreSlim(1, 1);

        static DictPersistentDataExtensions()
        {
            // 启动加载一次文件到内存
            LoadFromFile();
        }

        #region 持久化缓存操作

        /// <summary>
        /// 获取缓存值（非泛型实体）
        /// </summary>
        /// <param name="key">键</param>
        /// <param name="readCache">true=读取内存缓存；false=实时读取文件</param>
        /// <returns></returns>
        public static object? Get(string key, bool readCache = false)
        {
            if (readCache)
            {
                _persistentCache.TryGetValue(key, out var val);
                return val;
            }
            // 实时读文件
            _semaphore.Wait();
            try
            {
                var dict = ReadFileToDict();
                dict.TryGetValue(key, out var val);
                return val;
            }
            finally
            {
                _semaphore.Release();
            }
        }

        /// <summary>
        /// 获取缓存值（泛型实体）
        /// <param name="key">键</param>
        /// <param name="readCache">true=读取内存缓存；false=实时读取文件</param>
        /// </summary>
        public static T? Get<T>(string key, bool readCache = false)
        {
            var obj = Get(key, readCache);
            if (obj == null)
            {
                return default(T);
            }
            return JsonSerializer.Deserialize<T>(obj?.ToString());
        }

        /// <summary>
        /// 设置值：写入内存 + 同步写入文件
        /// </summary>
        /// <param name="key">键</param>
        /// <param name="value">值(可以传入实体，后续用Get<T>获取)</param>
        /// <param name="overwrite">存在时是否覆盖</param>
        public static void Set(string key, object? value, bool overwrite = true)
        {
            _semaphore.Wait();
            try
            {
                var dict = ReadFileToDict();
                if (dict.ContainsKey(key))
                {
                    if (!overwrite)
                        return;
                    dict[key] = value;
                }
                else
                {
                    dict.TryAdd(key, value);
                }
                // 更新内存
                _persistentCache[key] = value;
                // 写回文件
                WriteDictToFile(dict);
            }
            finally
            {
                _semaphore.Release();
            }
        }

        /// <summary>
        /// 删除Key：内存删除 + 文件同步删除
        /// </summary>
        public static void Remove(string key)
        {
            _semaphore.Wait();
            try
            {
                var dict = ReadFileToDict();
                dict.TryRemove(key, out _);
                // 更新内存
                _persistentCache.TryRemove(key, out _);
                WriteDictToFile(dict);
            }
            finally
            {
                _semaphore.Release();
            }
        }

        /// <summary>
        /// 判断Key是否存在
        /// </summary>
        /// <param name="key">键</param>
        /// <param name="readCache">true读内存缓存，false实时读文件</param>
        public static bool ContainsKey(string key, bool readCache = false)
        {
            if (readCache)
            {
                return _persistentCache.ContainsKey(key);
            }
            _semaphore.Wait();
            try
            {
                var dict = ReadFileToDict();
                return dict.ContainsKey(key);
            }
            finally
            {
                _semaphore.Release();
            }
        }

        /// <summary>
        /// 清空全部：内存+文件
        /// </summary>
        public static void Clear()
        {
            _semaphore.Wait();
            try
            {
                _persistentCache.Clear();
                WriteDictToFile(new ConcurrentDictionary<string, object?>());
            }
            finally
            {
                _semaphore.Release();
            }
        }

        /// <summary>
        /// 从文件加载全部数据到内存（启动时调用）
        /// </summary>
        private static void LoadFromFile()
        {
            _semaphore.Wait();
            try
            {
                var dict = ReadFileToDict();
                _persistentCache.Clear();
                foreach (var kv in dict)
                {
                    _persistentCache.TryAdd(kv.Key, kv.Value);
                }
            }
            finally
            {
                _semaphore.Release();
            }
        }

        /// <summary>
        /// 读取文件反序列化为字典
        /// </summary>
        private static ConcurrentDictionary<string, object?> ReadFileToDict()
        {
            var dir = Path.GetDirectoryName(_filePath);
            if (!Directory.Exists(dir))
                Directory.CreateDirectory(dir!);
            if (!File.Exists(_filePath))
                return new ConcurrentDictionary<string, object?>();

            var json = File.ReadAllText(_filePath);
            var data = JsonSerializer.Deserialize<ConcurrentDictionary<string, object?>>(json);
            return data ?? new ConcurrentDictionary<string, object?>();
        }

        /// <summary>
        /// 字典写入文件
        /// </summary>
        private static void WriteDictToFile(ConcurrentDictionary<string, object?> dict)
        {
            var json = JsonSerializer.Serialize(dict, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(_filePath, json);
        }
        #endregion
    }
}
