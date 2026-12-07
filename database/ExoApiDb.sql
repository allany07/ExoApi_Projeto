/*
  Script de banco da ExoApi.
  O db.sql original enviado contém Livros e Usuarios.
  Este script preserva Usuarios (com Perfil) e acrescenta Projetos.
  Execute no SQL Server Management Studio.
*/
IF DB_ID('ExoApiDb') IS NULL
    CREATE DATABASE ExoApiDb;
GO

USE ExoApiDb;
GO

IF OBJECT_ID('dbo.Usuarios', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Usuarios (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        Email NVARCHAR(255) NOT NULL UNIQUE,
        Senha NVARCHAR(100) NOT NULL,
        Perfil NVARCHAR(30) NOT NULL CONSTRAINT DF_Usuarios_Perfil DEFAULT 'Usuario'
    );
END
GO

IF OBJECT_ID('dbo.Projetos', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Projetos (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        Nome NVARCHAR(150) NOT NULL,
        Descricao NVARCHAR(1000) NULL,
        Status NVARCHAR(40) NOT NULL CONSTRAINT DF_Projetos_Status DEFAULT 'Planejado',
        DataCriacao DATETIME2 NOT NULL CONSTRAINT DF_Projetos_DataCriacao DEFAULT SYSUTCDATETIME(),
        DataInicio DATE NULL,
        DataFim DATE NULL,
        CONSTRAINT CK_Projetos_Datas CHECK (DataFim IS NULL OR DataInicio IS NULL OR DataFim >= DataInicio)
    );
END
GO

SELECT * FROM dbo.Usuarios;
SELECT * FROM dbo.Projetos;
GO
