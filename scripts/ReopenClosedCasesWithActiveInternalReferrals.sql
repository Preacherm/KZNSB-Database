-- One-time repair for cases that were closed before internal referrals reopened them.
-- Review the SELECT first, then run the UPDATE in the target database.

SELECT
    c.Id,
    c.CaseNumber,
    c.Status,
    c.ClosedDate,
    COUNT(ir.Id) AS ActiveInternalReferrals
FROM Cases c
INNER JOIN InternalCaseReferrals ir ON ir.CaseId = c.Id
WHERE c.Status = 'Closed'
  AND ir.Status NOT IN ('Completed', 'Cancelled', 'ReferredOn')
  AND ISNULL(ir.IsDeleted, 0) = 0
GROUP BY c.Id, c.CaseNumber, c.Status, c.ClosedDate;

UPDATE c
SET
    c.Status = 'Open',
    c.ClosedDate = NULL,
    c.UpdatedAt = SYSUTCDATETIME()
FROM Cases c
WHERE c.Status = 'Closed'
  AND EXISTS (
      SELECT 1
      FROM InternalCaseReferrals ir
      WHERE ir.CaseId = c.Id
        AND ir.Status NOT IN ('Completed', 'Cancelled', 'ReferredOn')
        AND ISNULL(ir.IsDeleted, 0) = 0
  );
