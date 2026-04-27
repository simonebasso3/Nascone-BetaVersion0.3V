SELECT 
    l.Timestamp,
    d.Nome AS Dispositivo,
    t.Nome AS Sensore,
    t.Unita,
    l.Valore
FROM Letture l
JOIN Sensori s ON l.IdSensore = s.Id
JOIN Dispositivi d ON s.IdDispositivo = d.Id
JOIN TipiSensore t ON s.IdTipoSensore = t.Id
ORDER BY l.Timestamp DESC