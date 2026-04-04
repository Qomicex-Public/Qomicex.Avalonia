using Newtonsoft.Json.Linq;
using QRCoder;
using SkiaSharp;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;

namespace Qomicex.Launcher.Helpers
{
    public class CrashUploadHeler
    {
        /// <summary>
        /// Upload crash log to mclo.gs
        /// </summary>
        /// <param name="logData"></param>
        /// <returns></returns>
        public static string UploadLog(string logData)
        {
            if (string.IsNullOrEmpty(logData))
            {
                throw new ArgumentException("Log data cannot be null or empty.");
            }

            //Initialize HttpClient
            var _httpCilent = new HttpClient();
            _httpCilent.DefaultRequestHeaders.Add("User-Agent", "Qomicex Launcher");
            _httpCilent.DefaultRequestHeaders.Add("Accept", "application/json");
            _httpCilent.BaseAddress = new Uri("https://api.mclo.gs/1/log");
            _httpCilent.Timeout = TimeSpan.FromSeconds(10);

            //Create content
            var json = new JObject();
            json["content"] = logData;
            json["source"] = "Qomicex-Launcher";
            json["metadata"] = new JObject();
            json["metadata"]!["launcher_version"] = "1.0.0";
            json["metadata"]!["visible"] = true;

            //Send request
            try
            {
                var response = _httpCilent.PostAsync("", new StringContent(json.ToString(), Encoding.UTF8, "application/json")).Result;
                if (response.IsSuccessStatusCode)
                {
                    var responseContent = response.Content.ReadAsStringAsync().Result;
                    var responseJson = JObject.Parse(responseContent);
                    if (responseJson["success"]?.ToObject<bool>() != true)
                    {
                        throw new Exception("Failed to upload crash log. Server responded with an error.");
                    }
                    var logUrl = responseJson["url"]?.ToString();
                    return logUrl ?? "";
                }
                else
                {
                    return "";
                }
            }
            catch
            {
                throw new Exception("Failed to upload crash log. Please check your network connection and try again.");
            }
        }

        /// <summary>
        /// Generates a QR code image in PNG format for the specified URL.
        /// </summary>
        /// <remarks>The generated QR code uses a fixed error correction level and image size. The output
        /// is suitable for display or storage as a standard PNG image.</remarks>
        /// <param name="url">The URL to encode in the QR code. Cannot be null or empty.</param>
        /// <returns>A byte array containing the PNG-encoded QR code image representing the specified URL.</returns>
        /// <exception cref="ArgumentException">Thrown if the url parameter is null or empty.</exception>
        /// <exception cref="Exception">Thrown if the QR code generation process fails.</exception>
        public static byte[] CreateURLQRCode(string url)
        {
            if (string.IsNullOrEmpty(url))
            {
                throw new ArgumentException("URL cannot be null or empty.");
            }
            try
            {
                using (var qrGenerator = new QRCodeGenerator())
                {
                    var qrCodeData = qrGenerator.CreateQrCode(url, QRCodeGenerator.ECCLevel.Q);

                    int pixelsPerModule = 20;
                    int size = qrCodeData.ModuleMatrix.Count * pixelsPerModule;

                    using (var bitmap = new SKBitmap(size, size))
                    using (var canvas = new SKCanvas(bitmap))
                    {
                        canvas.Clear(SKColors.White);

                        for (int y = 0; y < qrCodeData.ModuleMatrix.Count; y++)
                        {
                            for (int x = 0; x < qrCodeData.ModuleMatrix.Count; x++)
                            {
                                if (qrCodeData.ModuleMatrix[y][x])
                                {
                                    var rect = new SKRect(
                                        x * pixelsPerModule,
                                        y * pixelsPerModule,
                                        (x + 1) * pixelsPerModule,
                                        (y + 1) * pixelsPerModule);
                                    canvas.DrawRect(rect, new SKPaint { Color = SKColors.Black });
                                }
                            }
                        }

                        using (var image = SKImage.FromBitmap(bitmap))
                        using (var data = image.Encode(SKEncodedImageFormat.Png, 100))
                        {
                            return data.ToArray(); // 返回字节数组
                        }
                    }
                }
            }
            catch
            {
                throw new Exception("Failed to generate QR code for the URL.");
            }
        }
    }
}
