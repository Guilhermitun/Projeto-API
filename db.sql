<<<<<<< HEAD
CREATE DATABASE Chapter;
GO

USE Chapter;
GO

CREATE TABLE Livros (
    Id INT PRIMARY KEY IDENTITY,
    Titulo VARCHAR(150) NOT NULL,
    QuantidadePaginas INT,
    Disponivel BIT
);
GO

INSERT INTO Livros (Titulo, QuantidadePaginas, Disponivel)
VALUES ('Titulo A', 120, 1);
GO

INSERT INTO Livros (Titulo, QuantidadePaginas, Disponivel)
VALUES ('Titulo B', 220, 0);
GO

CREATE TABLE Usuarios (
    Id INT PRIMARY KEY IDENTITY,
    Email VARCHAR(255) NOT NULL UNIQUE,
    Senha VARCHAR(120) NOT NULL,
    Tipo INT NOT NULL
);
GO

-- Tipo 1 = administrador | Tipo 0 = comum
INSERT INTO Usuarios (Email, Senha, Tipo)
VALUES ('email@email.br', '4321', 1);
GO

INSERT INTO Usuarios (Email, Senha, Tipo)
VALUES ('teste@teste.br', '6789', 0);
GO

SELECT Id, Titulo, QuantidadePaginas, Disponivel FROM Livros;
GO

SELECT Id, Email, Tipo FROM Usuarios;
GO
=======
CREATE DATABASE Chapter;
GO

USE Chapter;
GO

CREATE TABLE Livros (
    Id INT PRIMARY KEY IDENTITY,
    Titulo VARCHAR(150) NOT NULL,
    QuantidadePaginas INT,
    Disponivel BIT
);
GO

INSERT INTO Livros (Titulo, QuantidadePaginas, Disponivel)
VALUES ('Titulo A', 120, 1);
GO

INSERT INTO Livros (Titulo, QuantidadePaginas, Disponivel)
VALUES ('Titulo B', 220, 0);
GO

CREATE TABLE Usuarios (
    Id INT PRIMARY KEY IDENTITY,
    Email VARCHAR(255) NOT NULL UNIQUE,
    Senha VARCHAR(120) NOT NULL,
    Tipo INT NOT NULL
);
GO

-- Tipo 1 = administrador | Tipo 0 = comum
INSERT INTO Usuarios (Email, Senha, Tipo)
VALUES ('email@email.br', '4321', 1);
GO

INSERT INTO Usuarios (Email, Senha, Tipo)
VALUES ('teste@teste.br', '6789', 0);
GO

SELECT Id, Titulo, QuantidadePaginas, Disponivel FROM Livros;
GO

SELECT Id, Email, Tipo FROM Usuarios;
GO
>>>>>>> bd62d182f18b884fe8a776a613f691d08f288e11
