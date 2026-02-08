using System;
using System.IO;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace Qomicex.Downloader
{
    public class Core : IDownloadEngine
    {
        private static readonly HttpClient _httpClient = new HttpClient();
        private readonly int _maxRetries;
        private readonly int _threadCount;
        private readonly bool _autoUpdate;
        private double _progressDouble;
        private IProgress<double>? _progress;

        private volatile bool _isPaused = false;
        private volatile bool _isCanceled = false;

        public Core(int threadCount = 4, int maxRetries = 3, bool autoUpdate = true)
        {
            _threadCount = threadCount;
            _maxRetries = maxRetries;
            _autoUpdate = autoUpdate;
        }

        public async Task DownloadFileAsync(string url, string outputPath, IProgress<FileProgress>? progress = null, CancellationToken cancellationToken = default, string? ua = null)
        {
            _progress = progress as IProgress<double>;

            var response = await _httpClient.SendAsync(new HttpRequestMessage(HttpMethod.Head, url), cancellationToken);
            response.EnsureSuccessStatusCode();
            long totalSize = response.Content.Headers.ContentLength ?? throw new Exception("无法获取文件大小");

            using var fs = new FileStream(outputPath, FileMode.Create, FileAccess.Write, FileShare.None);
            fs.SetLength(totalSize);

            long partSize = totalSize / _threadCount;
            long downloaded = 0;
            object lockObj = new object();

            var tasks = new Task[_threadCount];
            for (int i = 0; i < _threadCount; i++)
            {
                long start = i * partSize;
                long end = (i == _threadCount - 1) ? totalSize - 1 : (start + partSize - 1);

                tasks[i] = Task.Run(async () =>
                {
                    int retries = 0;
                    while (true)
                    {
                        try
                        {
                            var req = new HttpRequestMessage(HttpMethod.Get, url);
                            req.Headers.Range = new System.Net.Http.Headers.RangeHeaderValue(start, end);

                            using var partResp = await _httpClient.SendAsync(req, HttpCompletionOption.ResponseHeadersRead, cancellationToken);
                            partResp.EnsureSuccessStatusCode();

                            using var stream = await partResp.Content.ReadAsStreamAsync(cancellationToken);
                            byte[] buffer = new byte[8192];
                            int read;
                            long position = start;

                            while ((read = await stream.ReadAsync(buffer, 0, buffer.Length, cancellationToken)) > 0)
                            {
                                // 检查取消
                                if (_isCanceled)
                                    return;

                                // 检查暂停
                                while (_isPaused)
                                {
                                    await Task.Delay(200, cancellationToken);
                                }

                                lock (fs)
                                {
                                    fs.Position = position;
                                    fs.Write(buffer, 0, read);
                                }
                                position += read;

                                lock (lockObj)
                                {
                                    downloaded += read;
                                    double percent = (double)downloaded / totalSize * 100;
                                    if (_autoUpdate)
                                        _progress?.Report(percent);
                                    else
                                        _progressDouble = percent;
                                }
                            }
                            break;
                        }
                        catch when (retries < _maxRetries)
                        {
                            retries++;
                            await Task.Delay(1000 * retries, cancellationToken);
                        }
                        catch
                        {
                            throw;
                        }
                    }
                }, cancellationToken);
            }

            await Task.WhenAll(tasks);
        }

        public void Pause() => _isPaused = true;
        public void Resume() => _isPaused = false;
        public void Cancel() => _isCanceled = true;

        public void UpdateProgress()
        {
            _progress?.Report(_progressDouble);
        }

        public class FileProgress
        {
            public double Progress { get; set; }
            public long DownloadedBytes { get; set; }
            public long TotalBytes { get; set; }
            public double Speed { get; set; }
            public bool IsCompleted { get; set; }
        }
    }
}
