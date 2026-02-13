USE TaskFlow;
GO

/* 1) Tareas por usuario, filtrar por estado, ordenar por fecha */
DECLARE @UserId INT = 1;
DECLARE @Status NVARCHAR(20) = NULL; -- ej: 'Pending'

SELECT
    t.Id,
    t.Title,
    t.Description,
    t.Status,
    t.AssignedUserId,
    t.CreatedAt,
    t.AdditionalDataJson
FROM dbo.Tasks t
WHERE t.AssignedUserId = @UserId
  AND (@Status IS NULL OR t.Status = @Status)
ORDER BY t.CreatedAt DESC;
GO

/* 2) Validar que el JSON sea válido */
SELECT
    t.Id,
    ISJSON(t.AdditionalDataJson) AS IsValidJson
FROM dbo.Tasks t;
GO

/* 3) Consultar campos dentro del JSON */
SELECT
    t.Id,
    JSON_VALUE(t.AdditionalDataJson, '$.priority') AS Priority,
    JSON_VALUE(t.AdditionalDataJson, '$.dueDate') AS DueDate,
    JSON_QUERY(t.AdditionalDataJson, '$.tags') AS TagsArray
FROM dbo.Tasks t
WHERE t.AdditionalDataJson IS NOT NULL;
GO

/* 4) Filtrar tareas por un valor dentro del JSON */
SELECT
    t.Id, t.Title, t.Status, t.CreatedAt
FROM dbo.Tasks t
WHERE JSON_VALUE(t.AdditionalDataJson, '$.priority') = 'High'
ORDER BY t.CreatedAt DESC;
GO

/* 5) Explode de tags usando OPENJSON */
SELECT
    t.Id,
    tag.[value] AS Tag
FROM dbo.Tasks t
CROSS APPLY OPENJSON(t.AdditionalDataJson, '$.tags') AS tag
WHERE t.AdditionalDataJson IS NOT NULL;
GO

/* 6) Actualizar un campo dentro del JSON */
-- UPDATE dbo.Tasks
-- SET AdditionalDataJson = JSON_MODIFY(AdditionalDataJson, '$.priority', 'Low')
-- WHERE Id = 1;
-- GO
