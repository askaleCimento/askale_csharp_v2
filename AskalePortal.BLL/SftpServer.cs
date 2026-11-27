using System;
using AskalePortal.Data.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Renci.SshNet;
using System.IO;
namespace AskalePortal.BLL
{
        public interface ISftpServer
        {
            void SendFileWithRetry(
                string host,
                string username,
                string password,
                string localFilePath,
                string remoteFilePath
            );
        }

        public class SftpServer : ISftpServer
        {
            private const int MaxRetries = 3;
            private static readonly TimeSpan ConnectionTimeout = TimeSpan.FromSeconds(10);
            private readonly IConfiguration _configuration;
            private readonly IWebHostEnvironment _environment;
            private readonly ILogger<SftpServer> _logger;

            public SftpServer(
                IConfiguration configuration,
                IWebHostEnvironment environment,
                ILogger<SftpServer> logger)
            {
                _configuration = configuration;
                _environment = environment;
                _logger = logger;
            }

            public void SendFileWithRetry(
                string host,
                string username,
                string password,
                string localFilePath,
                string remoteFilePath
            )
            {
                try
                {
                    ValidateArguments(host, username, password, localFilePath, remoteFilePath);
                }
                catch (Exception exception)
                {
                    QueueFailureEmail(localFilePath, exception);
                    throw;
                }

                if (!WaitForFileReady(localFilePath, retries: 3, delayMilliseconds: 1000))
                {
                    var exception = new IOException($"SFTP dosyası hazır değil veya okunamıyor: {localFilePath}");
                    QueueFailureEmail(localFilePath, exception);
                    throw exception;
                }

                Exception? lastException = null;
                for (var attempt = 1; attempt <= MaxRetries; attempt++)
                {
                    try
                    {
                        _logger.LogInformation(
                            "SFTP upload attempt {Attempt}/{MaxRetries} for {LocalFilePath}",
                            attempt,
                            MaxRetries,
                            localFilePath);

                        using var client = new SftpClient(host, username, password);
                        client.ConnectionInfo.Timeout = ConnectionTimeout;
                        client.OperationTimeout = ConnectionTimeout;
                        client.Connect();

                        using var fileStream = File.Open(
                            localFilePath,
                            FileMode.Open,
                            FileAccess.Read,
                            FileShare.Read);
                        client.UploadFile(fileStream, remoteFilePath, true);
                        client.Disconnect();

                        _logger.LogInformation("SFTP upload completed for {RemoteFilePath}", remoteFilePath);
                        return;
                    }
                    catch (Exception exception)
                    {
                        lastException = exception;
                        _logger.LogWarning(
                            exception,
                            "SFTP upload attempt {Attempt}/{MaxRetries} failed for {LocalFilePath}",
                            attempt,
                            MaxRetries,
                            localFilePath);

                        if (attempt < MaxRetries)
                        {
                            Thread.Sleep(TimeSpan.FromMilliseconds(500 * attempt));
                        }
                    }
                }

                var uploadException = new IOException(
                    $"SFTP dosyası {MaxRetries} denemede yüklenemedi: {localFilePath}",
                    lastException);
                QueueFailureEmail(localFilePath, uploadException);
                throw uploadException;
            }

            private static void ValidateArguments(
                string host,
                string username,
                string password,
                string localFilePath,
                string remoteFilePath)
            {
                if (string.IsNullOrWhiteSpace(host))
                {
                    throw new InvalidOperationException("SFTP host ayarı bulunamadı (sftp:host).");
                }

                if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
                {
                    throw new InvalidOperationException("SFTP kullanıcı adı veya parola ayarı bulunamadı.");
                }

                if (string.IsNullOrWhiteSpace(localFilePath) || string.IsNullOrWhiteSpace(remoteFilePath))
                {
                    throw new ArgumentException("SFTP yerel ve uzak dosya yolları zorunludur.");
                }
            }

            private static bool WaitForFileReady(string path, int retries, int delayMilliseconds)
            {
                for (var attempt = 0; attempt < retries; attempt++)
                {
                    try
                    {
                        var fileInfo = new FileInfo(path);
                        if (fileInfo.Exists && fileInfo.Length > 0)
                        {
                            using var stream = File.Open(path, FileMode.Open, FileAccess.Read, FileShare.Read);
                            return stream.Length > 0;
                        }
                    }
                    catch (IOException)
                    {
                        // Dosya yazımı henüz tamamlanmamış olabilir; aşağıda tekrar denenecek.
                    }

                    if (attempt < retries - 1)
                    {
                        Thread.Sleep(delayMilliseconds);
                    }
                }

                return false;
            }

            private void QueueFailureEmail(string localFilePath, Exception exception)
            {
                try
                {
                    var emailMessage = new EmailMessage
                    {
                        subject = $"{localFilePath} Dosyası yükleme Hatası hk.",
                        toAddress = "finans@askalecimento.com.tr",
                        emailText = $"{localFilePath} dosyası sisteme yüklenemedi.\nNedeni: {exception.Message}",
                        isSent = false,
                        plannedDate = DateTime.Now,
                        mailTuru = 6,
                        dosya = localFilePath,
                        enabled = true,
                        createdDate = DateTime.Now,
                        createdUserId = 0
                    };

                    var emailMessages = new BLLActions.EmailMessages(_configuration, _environment);
                    emailMessages.Add(emailMessage).GetAwaiter().GetResult();
                }
                catch (Exception emailException)
                {
                    _logger.LogError(
                        emailException,
                        "SFTP hata bildirim e-postası kuyruğa eklenemedi for {LocalFilePath}",
                        localFilePath);
                }
            }
        }
    
}
