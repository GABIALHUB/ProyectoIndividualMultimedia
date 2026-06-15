CREATE DATABASE MapaTexturas;
GO
USE MapaTexturas;

CREATE TABLE Texturas (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    NombreZona VARCHAR(50),
    R INT,
    G INT,
    B INT,
    Variacion INT
);
SELECT * FROM TEXTURAS;