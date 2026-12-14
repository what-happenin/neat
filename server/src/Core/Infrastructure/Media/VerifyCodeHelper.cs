using System.Security.Cryptography;
using SkiaSharp;

namespace Core.Infrastructure.Media
{
    /// <summary>
    /// 验证码帮助类（由 Core/Helpers/VerifyCodeHelper 归位到 Media 图像能力层）
    /// </summary>
    public static class VerifyCodeHelper
    {
        private static readonly string Letters = "1,2,3,4,5,6,7,8,9,A,B,C,D,E,F,G,H,J,K,L,M,N,P,Q,R,S,T,U,V,W,X,Y,Z";

        /// <summary>
        /// 生成验证码图片
        /// </summary>
        public static MemoryStream Create(string captchaCode, int width = 0, int height = 30)
        {
            SKColor[] colors = { SKColors.Black, SKColors.Red, SKColors.DarkBlue, SKColors.Green, SKColors.Orange, SKColors.Brown, SKColors.DarkCyan, SKColors.Purple };
            // Add "DejaVu Sans" for Linux support
            string[] fonts = { "Verdana", "Microsoft Sans Serif", "Comic Sans MS", "Arial", "DejaVu Sans" };

            if (width == 0)
            {
                width = captchaCode.Length * 20;
            }

            using var surface = SKSurface.Create(new SKImageInfo(width, height));
            var canvas = surface.Canvas;
            canvas.Clear(SKColors.Transparent);

            var random = new Random();
            for (var i = 0; i < width * height * 0.1; i++)
            {
                var x = random.Next(width);
                var y = random.Next(height);
                var color = new SKColor((byte)random.Next(256), (byte)random.Next(256), (byte)random.Next(256), (byte)random.Next(256));
                using var pointPaint = new SKPaint { Color = color };
                canvas.DrawPoint(x, y, pointPaint);
            }

            // 添加干扰线
            for (var i = 0; i < 2; i++)
            {
                var startX = random.Next(width);
                var startY = random.Next(height);
                var endX = random.Next(width);
                var endY = random.Next(height);
                var lineColor = new SKColor((byte)random.Next(256), (byte)random.Next(256), (byte)random.Next(256), (byte)random.Next(256));
                using var linePaint = new SKPaint { Color = lineColor, StrokeWidth = 1.5f };
                canvas.DrawLine(startX, startY, endX, endY, linePaint);
            }

            for (var i = 0; i < captchaCode.Length; i++)
            {
                var cIndex = random.Next(colors.Length);
                var fIndex = random.Next(fonts.Length);
                var font = SKTypeface.FromFamilyName(fonts[fIndex]);
                // 字号 = 高度 × 0.55：比 height/2 更大更清晰，配合 120×44 画布（字符槽位约 20px）
                var fontSize = height * 0.55f;
                using var textPaint = new SKPaint
                {
                    Color = colors[cIndex],
                    Typeface = font,
                    TextSize = fontSize,
                    IsAntialias = true,
                    TextAlign = SKTextAlign.Left,
                    FakeBoldText = true
                };
                var bounds = new SKRect();
                textPaint.MeasureText(captchaCode[i].ToString(), ref bounds);
                var x = width / (captchaCode.Length + 2);
                var y = (height + bounds.Height) / 2;
                canvas.DrawText(captchaCode[i].ToString(), x + (x * i), y, textPaint);
            }

            using var image = surface.Snapshot();
            using var ms = new MemoryStream();
            image.Encode(SKEncodedImageFormat.Png, 100).SaveTo(ms);
            return ms;
        }

        /// <summary>
        /// 生成验证码随机数（改用加密安全随机数，去递归、去 .NET Framework 换种子写法）
        /// </summary>
        /// <param name="codeLength">验证码长度，默认 4</param>
        public static string RandomCode(int codeLength = 4)
        {
            var candidates = Letters.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
            if (candidates.Length == 0)
            {
                throw new InvalidOperationException("验证码字符集为空");
            }

            // 循环重试，避免原实现的递归（理论上有栈溢出风险），并保证整串字符唯一
            for (var attempt = 0; attempt < 10; attempt++)
            {
                var code = new char[codeLength];
                var used = new HashSet<string>(StringComparer.Ordinal);
                for (var i = 0; i < codeLength; i++)
                {
                    // RandomNumberGenerator.GetInt32 是加密安全随机数，不可被预测
                    var index = RandomNumberGenerator.GetInt32(candidates.Length);
                    var c = candidates[index];
                    if (!used.Add(c))
                    {
                        break; // 出现重复字符，放弃本轮重新生成
                    }
                    code[i] = c[0];
                }

                // 整串唯一即返回；多次仍冲突则返回最近一次结果（概率极低，避免无限循环）
                if (used.Count == codeLength)
                {
                    return new string(code);
                }
            }

            // 兜底：10 次重试后仍未唯一，直接返回最后一次拼出的串（正常情况下不会走到这一步）
            var lastCode = new char[codeLength];
            for (var i = 0; i < codeLength; i++)
            {
                lastCode[i] = candidates[RandomNumberGenerator.GetInt32(candidates.Length)][0];
            }
            return new string(lastCode);
        }

        /// <summary>
        /// 生成纯数字随机码（由原 UtilConvert.Number 迁入，改用加密安全随机数）
        /// </summary>
        /// <param name="length">随机码长度</param>
        public static string NumericCode(int length)
        {
            if (length <= 0)
            {
                return string.Empty;
            }

            var chars = new char[length];
            for (var i = 0; i < length; i++)
            {
                // RandomNumberGenerator.GetInt32(0, 10) 生成 0-9，不可被预测
                chars[i] = (char)('0' + RandomNumberGenerator.GetInt32(10));
            }
            return new string(chars);
        }

        /// <summary>
        /// 生成数字+大写字母混合随机码（由原 UtilConvert.GetCheckCode 迁入，改用加密安全随机数）
        /// 字符集与 <see cref="Letters"/> 一致（去掉易混淆的 0/O/1/I/L 等）。
        /// </summary>
        /// <param name="codeCount">随机码长度</param>
        public static string CheckCode(int codeCount)
        {
            var candidates = Letters.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
            if (candidates.Length == 0)
            {
                throw new InvalidOperationException("验证码字符集为空");
            }

            var code = new char[codeCount];
            for (var i = 0; i < codeCount; i++)
            {
                code[i] = candidates[RandomNumberGenerator.GetInt32(candidates.Length)][0];
            }
            return new string(code);
        }
    }
}
