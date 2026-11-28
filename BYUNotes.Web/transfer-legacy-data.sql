BEGIN TRANSACTION;

UPDATE Notes
SET UserId = (
    SELECT Id FROM AspNetUsers
    WHERE Email = 'your-email@example.com'
)
WHERE UserId = '00000000-0000-0000-0000-000000000001'
AND EXISTS (
    SELECT 1 FROM AspNetUsers
    WHERE Email = 'your-email@example.com'
);

UPDATE Labels
SET UserId = (
    SELECT Id FROM AspNetUsers
    WHERE Email = 'your-email@example.com'
)
WHERE UserId = '00000000-0000-0000-0000-000000000001'
AND EXISTS (
    SELECT 1 FROM AspNetUsers
    WHERE Email = 'your-email@example.com'
);

COMMIT;