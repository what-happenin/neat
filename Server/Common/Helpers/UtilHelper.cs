using System.Security.Cryptography;
using System.Text;

namespace Common.Helpers
{
    /// <summary>
    /// 通用工具类
    /// </summary>
    public static class UtilHelper
    {
        #region 获得随机字符串
        /// <summary>
        /// 继承HashAlgorithm
        /// </summary>
        public static string GetHash<T>(Stream stream) where T : HashAlgorithm
        {
            StringBuilder sb = new StringBuilder();

            var create = typeof(T).GetMethod("Create", new Type[] { });
            using (T? crypt = (T?)create?.Invoke(null, null))
            {
                if (crypt != null)
                {
                    byte[] hashBytes = crypt.ComputeHash(stream);
                    foreach (byte bt in hashBytes)
                    {
                        sb.Append(bt.ToString("x2"));
                    }
                }
            }
            return sb.ToString();
        }

        /// <summary>
        /// 根据GUID获取16位字符串
        /// </summary>
        public static string GetGuidToString()
        {
            long i = 1;
            foreach (byte b in Guid.NewGuid().ToByteArray())
            {
                i *= ((int)b + 1);
            }
            string tempStr = string.Format("{0:x}", i - DateTime.Now.Ticks);
            if (tempStr.Length != 16)
            {
                tempStr += "0";
            }
            return tempStr;
        }

        /// <summary>
        /// 根据GUID获取19位数字
        /// </summary>
        public static string GetGuidToNumber()
        {
            byte[] buffer = Guid.NewGuid().ToByteArray();
            return BitConverter.ToInt64(buffer, 0).ToString();
        }

        /// <summary>
        /// 生成随机数字
        /// </summary>
        /// <param name="length">生成长度</param>
        public static string Number(int Length)
        {
            return Number(Length, false);
        }

        /// <summary>
        /// 生成随机数字
        /// </summary>
        /// <param name="Length">生成长度</param>
        /// <param name="Sleep">是否要在生成前将当前线程阻止以避免重复</param>
        public static string Number(int Length, bool Sleep)
        {
            if (Sleep)
                System.Threading.Thread.Sleep(3);
            string result = "";
            System.Random random = new Random();
            for (int i = 0; i < Length; i++)
            {
                result += random.Next(10).ToString();
            }
            return result;
        }

        /// <summary>
        /// 生成随机字母字符串(数字字母混和)
        /// </summary>
        /// <param name="codeCount">待生成的位数</param>
        public static string GetCheckCode(int codeCount)
        {
            string str = string.Empty;
            int rep = 0;
            long num2 = DateTime.Now.Ticks + rep;
            rep++;
            Random random = new Random(((int)(((ulong)num2) & 0xffffffffL)) | ((int)(num2 >> rep)));
            for (int i = 0; i < codeCount; i++)
            {
                char ch;
                int num = random.Next();
                if ((num % 2) == 0)
                {
                    ch = (char)(0x30 + ((ushort)(num % 10)));
                }
                else
                {
                    ch = (char)(0x41 + ((ushort)(num % 0x1a)));
                }
                str = str + ch.ToString();
            }
            return str;
        }

        /// <summary>
        /// 生成通用随机编码：{Prefix}{ULID}（时间有序，冲突概率极低）
        /// 不依赖外部库；超出 maxLength 自动截断
        /// 例：CRS_01JH8Z7R9M4HK9Y6T2QX6H7
        /// </summary>
        /// <param name="prefix">编码前缀，例如：CRS</param>
        /// <param name="maxLength">最大长度，默认 50</param>
        public static string GenerateRandomCode(string prefix = "CRS", int maxLength = 8)
        {
            var ulid = GenerateUlid();
            var code = string.IsNullOrWhiteSpace(prefix) ? ulid : ($"{prefix}{ulid}");
            if (code.Length > maxLength)
            {
                code = code.Substring(0, maxLength);
            }
            return code;
        }

        /// <summary>
        /// 生成 ULID 字符串（Crockford Base32，长度 26）
        /// 组成：48位毫秒时间戳 + 80位随机数
        /// </summary>
        private static string GenerateUlid()
        {
            // 48-bit timestamp (milliseconds)
            long time = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
            var ts = new byte[6];
            for (int i = 5; i >= 0; i--)
            {
                ts[i] = (byte)(time & 0xFF);
                time >>= 8;
            }

            // 80-bit randomness
            var rnd = new byte[10];
            System.Security.Cryptography.RandomNumberGenerator.Fill(rnd);

            // pack 16 bytes
            var bytes = new byte[16];
            Buffer.BlockCopy(ts, 0, bytes, 0, 6);
            Buffer.BlockCopy(rnd, 0, bytes, 6, 10);

            // encode to Crockford Base32 (26 chars)
            const string ALPHABET = "0123456789ABCDEFGHJKMNPQRSTVWXYZ"; // no I, L, O, U
            var chars = new char[26];
            int charIndex = 0;
            int bitBuffer = 0;
            int bitBufferLen = 0;

            for (int i = 0; i < bytes.Length; i++)
            {
                bitBuffer = (bitBuffer << 8) | bytes[i];
                bitBufferLen += 8;
                while (bitBufferLen >= 5)
                {
                    int idx = (bitBuffer >> (bitBufferLen - 5)) & 0x1F;
                    chars[charIndex++] = ALPHABET[idx];
                    bitBufferLen -= 5;
                    if (charIndex == 26) break;
                }
                if (charIndex == 26) break;
            }
            if (charIndex < 26 && bitBufferLen > 0)
            {
                int idx = (bitBuffer << (5 - bitBufferLen)) & 0x1F;
                chars[charIndex++] = ALPHABET[idx];
            }
            // 如果未满 26，补零位
            while (charIndex < 26) chars[charIndex++] = '0';

            return new string(chars, 0, 26);
        }
        #endregion

