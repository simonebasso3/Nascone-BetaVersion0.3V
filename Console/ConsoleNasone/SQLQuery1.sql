DROP TABLE IF EXISTS Letture;
DROP TABLE IF EXISTS Sensori;
DROP TABLE IF EXISTS TipiSensore;
DROP TABLE IF EXISTS Dispositivi;
DROP TABLE IF EXISTS Utenti;

CREATE TABLE Utenti (
    Id            NVARCHAR(10)  PRIMARY KEY,  -- UTE001
    Nome          NVARCHAR(50)  NOT NULL,
    Cognome       NVARCHAR(50)  NOT NULL,
    Email         NVARCHAR(100) NOT NULL UNIQUE,
    DataCreazione DATETIME      DEFAULT GETDATE()
);

CREATE TABLE Dispositivi (
    Id            NVARCHAR(10)  PRIMARY KEY,  -- MAC001
    Nome          NVARCHAR(100) NOT NULL,
    Posizione     NVARCHAR(200),
    Latitudine    FLOAT,
    Longitudine   FLOAT,
    IdUtente      NVARCHAR(10)  NOT NULL,
    DataCreazione DATETIME      DEFAULT GETDATE(),
    CONSTRAINT FK_Dispositivi_Utenti
        FOREIGN KEY (IdUtente) REFERENCES Utenti(Id)
        ON DELETE CASCADE
);

CREATE TABLE TipiSensore (
    Id          INT IDENTITY(1,1) PRIMARY KEY,
    Nome        NVARCHAR(50) NOT NULL,
    Unita       NVARCHAR(20),
    Descrizione NVARCHAR(200)
);

CREATE TABLE Sensori (
    Id            NVARCHAR(10)  PRIMARY KEY,  -- SEN001
    IdDispositivo NVARCHAR(10)  NOT NULL,
    IdTipoSensore INT           NOT NULL,
    DataAggiunta  DATETIME      DEFAULT GETDATE(),
    CONSTRAINT FK_Sensori_Dispositivi
        FOREIGN KEY (IdDispositivo) REFERENCES Dispositivi(Id)
        ON DELETE CASCADE,
    CONSTRAINT FK_Sensori_TipiSensore
        FOREIGN KEY (IdTipoSensore) REFERENCES TipiSensore(Id)
);

CREATE TABLE Letture (
    Id        INT IDENTITY(1,1) PRIMARY KEY,
    Timestamp DATETIME DEFAULT GETDATE(),
    IdSensore NVARCHAR(10) NOT NULL,
    Valore    FLOAT NOT NULL,
    CONSTRAINT FK_Letture_Sensori
        FOREIGN KEY (IdSensore) REFERENCES Sensori(Id)
        ON DELETE CASCADE
);

INSERT INTO TipiSensore (Nome, Unita) VALUES
('Temperatura', '°C'),
('Umidita',     '%'),
('CO2',         'ppm'),
('Luce',        'lux'),
('Suono',       'dB'),
('QualitaAria', 'AQI'),
('Latitudine',  '°'),
('Longitudine', '°');