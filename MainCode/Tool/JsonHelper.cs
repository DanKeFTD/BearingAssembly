using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json.Serialization;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace Tool
{
    public static class JsonHelper
    {
        /// <summary>
        /// 首字母小写
        /// </summary>
        public static bool IsFirstLowercase = false;

        public static JsonSerializerSettings _jsonSettings { get; private set; }

        static JsonHelper()
        {
            SetSettings();
        }

        public static void SetSettings(JsonSerializerSettings jsonSettings)
        {
            _jsonSettings = jsonSettings;
        }

        public static void SetSettings(bool? isIgnoreNullValue = false, bool? isIgnoreMissingMember = false, bool? isIgnoreReferenceLoop = false, string dateTimeFormat = "yyyy-MM-dd HH:mm:ss")
        {
            if (_jsonSettings==null)//(_jsonSettings is null
             _jsonSettings = new JsonSerializerSettings();
            // _jsonSettings = new JsonSerializerSettings() { ObjectCreationHandling = ObjectCreationHandling.Replace };//SWJ
            if (isIgnoreNullValue != null)
                _jsonSettings.NullValueHandling = isIgnoreNullValue.Value ? NullValueHandling.Ignore : NullValueHandling.Include;
            if (isIgnoreMissingMember != null)
                _jsonSettings.MissingMemberHandling = isIgnoreMissingMember.Value ? MissingMemberHandling.Ignore : MissingMemberHandling.Error;
            if (isIgnoreReferenceLoop != null)
                _jsonSettings.ReferenceLoopHandling = isIgnoreReferenceLoop.Value ? ReferenceLoopHandling.Ignore : ReferenceLoopHandling.Error;
            if (!string.IsNullOrWhiteSpace(dateTimeFormat))
                _jsonSettings.Converters.Add(new IsoDateTimeConverter() {DateTimeFormat = "yyyy-MM-dd HH:mm:ss"});
        }

        public static string ToJson(this object obj, bool isIndented)
        {
            return ToJson(obj, isIndented ? Formatting.Indented : Formatting.None);
        }

        public static string ToJson(this object obj, Formatting format = Formatting.None, JsonSerializerSettings jsonSettings = null)
        {
            try
            {
                if (null == obj)
                    return null;
                var jsonStr = JsonConvert.SerializeObject(obj, format, jsonSettings ?? _jsonSettings);
                return jsonStr;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public static string ToSaveJson(this object obj, string savePath, bool isIndented, Encoding encoding = null)
        {
            return ToSaveJson(obj, savePath, isIndented ? Formatting.Indented : Formatting.None, null, encoding);
        }

        public static string ToSaveJson(this object obj, string savePath, Formatting format = Formatting.Indented, JsonSerializerSettings jsonSettings = null, Encoding encoding = null)
        {
            try
            {
                if (null == obj)
                    return null;
                var jsonStr = JsonConvert.SerializeObject(obj, format, jsonSettings ?? _jsonSettings);
                if (!string.IsNullOrWhiteSpace(jsonStr))
                {
                    FileInfo savePathInfo = new FileInfo(savePath);
                    if (savePathInfo.Directory != null && savePathInfo.Directory.Exists == false)
                        savePathInfo.Directory.Create();

                    using (FileStream fs = new FileStream(savePathInfo.FullName, FileMode.Create, FileAccess.ReadWrite, FileShare.ReadWrite))
                    {
                        StreamWriter sw = new StreamWriter(fs, encoding ?? System.Text.Encoding.UTF8);
                        sw.WriteLine(jsonStr);
                        sw.Flush();
                        sw.Close();
                    }
                }

                return jsonStr;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        /// <summary>
        /// 将指定的 JSON 数据反序列化成指定对象。
        /// </summary>
        /// <typeparam name="T">对象类型。</typeparam>
        /// <param name="json">JSON 数据。</param>
        /// <returns></returns>
        public static T FromJson<T>(this string json)
        {
            try
            {
                return JsonConvert.DeserializeObject<T>(json, _jsonSettings);
            }
            catch (Exception ex)
            {
                return default(T);
            }
        }

        public static T FromJsonPath<T>(string jsonFilePath, Encoding encoding = null)
        {
            try
            {
                string jsonStr = null;
                if (!File.Exists(jsonFilePath))
                    throw new FileNotFoundException(nameof(jsonFilePath));
                using (FileStream fs = new FileStream(jsonFilePath, FileMode.Open, FileAccess.ReadWrite))
                {
                    StreamReader sr = new StreamReader(fs, encoding ?? Encoding.UTF8);
                    jsonStr = sr.ReadToEnd();
                    sr.Close();
                }
                 return JsonConvert.DeserializeObject<T>(jsonStr, _jsonSettings);
            }
            catch (Exception ex)
            {
                return default(T);
            }
        }

        public static JObject JsonParse(this string json)
        {
            try
            {
                var jo = JObject.Parse(json);
                return jo;
            }
            catch (Exception ex)
            {
            }

            return null;
        }

        public static T GetJsonValue<T>(this string json, string propertyName)
        {
            try
            {
                JObject jo = JObject.Parse(json);
                var rst = jo.GetValue(propertyName).ToObject<T>();
                return rst;
            }
            catch (Exception)
            {
                return default(T);
            }
        }
    }
}