        #region 扩展字段类型转换
        /// <summary>
        /// 获得多选,单选的选择项值
        /// </summary>
        /// <returns></returns>
        public static object GetCheckboxOrRadioOptions(string? controlType, string? itemOption)
        {
            Dictionary<string, string> dic = new();
            List<object> list = [];
            if (controlType == "checkbox" || controlType == "radio")
            {
                if (!string.IsNullOrWhiteSpace(itemOption))
                {
                    //按照换行分割
                    var options = itemOption.Split(new string[] { "\r\n", "\n" }, StringSplitOptions.None);
                    for (int i = 0; i < options.Length; i++)
                    {
                        //按照竖线分割
                        var op = options[i].Split('|');
                        //检查值是否存在
                        if (!dic.ContainsKey(op[0]))
                        {
                            if (op.Length == 2)
                            {
                                dic.Add(op[0], op[1]);
                                list.Add(op);
                            }
                        }

                    }
                }
            }
            return list;
        }

        /// <summary>
        /// 将多选的默认值转换成数组
        /// </summary>
        /// <param name="controlType">控件类型</param>
        /// <param name="defaultValue">用逗号分开的值</param>
        /// <returns></returns>
        public static object? GetCheckboxDefaultValue(string? controlType, string? defaultValue)
        {
            //如果是多选
            if (controlType == "checkbox")
            {
                if (!string.IsNullOrWhiteSpace(defaultValue))
                {
                    // 将全角逗号统一为半角，去除首尾空白
                    var normalized = defaultValue.Replace("，", ",").Trim();

                    // 以逗号切分，去除空项并逐项去空白；避免依赖 Trim(',') 的字符字面量
                    var parts = normalized
                        .Split(',', StringSplitOptions.RemoveEmptyEntries)
                        .Select(s => s.Trim())
                        .ToArray();

                    return parts;
                }
            }
            return defaultValue;
        }
        #endregion

        #region Object类型转换
        /// <summary>
        /// Object转Int
        /// </summary>
        public static int ObjToInt(this object thisValue)
        {
            int reval = 0;
            if (thisValue == null) return 0;
            if (thisValue != null && thisValue != DBNull.Value && int.TryParse(thisValue.ToString(), out reval))
            {
                return reval;
            }
            return reval;
        }

        /// <summary>
        /// Object转Int
        /// </summary>
        public static int ObjToInt(this object thisValue, int errorValue)
        {
            int reval = 0;
            if (thisValue != null && thisValue != DBNull.Value && int.TryParse(thisValue.ToString(), out reval))
            {
                return reval;
            }
            return errorValue;
        }

        /// <summary>
        /// Object转Double
        /// </summary>
        public static double ObjToMoney(this object thisValue)
        {
            double reval = 0;
            if (thisValue != null && thisValue != DBNull.Value && double.TryParse(thisValue.ToString(), out reval))
            {
                return reval;
            }
            return 0;
        }

        /// <summary>
        /// Object转Double
        /// </summary>
        public static double ObjToMoney(this object thisValue, double errorValue)
        {
            double reval = 0;
            if (thisValue != null && thisValue != DBNull.Value && double.TryParse(thisValue.ToString(), out reval))
            {
                return reval;
            }
            return errorValue;
        }

        /// <summary>
        /// Object转String
        /// </summary>
        public static string ObjToString(this object thisValue)
        {
            return thisValue.ToString()?.Trim() ?? String.Empty;
        }

        /// <summary>
        /// Object转String
        /// </summary>
        public static string ObjToString(this object thisValue, string errorValue)
        {
            return thisValue.ToString()?.Trim()?? errorValue;
        }

        /// <summary>
        /// Object转Decimal
        /// </summary>
        public static Decimal ObjToDecimal(this object thisValue)
        {
            Decimal reval = 0;
            if (thisValue != null && thisValue != DBNull.Value && decimal.TryParse(thisValue.ToString(), out reval))
            {
                return reval;
            }
            return 0;
        }

        /// <summary>
        /// Object转Decimal
        /// </summary>
        public static Decimal ObjToDecimal(this object thisValue, decimal errorValue)
        {
            Decimal reval = 0;
            if (thisValue != null && thisValue != DBNull.Value && decimal.TryParse(thisValue.ToString(), out reval))
            {
                return reval;
            }
            return errorValue;
        }

        /// <summary>
        /// Object转DateTime
        /// </summary>
        public static DateTime ObjToDate(this object thisValue)
        {
            DateTime reval = DateTime.MinValue;
            if (thisValue != null && thisValue != DBNull.Value && DateTime.TryParse(thisValue.ToString(), out reval))
            {
                reval = Convert.ToDateTime(thisValue);
            }
            return reval;
        }

        /// <summary>
        /// Object转DateTime
        /// </summary>
        public static DateTime ObjToDate(this object thisValue, DateTime errorValue)
        {
            DateTime reval = DateTime.MinValue;
            if (thisValue != null && thisValue != DBNull.Value && DateTime.TryParse(thisValue.ToString(), out reval))
            {
                return reval;
            }
            return errorValue;
        }

        /// <summary>
        /// Object转Bool
        /// </summary>
        public static bool ObjToBool(this object thisValue)
        {
            bool reval = false;
            if (thisValue != null && thisValue != DBNull.Value && bool.TryParse(thisValue.ToString(), out reval))
            {
                return reval;
            }
            return reval;
        }
        #endregion
    }
}
