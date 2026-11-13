SELECT *
FROM [dbo].[EmailMessage]
WHERE isSentEmailControl = 1
  AND enabled = 1
  AND isSent = 0;