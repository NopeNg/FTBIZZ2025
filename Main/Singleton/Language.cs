using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
namespace Main.Singleton
{
    public class Language
    {
        public const string VN = "VN";
        public const string EN = "EN";
        public const string CN = "CN";
        public const string JP = "JP";
        public const string KR = "KR";
        public string Default { get; set; } = "VN";
        public string LanguageList { get; set; } = "VN,EN,CN,JP,KR";
        public Dictionary<string, Dictionary<string, Dictionary<string, string>>> lang = new Dictionary<string, Dictionary<string, Dictionary<string, string>>>();
        private IWebHostEnvironment _env;

        public Language(IWebHostEnvironment env, IConfiguration configuration)
        {
            _env = env;
            if (configuration != null)
            {
                Default = configuration["AppSettings:Language"]?.ToString() ?? "VN";
                LanguageList = configuration["AppSettings:LanguageList"]?.ToString() ?? "VN,EN,CN,JP,KR";

                string[] langguages = LanguageList.Split(',');
                foreach (string language in langguages)
                {
                    string langfile = language;
                    // Lấy IWebHostEnvironment từ service provider
                    if (env == null)
                    {
                        throw new InvalidOperationException("Không thể lấy IWebHostEnvironment.");
                    }
                    // Tạo đường dẫn đến thư mục UserData bên trong App_Data
                    string langPath = Path.Combine(env.ContentRootPath, "App_Data", "lang");
                    // Tạo thư mục nếu nó chưa tồn tại
                    if (!Directory.Exists(langPath))
                    {
                        Directory.CreateDirectory(langPath);
                    }
                    // Tạo đường dẫn file cụ thể, ví dụ user_data.json
                    string filePath = Path.Combine(langPath, $@"{langfile}.json");
                    Dictionary<string, Dictionary<string, string>> dictionary = GetDictionaryLang(filePath).GetAwaiter().GetResult();
                    if (lang.ContainsKey(langfile))
                    {
                        lang[langfile] = dictionary;
                    }
                    else
                    {
                        lang.Add(langfile, dictionary);
                    }
                }
            }
            //Tùy chọn: Khởi tạo các giá trị tại đây nếu cần.;
        }
        
        public async Task<Dictionary<string, Dictionary<string, string>>> GetDictionaryLang(string filePath)
        {
            Dictionary<string, Dictionary<string, string>> dictionary = new Dictionary<string, Dictionary<string, string>>();
            try
            {
                
                if (File.Exists(filePath))
                {
                    string jsontext = await File.ReadAllTextAsync(filePath);
                    dictionary = JsonConvert.DeserializeObject<Dictionary<string, Dictionary<string, string>>>(jsontext)!;
                }
                
            }
            catch (FileNotFoundException fex) {
                Console.WriteLine($"JsonException: {fex.Message}");
            }
            catch (UnauthorizedAccessException uex) {
                Console.WriteLine($"JsonException: {uex.Message}");
            }
            catch (JsonException jex)
            {
                // Log lỗi khi JSON bị lỗi cú pháp
                Console.WriteLine($"JsonException: {jex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"JsonException: {ex.Message}");
            }
            return dictionary;
        }
        public Dictionary<string, Dictionary<string, string>> this[string language]
        {
            get
            {
                if (lang.ContainsKey(language))
                {
                    return lang[language];
                }
                throw new KeyNotFoundException($"Language '{language}' is not supported.");
            }
        }

        public async void SetLanguage(string code, string page, string langPage)
        {
            // Tạo đường dẫn file cụ thể, ví dụ user_data.json
            string filePath = Path.Combine(_env.ContentRootPath, "App_Data", "lang", $@"{code}.json");
            Dictionary<string, Dictionary<string, string>> dictionary = await GetDictionaryLang(filePath);
            if ((!lang.ContainsKey(code) || lang[code].Count == 0) && dictionary.Count > 0)
            {
                if (lang.ContainsKey(code))
                {
                    lang[code] = dictionary;
                }
                else
                {
                    lang.Add(code, dictionary);
                }
            }

            Dictionary<string, Dictionary<string, string>> langCode = lang[code];
            Dictionary<string, string> dicRequireJS = JsonConvert.DeserializeObject<Dictionary<string, string>>(langPage)!;
            if (dicRequireJS != null && dicRequireJS.Count > 0)
            {
                // Kiểm tra xem key 'code' đã tồn tại trong từ điển 'lang' chưa
                if (langCode.ContainsKey(page))
                {
                    // Nếu đã tồn tại, cập nhật các giá trị từ dicRequireJS vào từ điển con hiện có
                    foreach (var item in dicRequireJS)
                    {
                        langCode[page][item.Key] = item.Value;
                    }
                }
                else
                {
                    // Nếu chưa tồn tại, tạo một từ điển con mới và gán dicRequireJS vào
                    langCode.Add(page, dicRequireJS);
                }
                string settedJson = JsonConvert.SerializeObject(langCode, Formatting.Indented);
                File.WriteAllText(filePath, settedJson);
            }
        }
        public async Task SetLanguageValueAsync(string code, string page, string key, string value)
        {
            // Tạo đường dẫn file cụ thể, ví dụ user_data.json
            string filePath = Path.Combine(_env.ContentRootPath, "App_Data", "lang", $@"{code}.json");
            Dictionary<string, Dictionary<string, string>> dictionary = await GetDictionaryLang(filePath);
            if ((!lang.ContainsKey(code) || lang[code].Count == 0) && dictionary.Count > 0)
            {
                if (lang.ContainsKey(code))
                {
                    lang[code] = dictionary;
                }
                else
                {
                    lang.Add(code, dictionary);
                }
            }

            Dictionary<string, Dictionary<string, string>> langCode = lang[code];
            // Kiểm tra xem key 'code' đã tồn tại trong từ điển 'lang' chưa
            if (langCode.ContainsKey(page))
            {
                Dictionary<string, string> langPage = langCode[page];
                if (langPage.ContainsKey(key))
                {
                    langPage[key] = value;
                }
                else
                {
                    langPage.Add(key, value);
                }
            }
            else
            {
                Dictionary<string, string> langPage = new Dictionary<string, string>();
                langPage.Add(key, value);
                langCode.Add(page, langPage);
            }
            string settedJson = JsonConvert.SerializeObject(langCode, Formatting.Indented);
            File.WriteAllText(filePath, settedJson);
        }
    }
}
